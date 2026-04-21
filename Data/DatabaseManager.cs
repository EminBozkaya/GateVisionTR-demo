using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player.Data
{
    public class DatabaseManager
    {
        private static DatabaseManager _instance;
        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DatabaseManager();
                }
                return _instance;
            }
        }
        private readonly string _connectionString;
        private readonly string _dbPath;

        // Plaka Önbellek Sistemi
        private static List<string> _activePlatesCache = null;
        private static readonly object _cacheLock = new object();
        private static bool _isCacheInitialized = false;

        private DatabaseManager()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PlateDatabase.db");
            _connectionString = $"Data Source={_dbPath}";
            InitializeDatabase();

            // Önbelleği ilk kez yükle
            LoadPlatesCache();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(_dbPath))
            {
                CreateDatabase();
            }

            // Mevcut veritabanında eksik parametreler varsa ekle
            InsertSystemDefaultParameters();
        }

        private void UpdateSchema()
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    // AccessLog tablosunda PlateOwner kontrolü
                    bool columnExists = false;
                    using (var command = new SqliteCommand("PRAGMA table_info(AccessLog)", connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (reader["name"].ToString() == "PlateOwner")
                                {
                                    columnExists = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (!columnExists)
                    {
                        using (var command = new SqliteCommand("ALTER TABLE AccessLog ADD COLUMN PlateOwner TEXT", connection))
                        {
                            command.ExecuteNonQuery();
                        }
                        //Console.WriteLine("Şema güncellendi: PlateOwner kolonu eklendi.");
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Şema güncelleme hatası: {ex.Message}");
#endif
            }
        }

        private void CreateDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                // Plaka tablosu - izinli plakalar
                string createPlatesTable = @"
                    CREATE TABLE Plates (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PlateNumber TEXT UNIQUE NOT NULL,
                        PhoneNumber TEXT,
                        OwnerName TEXT NOT NULL,
                        VehicleType TEXT,
                        AptName TEXT NOT NULL,
                        AptNumber TEXT NOT NULL,
                        AptKey TEXT NOT NULL,
                        IsActive INTEGER DEFAULT 1,
                        CreatedDate DATETIME DEFAULT (datetime('now', 'localtime')),
                        UpdatedDate DATETIME DEFAULT (datetime('now', 'localtime'))
                    )";

                // Giriş/çıkış log tablosu
                string createAccessLogTable = @"
                    CREATE TABLE AccessLog (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PlateNumber TEXT NOT NULL,
                        PlateOwner TEXT,
                        AccessType TEXT NOT NULL, -- 'IN' veya 'OUT'
                        AccessTime DATETIME DEFAULT (datetime('now', 'localtime')),
                        IsAuthorized INTEGER DEFAULT 0,
                        Confidence REAL,
                        Notes TEXT
                    )";

                // Sistem log tablosu
                string createSystemLogTable = @"
                    CREATE TABLE SystemLog (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        LogLevel TEXT NOT NULL, -- 'INFO', 'WARNING', 'ERROR'
                        Message TEXT NOT NULL,
                        Component TEXT,
                        LogTime DATETIME DEFAULT (datetime('now', 'localtime')),
                        Details TEXT
                    )";

                // Sistem parametreleri tablosu
                string createSystemParameterTable = @"
                    CREATE TABLE SystemParameter (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT UNIQUE NOT NULL,
                        Value TEXT NOT NULL,
                        Detail TEXT,
                        CreatedDate DATETIME DEFAULT (datetime('now', 'localtime')),
                        UpdatedDate DATETIME DEFAULT (datetime('now', 'localtime'))
                    )";

                using (var command = new SqliteCommand(createPlatesTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SqliteCommand(createAccessLogTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SqliteCommand(createSystemLogTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SqliteCommand(createSystemParameterTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Sistem default parametreleri ekle
                InsertSystemDefaultParameters();

                //// Örnek plaka verileri ekle
                //InsertSamplePlates();
            }
        }

        private void InsertSystemDefaultParameters()
        {
            try
            {
                // Veri Tabanı ile iligili Parametreler ve değerleri:
                AddSystemParameter("LogRetentionDays", "15", "Logların Saklanacağı Gün Sayısı (gün)");
                AddSystemParameter("LogDisplayDays", "3", "Log Ekranlarında Varsayılan Gösterilecek Gün Sayısı (gün)");

                // Kamera & Akış Ayarları (DB'de saniye olarak saklanır)
                AddSystemParameter("HeartbeatTimerInterval", "3600", "Sistem Sağlığı Kontrol Zaman Aralığı (saniye)");
                AddSystemParameter("PlateMinimumLength", "6", "Minimum Plaka Karakter Sayısı");
                AddSystemParameter("PlateMaximumLength", "13", "Maksimum Plaka Karakter Sayısı");
                AddSystemParameter("CameraErrorLogInterval", "600", "Kamera Hata Logu Gönderim Aralığı (saniye)");

                // UI Gösterim Süreleri (DB'de saniye olarak saklanır)
                AddSystemParameter("AuthorizedPlateShowTime", "45", "Kayıtlı Araç Plaka Gösterim Süresi (saniye)");
                AddSystemParameter("UnAuthorizedPlateShowTime", "10", "Kayıtsız Araç Plaka Gösterim Süresi (saniye)");
                AddSystemParameter("DuplicateOwnerShowSeconds", "15", "Aynı Kişiye Ait Max Araç Uyarı Gösterim Süresi");

                // Erişim Karar Parametreleri
                AddSystemParameter("UNAUTHORIZED_COOLDOWN_SECONDS", "300", "Kayıtsız Aynı Araç Log Kaydı Bekleme Süresi (saniye)");
                AddSystemParameter("GATE_LOCK_SECONDS", "45", "Kapı Açılma Bekleme Süresi (saniye)");
                AddSystemParameter("AutoCloseSeconds", "45", "Kapı Açıldıktan Sonra Otomatik Kapatma Süresi (saniye)(0 = devre dışı)");
                AddSystemParameter("CROSS_DIRECTION_COOLDOWN_SECONDS", "60", "Aynı Araç Giriş-Çıkış Bekleme Süresi (saniye)");

                AddSystemParameter("MaxAllowedVehiclesPerOwner", "1", "Aynı Kişiye Ait Eş Zamanlı İzin Verilen Maksimum Araç Sayısı");
                AddSystemParameter("DuplicateOwnerCooldownSeconds", "300", "İkinci Araç Engeli Sonrası Yeniden Log Bekleme Süresi (saniye)");

                // Hareket Algılama Parametreleri
                AddSystemParameter("MotionThreshold", "0.5", "Hareket Tespit Eşiği (%)");
                AddSystemParameter("MotionDebounceSeconds", "2", "Ardışık Hareket Algılama Bekleme Süresi (saniye)");

                // Yapay Zeka Model Parametreleri
                AddSystemParameter("PlateDetectionConfidence", "10", "YOLO Plaka Tespit Doğruluk Eşiği (%)");
                AddSystemParameter("OcrConfidence", "3.5", "OCR Karakter Okuma Doğruluk Eşiği (%)");
                AddSystemParameter("UnAuthorizedConfidenceThreshold", "6.3", "Kayıtsız Araç Plaka Okuma Doğruluk Eşiği (%)");

                // Giriş Kamerası ROI Parametreleri (POLİGONAL - 8 Nokta)
                AddDefaultPolygonParams("IN_MOTION", 20, 20, 80, 80, "Giriş Kamerası Hareket Alanı");
                AddDefaultPolygonParams("IN_YOLO", 25, 25, 75, 75, "Giriş Kamerası Plaka Tespit Alanı");

                // Çıkış Kamerası ROI Parametreleri (POLİGONAL - 8 Nokta)
                AddDefaultPolygonParams("OUT_MOTION", 20, 20, 80, 80, "Çıkış Kamerası Hareket Alanı");
                AddDefaultPolygonParams("OUT_YOLO", 25, 25, 75, 75, "Çıkış Kamerası Plaka Tespit Alanı");
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Default sistem parametreleri ekleme hatası: {ex.Message}");
#endif
            }
        }

        private void AddDefaultPolygonParams(string prefix, int left, int top, int right, int bottom, string desc)
        {
            // Calculate 8 points (Octagon approximation of the rectangle)
            int width = right - left;
            int height = bottom - top;
            int cx = left + width / 2;
            int cy = top + height / 2;

            var points = new List<System.Drawing.Point>
            {
                new System.Drawing.Point(left, top),      // P0: TL
                new System.Drawing.Point(cx, top),        // P1: T_Mid
                new System.Drawing.Point(right, top),     // P2: TR
                new System.Drawing.Point(right, cy),      // P3: R_Mid
                new System.Drawing.Point(right, bottom),  // P4: BR
                new System.Drawing.Point(cx, bottom),     // P5: B_Mid
                new System.Drawing.Point(left, bottom),   // P6: BL
                new System.Drawing.Point(left, cy)        // P7: L_Mid
            };

            for (int i = 0; i < points.Count; i++)
            {
                AddSystemParameter($"{prefix}_P{i}_X", points[i].X.ToString(), $"{desc} Nokta {i} X");
                AddSystemParameter($"{prefix}_P{i}_Y", points[i].Y.ToString(), $"{desc} Nokta {i} Y");
            }
        }

        public bool AddSystemParameter(string parameterName, string parameterValue, string parameterDetail)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    // Var mı kontrol et
                    string checkQuery = "SELECT COUNT(1) FROM SystemParameter WHERE Name = @Name";
                    using (var checkCmd = new SqliteCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Name", parameterName);
                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0) return true; // Zaten var
                    }

                    string query = @"
                        INSERT INTO SystemParameter (Name, Value, Detail, CreatedDate, UpdatedDate) 
                        VALUES (@Name, @Value, @Detail, datetime('now', 'localtime'), datetime('now', 'localtime'))";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", parameterName);
                        command.Parameters.AddWithValue("@Value", parameterValue);
                        command.Parameters.AddWithValue("@Detail", parameterDetail);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Parametre ekleme hatası: {ex.Message}");
#endif
                return false;
            }
        }

        public bool UpdateSystemParameter(int id, string parameterValue, string newDetail = null)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE SystemParameter 
                        SET Value = @Value,
                            Detail = COALESCE(@Detail, Detail),
                            UpdatedDate = datetime('now', 'localtime')
                        WHERE Id = @Id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@Value", parameterValue);
                        command.Parameters.AddWithValue("@Detail", (object)newDetail ?? DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Parametre güncelleme hatası: {ex.Message}");
#endif
                return false;
            }
        }

        public bool UpdateSystemParameterByName(string name, string parameterValue)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE SystemParameter 
                        SET Value = @Value,
                            UpdatedDate = datetime('now', 'localtime')
                        WHERE Name = @Name";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Value", parameterValue);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Parametre (Name) güncelleme hatası: {ex.Message}");
#endif
                return false;
            }
        }

        public DataTable GetAllSystemParameters()
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"SELECT Id, Name, Detail, Value, CreatedDate, UpdatedDate 
                                     FROM SystemParameter 
                                     ORDER BY Name";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Sistem parametreleri listeleme hatası: {ex.Message}");
#endif
                return new DataTable();
            }
        }

        public bool DeleteSystemParameter(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM SystemParameter WHERE Id = @Id";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Parametre silme hatası: {ex.Message}");
#endif
                return false;
            }
        }

        /// <summary>
        /// Tek bir sistem parametresini döner. Kayıt yoksa, varsa verilen varsayılan değerle oluşturur.
        /// </summary>
        public string GetSystemParameter(string parameterName, string defaultValue = null, string defaultDetail = null, bool autoCreate = true)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    // Önce var mı diye bak
                    string selectQuery = @"SELECT Value FROM SystemParameter WHERE Name = @Name LIMIT 1";
                    using (var command = new SqliteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Name", parameterName);
                        var result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                    }

                    // Kayıt yok, default değer verilmişse ve autoCreate aktifse otomatik oluştur
                    if (defaultValue != null && autoCreate)
                    {
                        string detailToUse = defaultDetail ?? $"Otomatik oluşturulan varsayılan değer ({parameterName})";

                        string insertQuery = @"
                            INSERT INTO SystemParameter (Name, Value, Detail, CreatedDate, UpdatedDate)
                            VALUES (@Name, @Value, @Detail, datetime('now', 'localtime'), datetime('now', 'localtime'))";

                        using (var insertCommand = new SqliteCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue("@Name", parameterName);
                            insertCommand.Parameters.AddWithValue("@Value", defaultValue);
                            insertCommand.Parameters.AddWithValue("@Detail", detailToUse);
                            insertCommand.ExecuteNonQuery();
                        }

                        return defaultValue;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Sistem parametresi okuma hatası ({parameterName}): {ex.Message}");
#endif
            }

            return defaultValue;
        }

        //        public bool DeleteSystemParameterByName(string name)
        //        {
        //            try
        //            {
        //                using (var connection = new SqliteConnection(_connectionString))
        //                {
        //                    connection.Open();
        //                    string query = "DELETE FROM SystemParameter WHERE Name = @Name";
        //                    using (var command = new SqliteCommand(query, connection))
        //                    {
        //                        command.Parameters.AddWithValue("@Name", name);
        //                        command.ExecuteNonQuery();
        //                    }
        //                }
        //                return true;
        //            }
        //            catch (Exception ex)
        //            {
        //#if DEBUG
        //                Console.WriteLine($"[{DateTime.Now}] Parametre silme hatası: {ex.Message}");
        //#endif
        //                return false;
        //            }
        //        }


        private void InsertSamplePlates()
        {
            string[] samplePlates = {
                "55ABC75",
                "34DEF123",
                "06GHI456",
                "35JKL789",
                "16MNO012"
            };

            foreach (string plate in samplePlates)
            {
                AddPlate(plate, "", "Örnek Araç Sahibi", "Binek Araç", "A Blok", "1", "A Blok-1");
            }
        }

        public bool AddPlate(string plateNumber, string phoneNumber, string ownerName, string vehicleType, string aptName, string aptNumber, string aptKey)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO Plates (PlateNumber, PhoneNumber, OwnerName, VehicleType, AptName, AptNumber, AptKey, CreatedDate, UpdatedDate) 
                        VALUES (@PlateNumber, @PhoneNumber, @OwnerName, @VehicleType, @AptName, @AptNumber, @AptKey, datetime('now', 'localtime'), datetime('now', 'localtime'))";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber ?? "");
                        command.Parameters.AddWithValue("@OwnerName", ownerName);
                        command.Parameters.AddWithValue("@VehicleType", vehicleType ?? "");
                        command.Parameters.AddWithValue("@AptName", aptName);
                        command.Parameters.AddWithValue("@AptNumber", aptNumber);
                        command.Parameters.AddWithValue("@AptKey", aptKey);
                        command.ExecuteNonQuery();
                    }
                }

                // Önbelleği güncelle
                RefreshPlatesCache();

                return true;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka ekleme hatası", "DatabaseManager.AddPlate", ex.ToString());
                return false;
            }
        }

        public bool AddPlate(string plateNumber, string phoneNumber, string ownerName, string vehicleType, string aptName, string aptNumber, string aptKey, bool isActive)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO Plates (PlateNumber, PhoneNumber, OwnerName, VehicleType, AptName, AptNumber, AptKey, IsActive, CreatedDate, UpdatedDate) 
                        VALUES (@PlateNumber, @PhoneNumber, @OwnerName, @VehicleType, @AptName, @AptNumber, @AptKey, @IsActive, datetime('now', 'localtime'), datetime('now', 'localtime'))";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber ?? "");
                        command.Parameters.AddWithValue("@OwnerName", ownerName);
                        command.Parameters.AddWithValue("@VehicleType", vehicleType ?? "");
                        command.Parameters.AddWithValue("@AptName", aptName);
                        command.Parameters.AddWithValue("@AptNumber", aptNumber);
                        command.Parameters.AddWithValue("@AptKey", aptKey);
                        command.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
                        command.ExecuteNonQuery();
                    }
                }

                // Önbelleği güncelle
                RefreshPlatesCache();

                return true;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka ekleme hatası (Parametreli)", "DatabaseManager.AddPlate", ex.ToString());
                return false;
            }
        }

        public bool UpdatePlate(int id, string plateNumber, string phoneNumber, string ownerName, string vehicleType, string aptName, string aptNumber, string aptKey)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE Plates 
                        SET PlateNumber = @PlateNumber, 
                            PhoneNumber = @PhoneNumber,
                            OwnerName = @OwnerName, 
                            VehicleType = @VehicleType,
                            AptName = @AptName,
                            AptNumber = @AptNumber,
                            AptKey = @AptKey,
                            UpdatedDate = datetime('now', 'localtime')
                        WHERE Id = @Id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber ?? "");
                        command.Parameters.AddWithValue("@OwnerName", ownerName);
                        command.Parameters.AddWithValue("@VehicleType", vehicleType ?? "");
                        command.Parameters.AddWithValue("@AptName", aptName);
                        command.Parameters.AddWithValue("@AptNumber", aptNumber);
                        command.Parameters.AddWithValue("@AptKey", aptKey);
                        command.ExecuteNonQuery();
                    }
                }

                // Önbelleği güncelle
                RefreshPlatesCache();

                return true;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka güncelleme hatası", "DatabaseManager.UpdatePlate", ex.ToString());
                return false;
            }
        }

        public bool UpdatePlate(int id, string plateNumber, string phoneNumber, string ownerName, string vehicleType, string aptName, string aptNumber, string aptKey, bool isActive)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE Plates 
                        SET PlateNumber = @PlateNumber, 
                            PhoneNumber = @PhoneNumber,
                            OwnerName = @OwnerName, 
                            VehicleType = @VehicleType,
                            AptName = @AptName,
                            AptNumber = @AptNumber,
                            AptKey = @AptKey,
                            IsActive = @IsActive,
                            UpdatedDate = datetime('now', 'localtime')
                        WHERE Id = @Id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber ?? "");
                        command.Parameters.AddWithValue("@OwnerName", ownerName);
                        command.Parameters.AddWithValue("@VehicleType", vehicleType ?? "");
                        command.Parameters.AddWithValue("@AptName", aptName);
                        command.Parameters.AddWithValue("@AptNumber", aptNumber);
                        command.Parameters.AddWithValue("@AptKey", aptKey);
                        command.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
                        command.ExecuteNonQuery();
                    }
                }

                // Önbelleği güncelle
                RefreshPlatesCache();

                return true;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka güncelleme hatası (Parametreli)", "DatabaseManager.UpdatePlate", ex.ToString());
                return false;
            }
        }

        public bool IsPlateExists(string plateNumber)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    // Herhangi bir boşluk karakterini ve büyük-küçük harf duyarlılığını kaldırmak için SQL tarafında da benzer bir işlem yapabiliriz, 
                    // ancak uygulama tarafında zaten temizlenmiş plakayı gönderiyoruz.
                    // Yine de aktif/pasif farketmeksizin kontrol edilmesi dendiği için IsActive filtresi koymuyoruz.
                    string query = "SELECT COUNT(*) FROM Plates WHERE REPLACE(PlateNumber, ' ', '') = @PlateNumber";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber.Replace(" ", "").ToUpper());
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Plaka varlık kontrol hatası: {ex.Message}");
#endif
                return false;
            }
        }

        public bool SoftDeletePlate(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Plates SET IsActive = 0, UpdatedDate = datetime('now', 'localtime') WHERE Id = @Id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.ExecuteNonQuery();
                    }
                }

                // Önbelleği güncelle
                RefreshPlatesCache();

                return true;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka pasife çekme hatası", "DatabaseManager.SoftDeletePlate", ex.ToString());
                return false;
            }
        }

        public bool HardDeletePlate(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Plates WHERE Id = @Id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.ExecuteNonQuery();
                    }
                }

                // Önbelleği güncelle
                RefreshPlatesCache();

                return true;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka kalıcı silme hatası", "DatabaseManager.HardDeletePlate", ex.ToString());
                return false;
            }
        }

        public bool TryAuthorizePlate(string ocrPlate, out string matchedDbPlate)
        {
            matchedDbPlate = null;

            if (string.IsNullOrEmpty(ocrPlate))
                return false;

            // Önbellekten plaka listesini al (thread-safe)
            List<string> plates;
            lock (_cacheLock)
            {
                // Önbellek henüz yüklenmemişse yükle
                if (!_isCacheInitialized || _activePlatesCache == null)
                {
                    LoadPlatesCache();
                }

                // Önbelleğin bir kopyasını al (lock dışında işlem yapmak için)
                plates = new List<string>(_activePlatesCache);
            }

            foreach (var dbPlate in plates)
            {
                if (IsMatchAccordingToRules(dbPlate, ocrPlate))
                {
                    matchedDbPlate = dbPlate;
                    return true;
                }
            }

            return false;
        }
        private bool IsMatchAccordingToRules(string db, string ocr)
        {
            int dbLen = db.Length;
            int ocrLen = ocr.Length;

            // === LENGTH EŞİT ===
            if (dbLen == ocrLen)
            {
                int matchCount = CountSequentialMatches(db, ocr);

                if (dbLen == 8 && matchCount >= 7)
                    return true;

                if (dbLen == 7 && matchCount >= 6)
                    return true;

                return false;
            }

            // === OCR 1 KARAKTER KISA ===
            if (dbLen == ocrLen + 1)
            {
                // Baştan drop
                if (db.Substring(1) == ocr)
                    return true;

                // Sondan drop
                if (db.Substring(0, dbLen - 1) == ocr)
                    return true;
            }

            return false;
        }

        private int CountSequentialMatches(string a, string b)
        {
            int count = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == b[i])
                    count++;
            }
            return count;
        }


        public bool IsPlateAuthorized(string plateNumber)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM Plates WHERE PlateNumber = @PlateNumber AND IsActive = 1";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Plaka kontrol hatası: {ex.Message}");
#endif
                return false;
            }
        }

        public string GetPlateOwner(string plateNumber)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    // AptKey döndürelim ki MaxAllowed limitleri vs aynı hane için geçerli olsun,
                    // fakat log ekranında görünüm için PlateOwner kolonu var.
                    // İstek AptKey üzerinden çalışmasıydı. 
                    // Ancak "AccessLog'daki PlateOwner" kısmında tam ad göstermek isteyebilir. 
                    // O yüzden planımda DB'de AccessLog "PlateOwner" sütununda halen Ad+Soyad ya da AptKey yazabilir.
                    string query = "SELECT AptKey FROM Plates WHERE PlateNumber = @PlateNumber AND IsActive = 1";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        var result = command.ExecuteScalar();
                        return result != null ? result.ToString() : "";
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Araç sahibi/AptKey bulma hatası: {ex.Message}");
#endif
                return "";
            }
        }

        public string GetPlateOwnerNameOnly(string plateNumber)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT OwnerName FROM Plates WHERE PlateNumber = @PlateNumber AND IsActive = 1";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        var result = command.ExecuteScalar();
                        return result != null ? result.ToString() : "";
                    }
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        /// <summary>
        /// Belirtilen apartmanın tüm plakalarına ait en son geçerli AccessLog kaydının
        /// AccessType değerini döndürür. Reddedilmiş giriş denemeleri hariç tutulur.
        /// excludePlate verilirse o plakaya ait kayıtlar sorgu dışında tutulur — böylece
        /// mevcut plakanın kendi IN kaydı "başka araç içeride" kontrolünü yanlış tetiklemez.
        /// Kayıt yoksa null döner.
        /// </summary>
        public string GetOwnerLastAccessType(string aptKey, string excludePlate = null)
        {
            if (string.IsNullOrWhiteSpace(aptKey))
                return null;

            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    string excludeClause = string.IsNullOrWhiteSpace(excludePlate)
                        ? ""
                        : "AND al.PlateNumber != @ExcludePlate";

                    // Silinmiş/pasif plakaların yetim AccessLog kayıtlarının "daire içeride"
                    // kararını yanlış tetiklememesi için Plates ile INNER JOIN yapılır.
                    // GetOwnerVehiclesInsideCount ile simetri: her iki yol da yalnızca aktif
                    // plakaların log geçmişini dikkate alır.
                    string query = $@"
                        SELECT al.AccessType
                        FROM AccessLog al
                        INNER JOIN Plates p
                            ON p.PlateNumber = al.PlateNumber
                            AND p.IsActive = 1
                        WHERE al.PlateOwner = @AptKey
                          {excludeClause}
                          AND (al.Notes IS NULL OR al.Notes NOT LIKE '%Giriş İzni Reddedildi%')
                        ORDER BY al.AccessTime DESC, al.Id DESC
                        LIMIT 1";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AptKey", aptKey);
                        if (!string.IsNullOrWhiteSpace(excludePlate))
                            command.Parameters.AddWithValue("@ExcludePlate", excludePlate);

                        var result = command.ExecuteScalar();
                        return result != null && result != DBNull.Value ? result.ToString() : null;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] GetOwnerLastAccessType hatası: {ex.Message}");
#endif
                return null;
            }
        }

        /// <summary>
        /// Belirtilen apartmana ait kaç aracın şu anda site içinde olduğunu döndürür.
        /// Her plaka için AccessLog'daki son geçerli kaydı (reddedilmiş girişler hariç) kontrol eder.
        /// </summary>
        public int GetOwnerVehiclesInsideCount(string aptKey)
        {
            if (string.IsNullOrWhiteSpace(aptKey))
                return 0;

            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    // Sahibin aktif plakalarından, son geçerli log kaydı IN olanları say.
                    // Reddedilmiş giriş denemeleri (Notes LIKE '%Giriş İzni Reddedildi%') dışarıda bırakılır.
                    string query = @"
                        SELECT COUNT(*) FROM Plates p
                        WHERE p.AptKey = @AptKey
                          AND p.IsActive = 1
                          AND (
                              SELECT al.AccessType
                              FROM AccessLog al
                              WHERE al.PlateNumber = p.PlateNumber
                                AND (al.Notes IS NULL OR al.Notes NOT LIKE '%Giriş İzni Reddedildi%')
                              ORDER BY al.AccessTime DESC, al.Id DESC
                              LIMIT 1
                          ) = 'IN'";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AptKey", aptKey);
                        var result = command.ExecuteScalar();
                        return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] GetOwnerVehiclesInsideCount hatası: {ex.Message}");
#endif
                return 0;
            }
        }

        public void LogAccess(string plateNumber, string plateOwner, string accessType, bool isAuthorized, double confidence = 0, string notes = "")
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO AccessLog (PlateNumber, PlateOwner, AccessType, IsAuthorized, Confidence, AccessTime, Notes) 
                        VALUES (@PlateNumber, @PlateOwner, @AccessType, @IsAuthorized, @Confidence, strftime('%Y-%m-%d %H:%M:%f', 'now', 'localtime'), @Notes)";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PlateNumber", plateNumber);
                        command.Parameters.AddWithValue("@PlateOwner", plateOwner ?? "");
                        command.Parameters.AddWithValue("@AccessType", accessType);
                        command.Parameters.AddWithValue("@IsAuthorized", isAuthorized ? 1 : 0);
                        command.Parameters.AddWithValue("@Confidence", confidence);
                        command.Parameters.AddWithValue("@Notes", notes ?? "");
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Erişim log hatası: {ex.Message}");
#endif
            }
        }

        public void LogSystem(string logLevel, string message, string component = "", string details = "")
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                INSERT INTO SystemLog (LogLevel, Message, LogTime, Component, Details) 
                VALUES (@LogLevel, @Message, strftime('%Y-%m-%d %H:%M:%f', 'now', 'localtime'), @Component, @Details)";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LogLevel", logLevel);
                        command.Parameters.AddWithValue("@Message", message);
                        command.Parameters.AddWithValue("@Component", component);
                        command.Parameters.AddWithValue("@Details", details);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Sistem log hatası: {ex.Message}");
#endif
            }
        }

        public List<string> GetActivePlates()
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT PlateNumber FROM Plates WHERE IsActive = 1 ORDER BY CreatedDate DESC";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        var plates = new List<string>();
                        while (reader.Read())
                        {
                            plates.Add(reader.GetString(0));
                        }
                        return plates;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Plaka listesi alma hatası: {ex.Message}");
#endif
                return new List<string>();
            }
        }

        /// <summary>
        /// Önbelleği veritabanından yükler (thread-safe)
        /// </summary>
        private void LoadPlatesCache()
        {
            lock (_cacheLock)
            {
                try
                {
                    _activePlatesCache = GetActivePlates();
                    _isCacheInitialized = true;

                    LogSystem("INFO",
                        $"Plaka önbelleği yüklendi: {_activePlatesCache.Count} aktif plaka",
                        "DatabaseManager.LoadPlatesCache");

#if DEBUG
                    Console.WriteLine($"[{DateTime.Now}] [INFO] Plaka önbelleği yüklendi: {_activePlatesCache.Count} aktif plaka");
#endif
                }
                catch (Exception ex)
                {
                    LogSystem("ERROR",
                        "Plaka önbelleği yükleme hatası",
                        "DatabaseManager.LoadPlatesCache",
                        ex.ToString());

#if DEBUG
                    Console.WriteLine($"[{DateTime.Now}] [ERROR] Plaka önbelleği yükleme hatası: {ex.Message}");
#endif
                    _activePlatesCache = new List<string>();
                    _isCacheInitialized = false;
                }
            }
        }

        /// <summary>
        /// Önbelleği yeniler (plaka eklendiğinde, güncellendiğinde veya silindiğinde çağrılır)
        /// </summary>
        public void RefreshPlatesCache()
        {
            lock (_cacheLock)
            {
                try
                {
                    _activePlatesCache = GetActivePlates();

                    LogSystem("INFO",
                        $"Plaka önbelleği güncellendi: {_activePlatesCache.Count} aktif plaka",
                        "DatabaseManager.RefreshPlatesCache");

#if DEBUG
                    Console.WriteLine($"[{DateTime.Now}] [INFO] Plaka önbelleği güncellendi: {_activePlatesCache.Count} aktif plaka");
#endif
                }
                catch (Exception ex)
                {
                    LogSystem("ERROR",
                        "Plaka önbelleği güncelleme hatası",
                        "DatabaseManager.RefreshPlatesCache",
                        ex.ToString());

#if DEBUG
                    Console.WriteLine($"[{DateTime.Now}] [ERROR] Plaka önbelleği güncelleme hatası: {ex.Message}");
#endif
                }
            }
        }
        public DataTable GetPlates(bool onlyActive = true)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Plates";
                    if (onlyActive)
                    {
                        query += " WHERE IsActive = 1";
                    }
                    query += " ORDER BY CreatedDate DESC";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Plaka listesi alma hatası: {ex.Message}");
#endif
                return new DataTable();
            }
        }

        public DataTable GetAccessLog(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    // Plates ile LEFT JOIN: OwnerName / AptName / AptNumber sütunlarını
                    // her seferinde güncel Plates kaydından çek. Silinmiş plakalarda NULL dönecek.
                    // Aktif/pasif ayrımı yapılmaz — pasif plakaların da tarihsel logları görünsün.
                    string query = @"
                        SELECT al.Id, al.PlateNumber, al.PlateOwner, al.AccessType, al.AccessTime,
                               al.IsAuthorized, al.Confidence, al.Notes,
                               p.OwnerName, p.AptName, p.AptNumber
                        FROM AccessLog al
                        LEFT JOIN Plates p ON p.PlateNumber = al.PlateNumber";

                    if (startDate.HasValue && endDate.HasValue)
                    {
                        query += " WHERE al.AccessTime >= @Start AND al.AccessTime <= @End";
                    }

                    query += " ORDER BY al.AccessTime DESC, al.Id DESC";

                    if (!(startDate.HasValue && endDate.HasValue))
                    {
                        query += " LIMIT 1000";
                    }

                    using (var command = new SqliteCommand(query, connection))
                    {
                        if (startDate.HasValue && endDate.HasValue)
                        {
                            command.Parameters.AddWithValue("@Start", startDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                            command.Parameters.AddWithValue("@End", endDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                        }

                        using (var reader = command.ExecuteReader())
                        {
                            var dataTable = new DataTable();
                            dataTable.Load(reader);
                            return dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Erişim log listesi alma hatası: {ex.Message}");
#endif
                return new DataTable();
            }
        }

        public bool DeleteAccessLogs(List<int> ids)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            var command = connection.CreateCommand();
                            command.Transaction = transaction;

                            // Generate parameters dynamically
                            var parameters = new List<string>();
                            for (int i = 0; i < ids.Count; i++)
                            {
                                string paramName = $"@id{i}";
                                parameters.Add(paramName);
                                command.Parameters.AddWithValue(paramName, ids[i]);
                            }

                            command.CommandText = $"DELETE FROM AccessLog WHERE Id IN ({string.Join(",", parameters)})";
                            command.ExecuteNonQuery();

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Log silme hatası: {ex.Message}");
#endif
                LogSystem("ERROR", "Log silme başarısız", "DatabaseManager.DeleteAccessLogs", ex.Message);
                return false;
            }
        }

        public DataTable GetSystemLog(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM SystemLog";

                    if (startDate.HasValue && endDate.HasValue)
                    {
                        query += " WHERE LogTime >= @Start AND LogTime <= @End";
                    }
                    else
                    {
                        // Limit fallback if no range
                        query += " LIMIT 1000";
                    }

                    query += " ORDER BY LogTime DESC, Id DESC";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        if (startDate.HasValue && endDate.HasValue)
                        {
                            command.Parameters.AddWithValue("@Start", startDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                            command.Parameters.AddWithValue("@End", endDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                        }

                        using (var reader = command.ExecuteReader())
                        {
                            var dataTable = new DataTable();
                            dataTable.Load(reader);
                            return dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Sistem log listesi alma hatası: {ex.Message}");
#endif
                return new DataTable();
            }
        }

        public bool DeleteSystemLogs(List<int> ids)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            var command = connection.CreateCommand();
                            command.Transaction = transaction;

                            // Generate parameters dynamically
                            var parameters = new List<string>();
                            for (int i = 0; i < ids.Count; i++)
                            {
                                string paramName = $"@id{i}";
                                parameters.Add(paramName);
                                command.Parameters.AddWithValue(paramName, ids[i]);
                            }

                            command.CommandText = $"DELETE FROM SystemLog WHERE Id IN ({string.Join(",", parameters)})";
                            command.ExecuteNonQuery();

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Sistem log silme hatası: {ex.Message}");
#endif
                return false;
            }
        }

        public bool DeleteOldAccessLogs(int days)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM AccessLog WHERE AccessTime < datetime('now', 'localtime', @Days)";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Days", $"-{days} days");
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Eski erişim kayıtları silme hatası: {ex.Message}");
#endif
                return false;
            }
        }

        public bool DeleteOldSystemLogs(int days)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM SystemLog WHERE LogTime < datetime('now', 'localtime', @Days)";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Days", $"-{days} days");
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] Eski sistem kayıtları silme hatası: {ex.Message}");
#endif
                return false;
            }
        }

        /// <summary>
        /// Gece bakım modu için: AccessLog ve SystemLog tablolarından eski kayıtları siler.
        /// Parametre verilmezse SystemParameters.LogRetentionDays kullanılır.
        /// </summary>
        public void CleanupOldLogs(int? retentionDays = null)
        {
            try
            {
                int days = retentionDays ?? SystemParameters.LogRetentionDays;
                DateTime cutoffDate = DateTime.Now.AddDays(-days);

                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    // AccessLog temizliği
                    string deleteAccessLog = @"
                        DELETE FROM AccessLog 
                        WHERE Timestamp < @CutoffDate";

                    using (var cmd = new SqliteCommand(deleteAccessLog, connection))
                    {
                        cmd.Parameters.AddWithValue("@CutoffDate", cutoffDate.ToString("yyyy-MM-dd HH:mm:ss"));
                        int accessDeleted = cmd.ExecuteNonQuery();

                        LogSystem("INFO",
                            $"AccessLog temizlendi: {accessDeleted} kayıt silindi (>{days} gün eski)",
                            "DatabaseManager.CleanupOldLogs");

#if DEBUG
                        Console.WriteLine($"[{DateTime.Now}] [CLEANUP] AccessLog temizlendi: {accessDeleted} kayıt silindi (>{days} gün eski)");
#endif
                    }

                    // SystemLog temizliği
                    string deleteSystemLog = @"
                        DELETE FROM SystemLog 
                        WHERE Timestamp < @CutoffDate";

                    using (var cmd = new SqliteCommand(deleteSystemLog, connection))
                    {
                        cmd.Parameters.AddWithValue("@CutoffDate", cutoffDate.ToString("yyyy-MM-dd HH:mm:ss"));
                        int systemDeleted = cmd.ExecuteNonQuery();

                        LogSystem("INFO",
                            $"SystemLog temizlendi: {systemDeleted} kayıt silindi (>{days} gün eski)",
                            "DatabaseManager.CleanupOldLogs");

#if DEBUG
                        Console.WriteLine($"[{DateTime.Now}] [CLEANUP] SystemLog temizlendi: {systemDeleted} kayıt silindi (>{days} gün eski)");
#endif
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem("ERROR",
                    "Log temizleme hatası",
                    "DatabaseManager.CleanupOldLogs",
                    ex.ToString());

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [ERROR] Log temizleme hatası: {ex.Message}");
#endif
            }
        }
    }
}