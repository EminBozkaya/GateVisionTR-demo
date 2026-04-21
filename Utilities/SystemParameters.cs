using System;
using System.Collections.Generic;
using System.Drawing;
using WinForms_RTSP_Player.Data;

namespace WinForms_RTSP_Player.Utilities
{
    /// <summary>
    /// Sistem genelinde kullanılan parametrelerin tek noktadan yönetimi.
    /// Uygulama başlangıcında bir kez yüklenecek ve runtime boyunca sabit kalacak.
    /// </summary>
    public static class SystemParameters
    {
        public static event Action ParametersChanged;
        // Kamera & Akış Ayarları (DB'de saniye olarak saklanır)
        public static int HeartbeatTimerSeconds { get; private set; } = 3600; //60 dk - Sistem Sağlığı Kontrol Zaman Aralığı
        public static int PlateMinimumLength { get; private set; } = 6; // Minimum Plaka Karakter Sayısı
        public static int PlateMaximumLength { get; private set; } = 13; // Maksimum Plaka Karakter Sayısı
        public static int CameraErrorLogInterval { get; private set; } = 600; // Kamera Hata Logu Gönderim Aralığı (saniye)

        // UI Gösterim Süreleri (DB'de saniye olarak saklanır)
        public static int AuthorizedPlateShowSeconds { get; private set; } = 45; //45 sn - Kayıtlı Araç Plaka Gösterim Süresi
        public static int UnAuthorizedPlateShowSeconds { get; private set; } = 10; //10 sn - Kayıtsız Araç Plaka Gösterim Süresi
        public static int DuplicateOwnerShowSeconds { get; private set; } = 15; //15 sn - Aynı Kişiye Ait İkinci Araç Uyarı Gösterim Süresi

        public static int LogDisplayDays { get; private set; } = 3; // Varsayılan Log Gösterim Son Gün Sayısı (geçmiş)

        // Erişim Karar Parametreleri
        public static int UNAUTHORIZED_COOLDOWN_SECONDS { get; private set; } = 300; //300 sn (5 dk) - Kayıtsız Aynı Araç Log Kaydı Bekleme Süresi
        public static int GATE_LOCK_SECONDS { get; private set; } = 45; //45 sn - Kapı Açılma Bekleme Süresi
        public static int AutoCloseSeconds { get; private set; } = 45; //45 sn - Kapı Açıldıktan Sonra Otomatik Kapatma Süresi (0 = devre dışı)
        public static int CROSS_DIRECTION_COOLDOWN_SECONDS { get; private set; } = 60; //60 sn - Aynı Araç Giriş-Çıkış Bekleme Süresi
        public static int MaxAllowedVehiclesPerOwner { get; private set; } = 1; //1 - Aynı Kişiye Ait Eş Zamanlı İzin Verilen Maksimum Araç Sayısı
        public static int DuplicateOwnerCooldownSeconds { get; private set; } = 300; //300 sn - İkinci Araç Engeli Sonrası Yeniden Log Bekleme Süresi

        // Veri Temizleme Parametreleri
        public static int LogRetentionDays { get; private set; } = 15; //Logların Saklanacağı Gün Sayısı (Varsayılan: 15)

        // Motion Detection Parametreleri
        public static double MotionThreshold { get; private set; } = 0.5; // Hareket Tespit Eşiği (%)
        public static float MotionDebounceSeconds { get; private set; } = 2f; // Hareket Debounce Süresi (saniye)

        // ONNX Model Parametreleri
        public static float PlateDetectionConfidence { get; private set; } = 10f; // Plaka Tespit Doğruluk Eşiği (%)
        public static float OcrConfidence { get; private set; } = 3.5f; // OCR Doğruluk Eşiği (%) - fast-plate-ocr düşük güven ölçeği kullanır. (En düşük:3 En hassas:7)
        public static float UnAuthorizedConfidenceThreshold { get; private set; } = 6.3f; //Kayıtsız Araç Plaka Okuma Doğruluk Eşiği (%)

        // ROI (Region of Interest) Parametreleri - 8 Noktali Poligon (Point Listesi)
        // Her biri 8 adet Point içerir (0-100 arası yüzdesel koordinat)

        public static List<Point> IN_MOTION_POINTS { get; private set; } = new List<Point>();
        public static List<Point> IN_YOLO_POINTS { get; private set; } = new List<Point>();
        
        public static List<Point> OUT_MOTION_POINTS { get; private set; } = new List<Point>();
        public static List<Point> OUT_YOLO_POINTS { get; private set; } = new List<Point>();


        // Model Dosya Yolları
        public static string PlateDetectionModelPath =>
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "yolov11m-plate-detection.onnx");
        public static string OcrModelPath =>
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "fast-plate-ocr.onnx");

        /// <summary>
        /// Parametreleri veritabanından bir kez yükler. Hatalı okumalarda varsayılan değerler korunur.
        /// </summary>
        public static void Load()
        {
            try
            {
                var db = DatabaseManager.Instance;

                // Zaman parametrelerini DB'de ve kod tarafında saniye olarak kullan
                HeartbeatTimerSeconds = GetInt(db, "HeartbeatTimerInterval", HeartbeatTimerSeconds);      // 60 dk
                PlateMinimumLength = GetInt(db, "PlateMinimumLength", PlateMinimumLength);
                PlateMaximumLength = GetInt(db, "PlateMaximumLength", PlateMaximumLength);
                CameraErrorLogInterval = GetInt(db, "CameraErrorLogInterval", CameraErrorLogInterval);

                AuthorizedPlateShowSeconds = GetInt(db, "AuthorizedPlateShowTime", AuthorizedPlateShowSeconds);      // 45 sn
                UnAuthorizedPlateShowSeconds = GetInt(db, "UnAuthorizedPlateShowTime", UnAuthorizedPlateShowSeconds);  // 10 sn
                DuplicateOwnerShowSeconds = GetInt(db, "DuplicateOwnerShowSeconds", DuplicateOwnerShowSeconds);        // 15 sn

                UNAUTHORIZED_COOLDOWN_SECONDS = GetInt(db, "UNAUTHORIZED_COOLDOWN_SECONDS", UNAUTHORIZED_COOLDOWN_SECONDS);
                GATE_LOCK_SECONDS = GetInt(db, "GATE_LOCK_SECONDS", GATE_LOCK_SECONDS);
                AutoCloseSeconds = GetInt(db, "AutoCloseSeconds", AutoCloseSeconds);
                CROSS_DIRECTION_COOLDOWN_SECONDS = GetInt(db, "CROSS_DIRECTION_COOLDOWN_SECONDS", CROSS_DIRECTION_COOLDOWN_SECONDS);
                MaxAllowedVehiclesPerOwner = GetInt(db, "MaxAllowedVehiclesPerOwner", MaxAllowedVehiclesPerOwner);     // 1
                DuplicateOwnerCooldownSeconds = GetInt(db, "DuplicateOwnerCooldownSeconds", DuplicateOwnerCooldownSeconds); // 300

                UnAuthorizedConfidenceThreshold = GetFloat(db, "UnAuthorizedConfidenceThreshold", UnAuthorizedConfidenceThreshold);

                LogDisplayDays = GetInt(db, "LogDisplayDays", LogDisplayDays);

                // Motion Detection Parametreleri
                MotionThreshold = GetDouble(db, "MotionThreshold", MotionThreshold);
                MotionDebounceSeconds = GetFloat(db, "MotionDebounceSeconds", MotionDebounceSeconds);

                PlateDetectionConfidence = GetFloat(db, "PlateDetectionConfidence", PlateDetectionConfidence);
                OcrConfidence = GetFloat(db, "OcrConfidence", OcrConfidence);

                // ROI Points Loading
                IN_MOTION_POINTS = LoadPoints(db, "IN_MOTION", GetDefaultOctagon(20, 20, 80, 80));
                IN_YOLO_POINTS = LoadPoints(db, "IN_YOLO", GetDefaultOctagon(25, 25, 75, 75));
                
                OUT_MOTION_POINTS = LoadPoints(db, "OUT_MOTION", GetDefaultOctagon(20, 20, 80, 80));
                OUT_YOLO_POINTS = LoadPoints(db, "OUT_YOLO", GetDefaultOctagon(25, 25, 75, 75));


                // Bilgilendir
                ParametersChanged?.Invoke();
            }
            catch (Exception ex)
            {
                // Bu aşamada veritabanına log atmak riskli olabilir, en azından konsola yazalım
                Console.WriteLine($"[{DateTime.Now}] SystemParameters.Load hatası: {ex.Message}");
            }
        }

        public static void UpdatePoints(string prefix, List<Point> points)
        {
            try
            {
                var db = DatabaseManager.Instance;
                // Update in memory
                if (prefix == "IN_MOTION") IN_MOTION_POINTS = points;
                else if (prefix == "IN_YOLO") IN_YOLO_POINTS = points;
                else if (prefix == "OUT_MOTION") OUT_MOTION_POINTS = points;
                else if (prefix == "OUT_YOLO") OUT_YOLO_POINTS = points;

                // Save to DB
                for (int i = 0; i < points.Count; i++)
                {
                    db.UpdateSystemParameterByName($"{prefix}_P{i}_X", points[i].X.ToString());
                    db.UpdateSystemParameterByName($"{prefix}_P{i}_Y", points[i].Y.ToString());
                }
                
                // Notify
                ParametersChanged?.Invoke();
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving points: " + ex.Message);
            }
        }

        private static List<Point> LoadPoints(DatabaseManager db, string prefix, List<Point> defaults)
        {
            var points = new List<Point>();
            bool allFound = true;
            for (int i = 0; i < 8; i++)
            {
                string xStr = db.GetSystemParameter($"{prefix}_P{i}_X", null, null, false);
                string yStr = db.GetSystemParameter($"{prefix}_P{i}_Y", null, null, false);

                if (xStr != null && yStr != null && int.TryParse(xStr, out int x) && int.TryParse(yStr, out int y))
                {
                    points.Add(new Point(x, y));
                }
                else
                {
                    allFound = false;
                }
            }

            if (!allFound || points.Count != 8)
            {
                // If any missing, save defaults to DB and return defaults
                for (int i = 0; i < defaults.Count; i++)
                {
                    db.UpdateSystemParameterByName($"{prefix}_P{i}_X", defaults[i].X.ToString());
                    db.UpdateSystemParameterByName($"{prefix}_P{i}_Y", defaults[i].Y.ToString());
                }
                return new List<Point>(defaults);
            }

            return points;
        }

        private static List<Point> GetDefaultOctagon(int left, int top, int right, int bottom)
        {
            // Create 8 points approximating the rectangle
            // Top edge (3), Right edge (1), Bottom edge (3), Left edge (1) -> Total 8
            // 0: Top-Left
            // 1: Top-Mid
            // 2: Top-Right
            // 3: Right-Mid
            // 4: Bottom-Right
            // 5: Bottom-Mid
            // 6: Bottom-Left
            // 7: Left-Mid
            
            var list = new List<Point>();
            int width = right - left;
            int height = bottom - top;
            int cx = left + width / 2;
            int cy = top + height / 2;

            list.Add(new Point(left, top));      // 0: TL
            list.Add(new Point(cx, top));        // 1: T_Mid
            list.Add(new Point(right, top));     // 2: TR
            list.Add(new Point(right, cy));      // 3: R_Mid
            list.Add(new Point(right, bottom));  // 4: BR
            list.Add(new Point(cx, bottom));     // 5: B_Mid
            list.Add(new Point(left, bottom));   // 6: BL
            list.Add(new Point(left, cy));       // 7: L_Mid
            
            return list;
        }

        private static int GetInt(DatabaseManager db, string name, int defaultValue, bool autoCreate = true)
        {
            string raw = db.GetSystemParameter(name, defaultValue.ToString(), null, autoCreate);
            if (int.TryParse(raw, out int value))
                return value;

            return defaultValue;
        }


        private static double GetDouble(DatabaseManager db, string name, double defaultValue)
        {
            string raw = db.GetSystemParameter(name, defaultValue.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (double.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double value))
                return value;

            return defaultValue;
        }

        private static float GetFloat(DatabaseManager db, string name, float defaultValue)
        {
            string raw = db.GetSystemParameter(name, defaultValue.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (float.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value))
                return value;

            return defaultValue;
        }
    }
}
