using OpenCvSharp;
using System;
using System.Collections.Concurrent;
using System.Threading;
using WinForms_RTSP_Player.Data;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player.Business
{
    public class OcrJob
    {
        public string CameraId { get; set; }
        public string Direction { get; set; }
        public Mat Frame { get; set; }
        public DateTime CapturedAt { get; set; }
    }

    public class OcrWorker : IDisposable
    {
        private static readonly Lazy<OcrWorker> _instance = new Lazy<OcrWorker>(() => new OcrWorker());
        public static OcrWorker Instance => _instance.Value;

        private readonly ConcurrentQueue<OcrJob> _queue = new ConcurrentQueue<OcrJob>();
        private readonly AutoResetEvent _signal = new AutoResetEvent(false);
        private readonly Thread _workerThread;
        private volatile bool _running = true;

        // --- DÜZELTME: Bu değişkenler OcrWorker içinde olmalı, OcrJob içinde değil ---
        private volatile bool _isProcessing = false;
        public bool IsBusy => _isProcessing || !_queue.IsEmpty;
        // -------------------------------------------------------------------------

        public event EventHandler<PlateDetectedEventArgs> PlateDetected;

        private OcrWorker()
        {
            _workerThread = new Thread(ProcessLoop)
            {
                IsBackground = true,
                Name = "OCR_WORKER_THREAD",
                Priority = ThreadPriority.BelowNormal
            };
            _workerThread.Start();

            DatabaseManager.Instance.LogSystem("INFO", "OCR Worker başlatıldı.", "OcrWorker.Constructor");
        }

        public void Enqueue(OcrJob job)
        {
            if (!_running) return;

            // [PHASE 3 FIX] Kuyruk kuyruğu şişirmeme: Maksimum 2 frame.
            // Eğer kuyruk doluysa en eski (bayat) frame'i atıp güncel olanı alıyoruz (DROP OLDEST policy)
            while (_queue.Count >= 2)
            {
                if (_queue.TryDequeue(out var oldJob))
                {
                    oldJob.Frame?.Dispose();
#if DEBUG
                    Console.WriteLine($"[{DateTime.Now}] [OCR_QUEUE] Kuyruk dolu, eski frame atıldı: {oldJob.CameraId}");
#endif
                }
            }

            _queue.Enqueue(job);
            _signal.Set();
        }

        public void ClearQueue()
        {
            while (_queue.TryDequeue(out var job)) { job.Frame?.Dispose(); }
        }

        private void ProcessLoop()
        {
            while (_running)
            {
                try
                {
                    if (!_queue.TryDequeue(out var job))
                    {
                        _signal.WaitOne();
                        continue;
                    }
                    ProcessJob(job);
                }
                catch (Exception ex)
                {
                    DatabaseManager.Instance.LogSystem("ERROR", "OCR Worker Loop Hatası", "OcrWorker.ProcessLoop", ex.ToString());
#if DEBUG
                    Console.WriteLine($"[{DateTime.Now}] [ERROR] OCR Worker Loop Hatası - OcrWorker.ProcessLoop - {ex.Message}");
#endif
                }
            }
        }

        private void ProcessJob(OcrJob job)
        {
            _isProcessing = true; // İŞLEM BAŞLADI
            try
            {
                if (job.Frame == null || job.Frame.Empty()) return;

                // 2 saniyeden eski frame ise işlemeye gerek yok (Zaman aşımı kontrolü)
                if ((DateTime.Now - job.CapturedAt).TotalSeconds > 2) return;

                var ocrResult = OcrEngine.Instance.RecognizeText(job.Frame);

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [OCR_RAW] Text='{ocrResult?.Text}' Conf={ocrResult?.Confidence:F4} Cam={job.CameraId}");
#endif

                if (ocrResult != null && !string.IsNullOrEmpty(ocrResult.Text))
                {
                    // Plaka doğrulama ve kabul kriterleri...
                    if (ocrResult.Text.Length >= SystemParameters.PlateMinimumLength &&
                        ocrResult.Confidence >= (SystemParameters.OcrConfidence / 100f))
                    {
                        string sanitizedPlate = PlateSanitizer.ValidateTurkishPlateFormat(ocrResult.Text);
#if DEBUG
                        Console.WriteLine($"[{DateTime.Now}] [OCR_SANITIZE] Raw='{ocrResult.Text}' → Sanitized='{sanitizedPlate}'");
#endif
                        if (!string.IsNullOrEmpty(sanitizedPlate))
                        {
                            PlateDetected?.Invoke(this, new PlateDetectedEventArgs
                            {
                                CameraId = job.CameraId,
                                Direction = job.Direction,
                                Plate = sanitizedPlate,
                                Confidence = ocrResult.Confidence * 100f,
                                DetectedAt = DateTime.Now,
                                CapturedAt = job.CapturedAt
                            });

#if DEBUG
                            Console.WriteLine($"[{DateTime.Now}] [OCR_SUCCESS] {sanitizedPlate} ({ocrResult.Confidence:F2}) - {job.CameraId}");
#endif
                        }
                    }
#if DEBUG
                    else
                    {
                        Console.WriteLine($"[{DateTime.Now}] [OCR_FILTERED] Text='{ocrResult.Text}' Len={ocrResult.Text.Length}(min={SystemParameters.PlateMinimumLength}) Conf={ocrResult.Confidence:F4}(min={SystemParameters.OcrConfidence / 100f:F2})");
                    }
#endif
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", $"İşleme Hatası: {job.CameraId}", "OcrWorker.ProcessJob", ex.ToString());
            }
            finally
            {
                job.Frame?.Dispose(); // Mat nesnesini mutlaka imha et
                _isProcessing = false; // İŞLEM BİTTİ
            }
        }

        public void Dispose()
        {
            _running = false;
            _signal.Set();
            if (_workerThread.IsAlive) _workerThread.Join(1000);
            ClearQueue();
            _signal.Dispose();
        }
    }
}