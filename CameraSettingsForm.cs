using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using WinForms_RTSP_Player.Business;
using WinForms_RTSP_Player.Utilities;
using WinForms_RTSP_Player.Data;

using Point = System.Drawing.Point;

namespace WinForms_RTSP_Player
{
    public partial class CameraSettingsForm : Form
    {
        // Stream Source
        // Stream Source
        private OpenCvStreamCapture _privateCapture; // Used if we create our own connection
        private CameraWorkerV2 _sharedWorker; // Used if we borrow existing connection
        private bool _isUsingSharedStream = false;

        private string _cameraId; // "CAM_IN" or "CAM_OUT"
        private string _direction; // "IN" or "OUT"
        private string _rtspUrl;

        // ROI Points (Percentages 0-100)
        private List<Point> _motionPoints;
        private List<Point> _yoloPoints;

        // Interaction State
        private int _dragPointIndex = -1;
        private bool _draggingMotion = false; // true if dragging motion, false if yolo
        private bool _isDragging = false;
        private const int POINT_RADIUS = 8;

        public CameraSettingsForm(string direction, string rtspUrl, CameraWorkerV2 sharedWorker = null)
        {
            _direction = direction;
            _cameraId = "PREVIEW_" + direction;
            _rtspUrl = rtspUrl;
            _sharedWorker = sharedWorker;

            InitializeComponent();
            LoadCurrentParameters();
            
            this.Text = $"{(_direction == "IN" ? "Giriş" : "Çıkış")} Kamerası Alan Ayarları (8 Noktalı)";

            // Wire up mouse events manually since removed from Designer for Paint
            this.pictureBoxPreview.Paint += PictureBoxPreview_Paint;
            this.pictureBoxPreview.MouseDown += PictureBoxPreview_MouseDown;
            this.pictureBoxPreview.MouseMove += PictureBoxPreview_MouseMove;
            this.pictureBoxPreview.MouseUp += PictureBoxPreview_MouseUp;
        }

        private void LoadCurrentParameters()
        {
            if (_direction == "IN")
            {
                _motionPoints = new List<Point>(SystemParameters.IN_MOTION_POINTS);
                _yoloPoints = new List<Point>(SystemParameters.IN_YOLO_POINTS);
            }
            else
            {
                _motionPoints = new List<Point>(SystemParameters.OUT_MOTION_POINTS);
                _yoloPoints = new List<Point>(SystemParameters.OUT_YOLO_POINTS);
            }

            // Safety check
            if (_motionPoints.Count != 8) ResetPoints(ref _motionPoints, 20, 20, 80, 80);
            if (_yoloPoints.Count != 8) ResetPoints(ref _yoloPoints, 25, 25, 75, 75);
        }

        private void ResetPoints(ref List<Point> points, int l, int t, int r, int b)
        {
            points = new List<Point>();
            int cx = l + (r - l) / 2;
            int cy = t + (b - t) / 2;
            
            points.Add(new Point(l, t));
            points.Add(new Point(cx, t));
            points.Add(new Point(r, t));
            points.Add(new Point(r, cy));
            points.Add(new Point(r, b));
            points.Add(new Point(cx, b));
            points.Add(new Point(l, b));
            points.Add(new Point(l, cy));
        }

        private void CameraSettingsForm_Load(object sender, EventArgs e)
        {
            StartPreview();
        }

        private void StartPreview()
        {
            try
            {
                // HYBRID LOGIC:
                // If we have a shared worker and it is running/connected, use it.
                // Otherwise, create our own dedicated connection.

                if (_sharedWorker != null && _sharedWorker.State == ConnectionState.Connected) 
                {
                    // Use Shared Stream
                    _isUsingSharedStream = true;
                    _sharedWorker.FrameReceived += SharedWorker_FrameReceived;
                    
                    // Trigger immediate update if possible
                    pictureBoxPreview.Invalidate();
                }
                else
                {
                    // Use Dedicated Stream
                    _isUsingSharedStream = false;
                    _privateCapture = new OpenCvStreamCapture(_cameraId, _rtspUrl);
                    _privateCapture.FrameReceived += PrivateCapture_FrameReceived;
                    _privateCapture.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kamera önizlemesi başlatılamadı: " + ex.Message);
            }
        }

        private void SharedWorker_FrameReceived(object sender, FrameReceivedEventArgs e)
        {
             // Received from shared worker
             HandleFrame(e.Frame);
        }

        private void PrivateCapture_FrameReceived(object sender, FrameReceivedEventArgs e)
        {
            // Received from private capture
            // We are responsible for disposing logic if needed, but HandleFrame will just render it.
            // Note: OpenCvStreamCapture logic says subscriber is responsible if it's the only one, 
            // but here HandleFrame clones or uses it.
            
            HandleFrame(e.Frame);
            
            // For private capture, we should dispose the frame after use? 
            // Actually OpenCvStreamCapture implementation passes ownership.
            // Since HandleFrame clones it for UI, we should dispose the original 'e.Frame' here?
            // Let's check HandleFrame.
            // HandleFrame does RenderToUI(e.Frame.Clone()).
            // So we MUST dispose e.Frame here to avoid leak in private mode.
            e.Frame.Dispose(); 
        }

        private void HandleFrame(Mat frame)
        {
            if (pictureBoxPreview.IsDisposed) return;
            // Trigger repaint
            pictureBoxPreview.Invalidate();

            try
            {
                // Clone for UI rendering because the source frame might be disposed or modified by the worker thread
                // independently of our UI rendering speed.
                RenderToUI(frame.Clone());
            }
            catch { }
        }

        private void RenderToUI(Mat frame)
        {
            try
            {
                if (pictureBoxPreview.InvokeRequired)
                {
                    pictureBoxPreview.BeginInvoke(new Action(() => RenderToUI(frame)));
                    return;
                }

                using (frame)
                {
                    var oldImg = pictureBoxPreview.Image;
                    pictureBoxPreview.Image = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(frame);
                    oldImg?.Dispose();
                }
            }
            catch { frame?.Dispose(); }
        }

        // ================= INTERACTION LOGIC =================

        private void PictureBoxPreview_Paint(object sender, PaintEventArgs e)
        {
            // Draw overlays
            // We need to map 0-100 coordinates to actual Client Rectangle of the PictureBox
            // But wait, PictureBox controls 'Zoom' mode. The image might be smaller than the box.
            
            if (pictureBoxPreview.Image == null) return;

            Rectangle imgRect = GetActualImageRect();
            
            // Draw Motion (Blue)
            DrawPolygon(e.Graphics, _motionPoints, imgRect, Color.DodgerBlue, "Hareket Alanı");

            // Draw YOLO (Yellow)
            DrawPolygon(e.Graphics, _yoloPoints, imgRect, Color.Gold, "Plaka Alanı");
        }

        private void DrawPolygon(Graphics g, List<Point> points, Rectangle imgRect, Color color, string label)
        {
            if (points == null || points.Count < 3) return;

            Point[] screenPoints = points.Select(p => MapToScreen(p, imgRect)).ToArray();

            using (Pen pen = new Pen(color, 2))
            {
                g.DrawPolygon(pen, screenPoints);
            }

            // Draw vertices
            using (Brush brush = new SolidBrush(Color.FromArgb(128, color)))
            using (Pen borderPen = new Pen(Color.White, 1))
            {
                for (int i = 0; i < screenPoints.Length; i++)
                {
                    var p = screenPoints[i];
                    g.FillEllipse(brush, p.X - POINT_RADIUS, p.Y - POINT_RADIUS, POINT_RADIUS * 2, POINT_RADIUS * 2);
                    g.DrawEllipse(borderPen, p.X - POINT_RADIUS, p.Y - POINT_RADIUS, POINT_RADIUS * 2, POINT_RADIUS * 2);
                    
                    // Label first point
                    if (i == 0)
                    {
                        g.DrawString(label, SystemFonts.DefaultFont, Brushes.White, p.X + 10, p.Y);
                    }
                }
            }
        }

        private Rectangle GetActualImageRect()
        {
            if (pictureBoxPreview.Image == null) return pictureBoxPreview.ClientRectangle;

            System.Windows.Forms.PictureBoxSizeMode mode = pictureBoxPreview.SizeMode;
            Rectangle client = pictureBoxPreview.ClientRectangle;
            System.Drawing.Size imgSize = pictureBoxPreview.Image.Size;

            if (mode == PictureBoxSizeMode.Zoom)
            {
                float ratioBox = (float)client.Width / client.Height;
                float ratioImg = (float)imgSize.Width / imgSize.Height;

                if (ratioBox > ratioImg)
                {
                    // Box is wider, height matches
                    int h = client.Height;
                    int w = (int)(h * ratioImg);
                    int x = (client.Width - w) / 2;
                    return new Rectangle(x, 0, w, h);
                }
                else
                {
                    // Image is wider, width matches
                    int w = client.Width;
                    int h = (int)(w / ratioImg);
                    int y = (client.Height - h) / 2;
                    return new Rectangle(0, y, w, h);
                }
            }
            return client; // Default fallthrough
        }

        private Point MapToScreen(Point pPct, Rectangle imgRect)
        {
            int x = imgRect.Left + (int)(pPct.X / 100.0 * imgRect.Width);
            int y = imgRect.Top + (int)(pPct.Y / 100.0 * imgRect.Height);
            return new Point(x, y);
        }

        private Point MapToPercent(Point pScreen, Rectangle imgRect)
        {
            // Clamp to rect
            int xVal = Math.Max(imgRect.Left, Math.Min(pScreen.X, imgRect.Right));
            int yVal = Math.Max(imgRect.Top, Math.Min(pScreen.Y, imgRect.Bottom));

            // Rel
            int dx = xVal - imgRect.Left;
            int dy = yVal - imgRect.Top;

            int px = (int)((double)dx / imgRect.Width * 100.0);
            int py = (int)((double)dy / imgRect.Height * 100.0);

            return new Point(px, py);
        }

        private void PictureBoxPreview_MouseDown(object sender, MouseEventArgs e)
        {
            if (pictureBoxPreview.Image == null) return;
            
            Rectangle imgRect = GetActualImageRect();
            Point mousePt = e.Location;

            // Check if we clicked a point
            // Check YOLO first (top layer visually usually)
            int yoloIdx = FindHitPoint(_yoloPoints, mousePt, imgRect);
            if (yoloIdx != -1)
            {
                _dragPointIndex = yoloIdx;
                _draggingMotion = false;
                _isDragging = true;
                return;
            }

            // Check Motion
            int motionIdx = FindHitPoint(_motionPoints, mousePt, imgRect);
            if (motionIdx != -1)
            {
                _dragPointIndex = motionIdx;
                _draggingMotion = true;
                _isDragging = true;
                return;
            }
        }

        private int FindHitPoint(List<Point> points, Point mouse, Rectangle imgRect)
        {
            for (int i = 0; i < points.Count; i++)
            {
                Point screenPt = MapToScreen(points[i], imgRect);
                double dist = Math.Sqrt(Math.Pow(screenPt.X - mouse.X, 2) + Math.Pow(screenPt.Y - mouse.Y, 2));
                if (dist <= POINT_RADIUS * 1.5) // A bit forgiving
                {
                    return i;
                }
            }
            return -1;
        }

        private void PictureBoxPreview_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && _dragPointIndex != -1)
            {
                Rectangle imgRect = GetActualImageRect();
                Point newPct = MapToPercent(e.Location, imgRect);

                if (_draggingMotion)
                {
                    _motionPoints[_dragPointIndex] = newPct;
                }
                else
                {
                    _yoloPoints[_dragPointIndex] = newPct;
                }
                
                pictureBoxPreview.Invalidate(); // Redraw
            }
            else
            {
                // Cursor feedback
                Rectangle imgRect = GetActualImageRect();
                if (FindHitPoint(_yoloPoints, e.Location, imgRect) != -1 || 
                    FindHitPoint(_motionPoints, e.Location, imgRect) != -1)
                {
                    pictureBoxPreview.Cursor = Cursors.Hand;
                }
                else
                {
                    pictureBoxPreview.Cursor = Cursors.Default;
                }
            }
        }

        private void PictureBoxPreview_MouseUp(object sender, MouseEventArgs e)
        {
            _isDragging = false;
            _dragPointIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Save to SystemParameters and DB
                string p = _direction; // "IN" or "OUT"
                
                SystemParameters.UpdatePoints($"{p}_MOTION", _motionPoints);
                SystemParameters.UpdatePoints($"{p}_YOLO", _yoloPoints);

                MessageBox.Show("Ayarlar başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme hatası: " + ex.Message);
            }
        }

        private void btnResetMotion_Click(object sender, EventArgs e)
        {
            ResetPoints(ref _motionPoints, 20, 20, 80, 80);
            pictureBoxPreview.Invalidate();
        }

        private void btnResetYolo_Click(object sender, EventArgs e)
        {
            ResetPoints(ref _yoloPoints, 25, 25, 75, 75);
            pictureBoxPreview.Invalidate();
        }

        private void CameraSettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isUsingSharedStream)
            {
                // Just unsubscribe
                if (_sharedWorker != null)
                {
                    _sharedWorker.FrameReceived -= SharedWorker_FrameReceived;
                }
            }
            else
            {
                // Dispose private capture
                _privateCapture?.Stop();
                _privateCapture?.Dispose();
            }
        }
    }
}
