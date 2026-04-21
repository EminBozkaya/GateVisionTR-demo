using OpenCvSharp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using WinForms_RTSP_Player.Data;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player.Business
{
    internal sealed class DetectionOverlay
    {
        public Rect? PlateBox { get; set; }
        public DateTime Timestamp { get; set; }
    }

    // Capture timestamp is forwarded to OCR job via this wrapper.
    internal readonly struct ProcessingJob
    {
        public readonly Mat Frame;
        public readonly DateTime Timestamp;
        public ProcessingJob(Mat frame, DateTime timestamp) { Frame = frame; Timestamp = timestamp; }
    }

    public class CameraWorkerV2 : IDisposable
    {
        public string CameraId { get; private set; }
        public string Direction { get; private set; }
        public bool IsRunning { get; private set; }
        public bool LiveViewEnabled { get; set; } = true;

        public double CurrentFps => _streamCapture?.CurrentFps ?? 0.0;
        public ConnectionState State => _streamCapture?.State ?? ConnectionState.Disconnected;

        public event EventHandler<PlateDetectedEventArgs> PlateDetected;
        public event EventHandler<FrameReceivedEventArgs> FrameReceived;

        private OpenCvStreamCapture _streamCapture;
        private MotionDetector _motionDetector;

        private readonly string _rtspUrl;
        private readonly PictureBox _pictureBox;

        private bool _disposed = false;
        private DateTime _lastMotionTime = DateTime.MinValue;
        private DateTime _restartInitiatedAt = DateTime.MinValue;

        // Burst state — only accessed from processing thread
        private DateTime _lastContinuousOcrTime = DateTime.MinValue;
        private DateTime _burstStartTime = DateTime.MinValue;
        private int _stopBurstFlag = 0;
        private bool _lastBurstState = false;

        // ROI polygons — written on capture thread, read on both threads
        private readonly object _roiLock = new object();
        private List<System.Drawing.Point> _motionPolygon = new List<System.Drawing.Point>();
        private List<System.Drawing.Point> _yoloPolygon = new List<System.Drawing.Point>();
        private OpenCvSharp.Size _lastFrameSize = new OpenCvSharp.Size(0, 0);

        // Shared overlay state — written by processing thread, read by capture thread
        private readonly object _overlayLock = new object();
        private DetectionOverlay _latestOverlay = new DetectionOverlay();

        // Processing pipeline
        private BlockingCollection<ProcessingJob> _processingQueue;
        private Thread _processingThread;

        private System.Threading.Timer _heartbeatTimer;
        private int _heartbeatInterval;

        private const double BURST_DURATION_SEC = 60.0;
        private const double BURST_MAX_TOTAL_SEC = 300.0;
        private const double OCR_INTERVAL_SEC = 1.0;
        private const double OVERLAY_TTL_SEC = 2.0;

        public CameraWorkerV2(string cameraId, string rtspUrl, string direction, PictureBox pictureBox = null)
        {
            CameraId = cameraId ?? throw new ArgumentNullException(nameof(cameraId));
            Direction = direction ?? throw new ArgumentNullException(nameof(direction));
            _rtspUrl = rtspUrl ?? throw new ArgumentNullException(nameof(rtspUrl));
            _pictureBox = pictureBox;

            _heartbeatInterval = SystemParameters.HeartbeatTimerSeconds * 1000;

            _streamCapture = new OpenCvStreamCapture(cameraId, rtspUrl);
            _motionDetector = new MotionDetector(cameraId,
                SystemParameters.MotionThreshold,
                (int)(SystemParameters.MotionDebounceSeconds * 1000));

            _streamCapture.FrameReceived += StreamCapture_FrameReceived;
            _streamCapture.StateChanged += StreamCapture_StateChanged;
            _motionDetector.MotionDetected += MotionDetector_MotionDetected;
            OcrWorker.Instance.PlateDetected += OcrWorker_PlateDetected;
            AccessDecisionManager.Instance.AuthorizedActionTaken += AccessDecisionManager_AuthorizedActionTaken;
            SystemParameters.ParametersChanged += UpdateSettings;

            DatabaseManager.Instance.LogSystem("INFO",
                $"CameraWorkerV2 oluşturuldu: {CameraId} ({Direction})",
                $"CameraWorkerV2.{CameraId}.Constructor");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [INFO] CameraWorkerV2 oluşturuldu: {CameraId} ({Direction})");
#endif
        }

        public void Start()
        {
            if (IsRunning)
                return;

            IsRunning = true;
            _restartInitiatedAt = DateTime.Now;

            _processingQueue = new BlockingCollection<ProcessingJob>(boundedCapacity: 1);
            _processingThread = new Thread(ProcessingWorkerLoop)
            {
                IsBackground = true,
                Name = $"CamWorker-{CameraId}"
            };
            _processingThread.Start();

            _streamCapture.Start();

            _heartbeatTimer = new System.Threading.Timer(
                HeartbeatTimer_Tick,
                null,
                _heartbeatInterval,
                _heartbeatInterval);

            DatabaseManager.Instance.LogSystem("INFO",
                $"CameraWorkerV2 başlatıldı: {CameraId}",
                $"CameraWorkerV2.{CameraId}.Start");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [INFO] CameraWorkerV2 başlatıldı: {CameraId}");
#endif
        }

        public void Stop()
        {
            if (!IsRunning)
                return;

            IsRunning = false;
            _heartbeatTimer?.Change(Timeout.Infinite, Timeout.Infinite);
            _streamCapture?.Stop();

            _processingQueue?.CompleteAdding();
            _processingThread?.Join(TimeSpan.FromSeconds(3));

            DatabaseManager.Instance.LogSystem("INFO",
                $"CameraWorkerV2 durduruldu: {CameraId}",
                $"CameraWorkerV2.{CameraId}.Stop");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [INFO] CameraWorkerV2 durduruldu: {CameraId}");
#endif
        }

        // ── CAPTURE THREAD ────────────────────────────────────────────────────────

        private void StreamCapture_FrameReceived(object sender, FrameReceivedEventArgs e)
        {
            try
            {
                // ROI recalculation — lightweight, needed for UI drawing and SetRoi
                if (_lastFrameSize.Width != e.Frame.Width || _lastFrameSize.Height != e.Frame.Height)
                {
                    CalculateRois(e.Frame.Width, e.Frame.Height);
                    _lastFrameSize = new OpenCvSharp.Size(e.Frame.Width, e.Frame.Height);

                    List<System.Drawing.Point> motionPoly;
                    lock (_roiLock) motionPoly = _motionPolygon;
                    _motionDetector.SetRoi(motionPoly, _lastFrameSize);
                }

                // UI path: immediate, no blocking work
                if (_pictureBox != null && LiveViewEnabled)
                {
                    Mat uiFrame = e.Frame.Clone();
                    DrawOverlayOnFrame(uiFrame);
                    RenderFrameToUI(uiFrame);
                }
                else if (_pictureBox != null && !LiveViewEnabled && _pictureBox.Image != null)
                {
                    ClearUI();
                }

                // Processing path: drop frame if worker is still busy with previous one
                Mat processingFrame = e.Frame.Clone();
                if (!_processingQueue.TryAdd(new ProcessingJob(processingFrame, e.Timestamp)))
                    processingFrame.Dispose();

                FrameReceived?.Invoke(this, e);
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    $"Frame processing error: {CameraId}",
                    $"CameraWorkerV2.{CameraId}.StreamCapture_FrameReceived",
                    ex.ToString());
            }
            finally
            {
                e.Frame?.Dispose();
            }
        }

        private void DrawOverlayOnFrame(Mat frame)
        {
            DetectionOverlay overlay;
            lock (_overlayLock) overlay = _latestOverlay;

            if (overlay.PlateBox.HasValue &&
                (DateTime.Now - overlay.Timestamp).TotalSeconds < OVERLAY_TTL_SEC)
            {
                Cv2.Rectangle(frame, overlay.PlateBox.Value, new Scalar(0, 255, 0), 2);
            }

            List<System.Drawing.Point> motionPoly, yoloPoly;
            lock (_roiLock) { motionPoly = _motionPolygon; yoloPoly = _yoloPolygon; }

            if (motionPoly != null && motionPoly.Count > 0)
            {
                var pts = motionPoly.Select(p => new OpenCvSharp.Point(p.X, p.Y)).ToList();
                Cv2.Polylines(frame, new[] { pts }, true, new Scalar(200, 50, 50), 1, LineTypes.AntiAlias);
            }

            if (yoloPoly != null && yoloPoly.Count > 0)
            {
                var pts = yoloPoly.Select(p => new OpenCvSharp.Point(p.X, p.Y)).ToList();
                Cv2.Polylines(frame, new[] { pts }, true, new Scalar(50, 200, 200), 1, LineTypes.AntiAlias);
            }
        }

        // ── PROCESSING THREAD ─────────────────────────────────────────────────────

        private void ProcessingWorkerLoop()
        {
            try
            {
                foreach (ProcessingJob job in _processingQueue.GetConsumingEnumerable())
                {
                    try { ProcessFrame(job); }
                    finally { job.Frame?.Dispose(); }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    $"Processing worker error: {CameraId}",
                    $"CameraWorkerV2.{CameraId}.ProcessingWorkerLoop",
                    ex.ToString());
            }
        }

        private void ProcessFrame(in ProcessingJob job)
        {
            Mat frame = job.Frame;

            bool hasMotion = _motionDetector.ProcessFrame(frame);

            bool isStopRequested = Interlocked.CompareExchange(ref _stopBurstFlag, 0, 0) == 1;

            if (hasMotion)
            {
                if (isStopRequested)
                {
                    Interlocked.Exchange(ref _stopBurstFlag, 0);
                    isStopRequested = false;
                    _burstStartTime = DateTime.Now;
                }

                double totalSec = (DateTime.Now - _burstStartTime).TotalSeconds;
                bool isCurrentlyActive = (DateTime.Now - _lastMotionTime).TotalSeconds < BURST_DURATION_SEC
                                        && totalSec < BURST_MAX_TOTAL_SEC;

                if (!isCurrentlyActive)
                {
                    _burstStartTime = DateTime.Now;
                    _lastMotionTime = DateTime.Now;
                    _lastContinuousOcrTime = DateTime.MinValue;
                }
                else
                {
                    _lastMotionTime = DateTime.Now;
                }
            }

            isStopRequested = Interlocked.CompareExchange(ref _stopBurstFlag, 0, 0) == 1;
            double currentTotalBurstDuration = (DateTime.Now - _burstStartTime).TotalSeconds;
            bool isBurstActive = (DateTime.Now - _lastMotionTime).TotalSeconds < BURST_DURATION_SEC
                                 && !isStopRequested
                                 && currentTotalBurstDuration < BURST_MAX_TOTAL_SEC;

            string directionText = Direction.Equals("IN", StringComparison.OrdinalIgnoreCase) ? "Giriş" : "Çıkış";

            if (isBurstActive && !_lastBurstState)
            {
                DatabaseManager.Instance.LogSystem("INFO",
                    $"[OCR_BURST] Hareket Algılandı: {CameraId} | Motion: {_motionDetector.LastMotionPercentage:F2}%",
                    $"CameraWorkerV2.{CameraId}.ProcessFrame",
                    $"{directionText} Kamerası Plaka Okuma - AKTİF");
#if DEBUG
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [OCR_BURST] Burst başladı: {CameraId}");
#endif
            }
            else if (!isBurstActive && _lastBurstState)
            {
                DatabaseManager.Instance.LogSystem("INFO",
                    $"[OCR_BURST] Hareket Durdu: {CameraId}",
                    $"CameraWorkerV2.{CameraId}.ProcessFrame",
                    $"{directionText} Kamerası Plaka Okuma - PASİF");
#if DEBUG
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [OCR_BURST] Burst durdu: {CameraId}");
#endif
            }
            _lastBurstState = isBurstActive;

            if (isBurstActive && !OcrWorker.Instance.IsBusy)
            {
                if ((DateTime.Now - _lastContinuousOcrTime).TotalSeconds >= OCR_INTERVAL_SEC)
                {
                    _lastContinuousOcrTime = DateTime.Now;

                    List<System.Drawing.Point> yoloPoly;
                    lock (_roiLock) yoloPoly = _yoloPolygon;

                    using (Mat mask = new Mat(frame.Size(), MatType.CV_8UC1, Scalar.Black))
                    using (Mat maskedFrame = new Mat())
                    {
                        var cvPoints = yoloPoly.Select(p => new OpenCvSharp.Point(p.X, p.Y)).ToList();
                        Cv2.FillPoly(mask, new[] { cvPoints }, Scalar.White);
                        frame.CopyTo(maskedFrame, mask);

                        Rect boundingRect = Cv2.BoundingRect(cvPoints);
                        boundingRect = boundingRect.Intersect(new Rect(0, 0, frame.Width, frame.Height));

                        if (boundingRect.Width > 0 && boundingRect.Height > 0)
                        {
                            using (Mat yoloSubFrame = new Mat(maskedFrame, boundingRect))
                            {
                                Rect roi = PlateDetectionEngine.Instance.DetectPrimaryRoi(yoloSubFrame);
                                if (roi.Width > 0 && roi.Height > 0)
                                {
                                    roi.X += boundingRect.X;
                                    roi.Y += boundingRect.Y;

                                    lock (_overlayLock)
                                    {
                                        _latestOverlay = new DetectionOverlay
                                        {
                                            PlateBox = roi,
                                            Timestamp = DateTime.Now
                                        };
                                    }

                                    Mat frameToSend = new Mat(frame, roi).Clone();
                                    OcrWorker.Instance.Enqueue(new OcrJob
                                    {
                                        CameraId = this.CameraId,
                                        Direction = this.Direction,
                                        Frame = frameToSend,
                                        CapturedAt = job.Timestamp
                                    });
                                }
                            }
                        }
                    }
                }
            }
        }

        // ── SHARED HELPERS ────────────────────────────────────────────────────────

        private void CalculateRois(int w, int h)
        {
            List<System.Drawing.Point> rawMotion;
            List<System.Drawing.Point> rawYolo;

            if (Direction == "IN")
            {
                rawMotion = SystemParameters.IN_MOTION_POINTS;
                rawYolo = SystemParameters.IN_YOLO_POINTS;
            }
            else
            {
                rawMotion = SystemParameters.OUT_MOTION_POINTS;
                rawYolo = SystemParameters.OUT_YOLO_POINTS;
            }

            var newMotion = ScalePoints(rawMotion, w, h);
            var newYolo = ScalePoints(rawYolo, w, h);

            lock (_roiLock)
            {
                _motionPolygon = newMotion;
                _yoloPolygon = newYolo;
            }

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [ROI] {CameraId} ROI'ler güncellendi (Poligonal).");
#endif
        }

        private List<System.Drawing.Point> ScalePoints(List<System.Drawing.Point> input, int w, int h)
        {
            var res = new List<System.Drawing.Point>();
            if (input == null) return res;

            foreach (var p in input)
            {
                int x = Math.Max(0, Math.Min((int)(p.X / 100.0 * w), w - 1));
                int y = Math.Max(0, Math.Min((int)(p.Y / 100.0 * h), h - 1));
                res.Add(new System.Drawing.Point(x, y));
            }
            return res;
        }

        private void RenderFrameToUI(Mat frame)
        {
            if (_pictureBox == null || _pictureBox.IsDisposed)
            {
                frame?.Dispose();
                return;
            }

            try
            {
                if (_pictureBox.InvokeRequired)
                {
                    _pictureBox.BeginInvoke(new Action(() => RenderFrameToUI(frame)));
                    return;
                }

                using (frame)
                {
                    var bitmap = frame.ToBitmap();
                    if (bitmap != null)
                    {
                        var oldImage = _pictureBox.Image;
                        _pictureBox.Image = bitmap;
                        oldImage?.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                frame?.Dispose();
                DatabaseManager.Instance.LogSystem("ERROR",
                    $"UI rendering error: {CameraId}",
                    $"CameraWorkerV2.{CameraId}.RenderFrameToUI",
                    ex.ToString());
            }
        }

        private void ClearUI()
        {
            if (_pictureBox == null || _pictureBox.IsDisposed)
                return;

            try
            {
                if (_pictureBox.InvokeRequired)
                {
                    _pictureBox.BeginInvoke(new Action(ClearUI));
                    return;
                }

                var oldImage = _pictureBox.Image;
                _pictureBox.Image = null;
                oldImage?.Dispose();

                using (var g = _pictureBox.CreateGraphics())
                    g.Clear(System.Drawing.Color.Black);
            }
            catch { }
        }

        private void UpdateSettings()
        {
            try
            {
                _heartbeatInterval = SystemParameters.HeartbeatTimerSeconds * 1000;

                if (IsRunning && _heartbeatTimer != null)
                    _heartbeatTimer.Change(_heartbeatInterval, _heartbeatInterval);

                if (_motionDetector != null)
                {
                    _motionDetector.Threshold = SystemParameters.MotionThreshold;
                    _motionDetector.DebounceMs = (int)(SystemParameters.MotionDebounceSeconds * 1000);
                    _lastFrameSize = new OpenCvSharp.Size(0, 0);
                }

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [INFO] {CameraId} ayarları dinamik olarak güncellendi.");
#endif
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now}] [ERROR] {CameraId} ayar güncelleme hatası: {ex.Message}");
            }
        }

        // ── EVENT HANDLERS ────────────────────────────────────────────────────────

        private void StreamCapture_StateChanged(object sender, ConnectionStateChangedEventArgs e)
        {
            DatabaseManager.Instance.LogSystem("INFO",
                $"Stream state changed: {e.State} - {e.Message} - {CameraId}",
                $"CameraWorkerV2.{CameraId}.StreamCapture_StateChanged");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [STATE] {CameraId}: {e.State} - {e.Message}");
#endif
        }

        private void MotionDetector_MotionDetected(object sender, MotionDetectedEventArgs e)
        {
            // Burst logic is in ProcessFrame
        }

        private void OcrWorker_PlateDetected(object sender, PlateDetectedEventArgs e)
        {
            if (e.CameraId != this.CameraId)
                return;

            if (e.CapturedAt < _restartInitiatedAt)
            {
                DatabaseManager.Instance.LogSystem("WARNING",
                    $"Pre-restart frame filtered: {e.Plate} - {CameraId}",
                    $"CameraWorkerV2.{CameraId}.OcrWorker_PlateDetected");
                return;
            }

            PlateDetected?.Invoke(this, e);
#if DEBUG
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [PLATE] {e.Plate} ({e.Confidence:F1}%) - {CameraId}");
#endif
        }

        private void HeartbeatTimer_Tick(object state)
        {
            if (!IsRunning)
                return;

            try
            {
                var timeSinceLastMotion = (DateTime.Now - _lastMotionTime).TotalSeconds;

                DatabaseManager.Instance.LogSystem("INFO",
                    $"Heartbeat: FPS={_streamCapture.CurrentFps:F1}, " +
                    $"State={_streamCapture.State}, " +
                    $"LastMotion={timeSinceLastMotion:F0}s ago - {CameraId}",
                    $"CameraWorkerV2.{CameraId}.Heartbeat");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    $"Heartbeat error: {CameraId}",
                    $"CameraWorkerV2.{CameraId}.HeartbeatTimer_Tick",
                    ex.ToString());
            }
        }

        public void StopBurst()
        {
            Interlocked.Exchange(ref _stopBurstFlag, 1);
            _lastMotionTime = DateTime.MinValue;
            _burstStartTime = DateTime.MinValue;
        }

        private void AccessDecisionManager_AuthorizedActionTaken(object sender, AuthorizedActionEventArgs e)
        {
            if (e.Direction == this.Direction)
                StopBurst();
        }

        // ── DISPOSE ───────────────────────────────────────────────────────────────

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            Stop();

            if (_streamCapture != null)
            {
                _streamCapture.FrameReceived -= StreamCapture_FrameReceived;
                _streamCapture.StateChanged -= StreamCapture_StateChanged;
                _streamCapture.Dispose();
            }

            if (_motionDetector != null)
            {
                _motionDetector.MotionDetected -= MotionDetector_MotionDetected;
                _motionDetector.Dispose();
            }

            SystemParameters.ParametersChanged -= UpdateSettings;
            OcrWorker.Instance.PlateDetected -= OcrWorker_PlateDetected;
            AccessDecisionManager.Instance.AuthorizedActionTaken -= AccessDecisionManager_AuthorizedActionTaken;

            _heartbeatTimer?.Dispose();
            _processingQueue?.Dispose();

            DatabaseManager.Instance.LogSystem("INFO",
                $"CameraWorkerV2 disposed: {CameraId}",
                $"CameraWorkerV2.{CameraId}.Dispose");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [INFO] CameraWorkerV2 disposed: {CameraId}");
#endif
        }
    }
}
