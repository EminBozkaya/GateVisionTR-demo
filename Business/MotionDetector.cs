using OpenCvSharp;
using System;
using System.Collections.Generic;
using WinForms_RTSP_Player.Data;

namespace WinForms_RTSP_Player.Business
{
    /// <summary>
    /// Event args for motion detected event
    /// </summary>
    public class MotionDetectedEventArgs : EventArgs
    {
        public double MotionPercentage { get; set; }
        public DateTime DetectedAt { get; set; }
    }

    /// <summary>
    /// Motion detection using frame differencing
    /// Triggers OCR only when significant movement is detected
    /// </summary>
    public class MotionDetector : IDisposable
    {
        // Events
        public event EventHandler<MotionDetectedEventArgs>? MotionDetected;

        // Configuration
        public string CameraId { get; private set; }
        public double Threshold { get; set; }
        public int DebounceMs { get; set; }

        // State
        private Mat? _previousFrame;
        private DateTime _lastMotionTime = DateTime.MinValue;
        private bool _disposed = false;

        // ROI (Region of Interest) - Polygon
        private List<System.Drawing.Point>? _roiPolygon;
        private Mat? _roiMask; // Cached mask

        // Statistics
        public double LastMotionPercentage { get; private set; }
        public DateTime LastMotionTime => _lastMotionTime;

        public MotionDetector(string cameraId, double threshold = 5.0, int debounceMs = 2000)
        {
            CameraId = cameraId ?? throw new ArgumentNullException(nameof(cameraId));
            Threshold = threshold;
            DebounceMs = debounceMs;

            DatabaseManager.Instance.LogSystem("INFO",
                $"MotionDetector oluşturuldu (Threshold: {threshold}, Debounce: {debounceMs}ms): {CameraId}",
                $"MotionDetector.{CameraId}.Constructor");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [INFO] MotionDetector oluşturuldu: {CameraId}");
#endif
        }

        /// <summary>
        /// Set Region of Interest for motion detection (Polygon)
        /// Only this area will be checked for motion
        /// Points should be absolute pixels.
        /// </summary>
        public void SetRoi(List<System.Drawing.Point> polygonPoints, OpenCvSharp.Size frameSize)
        {
            if (polygonPoints == null || polygonPoints.Count < 3)
            {
                ClearRoi();
                return;
            }

            _roiPolygon = new List<System.Drawing.Point>(polygonPoints);
            
            // Create Mask
            _roiMask?.Dispose();
            _roiMask = new Mat(frameSize, MatType.CV_8UC1, Scalar.Black);
            
            var cvPoints = new List<OpenCvSharp.Point>();
            foreach(var p in polygonPoints) cvPoints.Add(new OpenCvSharp.Point(p.X, p.Y));

            Cv2.FillPoly(_roiMask, new[] { cvPoints }, Scalar.White);

            Reset(); // Bufferları temizle

            DatabaseManager.Instance.LogSystem("INFO",
                $"Polygonal ROI ayarlandı: {polygonPoints.Count} nokta - {CameraId}",
                $"MotionDetector.{CameraId}.SetRoi");
        }

        /// <summary>
        /// Clear ROI (use entire frame)
        /// </summary>
        public void ClearRoi()
        {
            _roiPolygon = null;
            _roiMask?.Dispose();
            _roiMask = null;

            DatabaseManager.Instance.LogSystem("INFO",
                $"ROI temizlendi (tüm frame kullanılacak): {CameraId}",
                $"MotionDetector.{CameraId}.ClearRoi");
        }

        /// <summary>
        /// Process frame and detect motion
        /// Returns true if motion detected
        /// </summary>
        public bool ProcessFrame(Mat frame)
        {
            if (frame == null || frame.Empty())
                return false;

            try
            {
                // Convert to grayscale
                Mat grayFrame = new Mat();
                Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);

                // Apply Mask if exists
                Mat processFrame = grayFrame;
                
                if (_roiMask != null)
                {
                    // Ensure mask size matches frame
                    if (_roiMask.Size() != grayFrame.Size())
                    {
                        _roiMask.Resize(grayFrame.Size()); 
                    }

                    Mat masked = new Mat();
                    grayFrame.CopyTo(masked, _roiMask);
                    processFrame = masked;
                }

                // First frame - just store it
                if (_previousFrame == null || _previousFrame.Empty())
                {
                    _previousFrame = processFrame.Clone();
                    if (processFrame != grayFrame) processFrame.Dispose();
                    grayFrame.Dispose();
                    return false;
                }

                // Calculate frame difference
                Mat diff = new Mat();
                Cv2.Absdiff(_previousFrame, processFrame, diff);

                // Apply threshold
                Mat thresh = new Mat();
                Cv2.Threshold(diff, thresh, 25, 255, ThresholdTypes.Binary);

                // Calculate motion percentage
                double motionPixels = Cv2.CountNonZero(thresh);
                
                double totalPixels = 0;
                if (_roiMask != null)
                {
                    totalPixels = Cv2.CountNonZero(_roiMask);
                }
                else
                {
                    totalPixels = thresh.Rows * thresh.Cols;
                }

                if (totalPixels <= 0) totalPixels = 1; // Safety

                double motionPercentage = (motionPixels / totalPixels) * 100.0;

                LastMotionPercentage = motionPercentage;

                // Clean up
                diff.Dispose();
                thresh.Dispose();

                // Update previous frame
                _previousFrame.Dispose();
                _previousFrame = processFrame.Clone();

                if (processFrame != grayFrame) processFrame.Dispose();
                grayFrame.Dispose();

                // Check if motion exceeds threshold
                if (motionPercentage > Threshold)
                {
                    // Check debounce
                    var timeSinceLastMotion = (DateTime.Now - _lastMotionTime).TotalMilliseconds;
                    if (timeSinceLastMotion < DebounceMs)
                    {
                        return false; // Too soon, ignore
                    }

                    _lastMotionTime = DateTime.Now;

                    // Fire event
                    MotionDetected?.Invoke(this, new MotionDetectedEventArgs
                    {
                        MotionPercentage = motionPercentage,
                        DetectedAt = DateTime.Now
                    });

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    $"Motion detection hatası: {CameraId}",
                    $"MotionDetector.{CameraId}.ProcessFrame",
                    ex.ToString());

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [ERROR] Motion detection hatası: {CameraId} - {ex.Message}");
#endif

                return false;
            }
        }

        /// <summary>
        /// Reset motion detector (clear previous frame)
        /// </summary>
        public void Reset()
        {
            _previousFrame?.Dispose();
            _previousFrame = null;
            _lastMotionTime = DateTime.MinValue;
            LastMotionPercentage = 0;

            DatabaseManager.Instance.LogSystem("INFO",
                $"MotionDetector reset: {CameraId}",
                $"MotionDetector.{CameraId}.Reset");
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            _previousFrame?.Dispose();
            _previousFrame = null;
            _roiMask?.Dispose();

            DatabaseManager.Instance.LogSystem("INFO",
                $"MotionDetector disposed: {CameraId}",
                $"MotionDetector.{CameraId}.Dispose");
        }
    }
}
