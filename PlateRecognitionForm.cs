using System;
using System.Configuration;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForms_RTSP_Player.Business;
using WinForms_RTSP_Player.Data;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player
{
    public partial class PlateRecognitionForm : Form
    {
        // Camera workers (OpenCV-based)
        private CameraWorkerV2 _cameraWorkerIN;
        private CameraWorkerV2 _cameraWorkerOUT;

        // UI management
        private System.Windows.Forms.Timer _uiResetTimerIN;
        private System.Windows.Forms.Timer _uiResetTimerOUT;

        // Maintenance mode (Gece bakım modu - 03:00)
        private System.Threading.Timer _maintenanceTimer;

        // Database manager
        private DatabaseManager _databaseManager;

        public PlateRecognitionForm()
        {
            try
            {
                // IN Timer
                _uiResetTimerIN = new System.Windows.Forms.Timer();
                _uiResetTimerIN.Tick += (s, e) => ResetUI("IN");

                // OUT Timer
                _uiResetTimerOUT = new System.Windows.Forms.Timer();
                _uiResetTimerOUT.Tick += (s, e) => ResetUI("OUT");

                InitializeComponent();
                ApplySiteLabels();
                // LibVLC removed - using OpenCV now

                // Veri tabanı yöneticisini başlat
                _databaseManager = DatabaseManager.Instance;

                // IN kamerasını başlat (OpenCV-based)
                string rtspUrlIN = ConfigurationManager.AppSettings["RtspUrl_IN"];
                if (!string.IsNullOrEmpty(rtspUrlIN))
                {
                    _cameraWorkerIN = new CameraWorkerV2("CAM_IN", rtspUrlIN, "IN", pictureBoxIN);
                    _cameraWorkerIN.PlateDetected += OnPlateDetected;
                    _cameraWorkerIN.FrameReceived += (s, e) => UpdateFpsLabel("IN", _cameraWorkerIN);
                    DatabaseManager.Instance.LogSystem("INFO", 
                        "IN kamerası yapılandırıldı (OpenCV)", 
                        "PlateRecognitionForm.Constructor");
                }
                else
                {
                    MessageBox.Show("RTSP bağlantı adresi (RtspUrl_IN) App.config dosyasında bulunamadı!");
                    DatabaseManager.Instance.LogSystem("ERROR", 
                        "RtspUrl_IN bulunamadı", 
                        "PlateRecognitionForm.Constructor");
                    return;
                }

                // OUT kamerasını başlat (OpenCV-based)
                string rtspUrlOUT = ConfigurationManager.AppSettings["RtspUrl_OUT"];
                if (!string.IsNullOrEmpty(rtspUrlOUT))
                {
                    _cameraWorkerOUT = new CameraWorkerV2("CAM_OUT", rtspUrlOUT, "OUT", pictureBoxOUT);
                    _cameraWorkerOUT.PlateDetected += OnPlateDetected;
                    _cameraWorkerOUT.FrameReceived += (s, e) => UpdateFpsLabel("OUT", _cameraWorkerOUT);
                    DatabaseManager.Instance.LogSystem("INFO", 
                        "OUT kamerası yapılandırıldı (OpenCV)", 
                        "PlateRecognitionForm.Constructor");
                }
                else
                {
                    DatabaseManager.Instance.LogSystem("INFO", 
                        "RtspUrl_OUT bulunamadı - Tek kamera modunda çalışılıyor", 
                        "PlateRecognitionForm.Constructor");
                }

                DatabaseManager.Instance.LogSystem("INFO", 
                    "Plaka tanıma formu başlatıldı", 
                    "PlateRecognitionForm.Constructor");

                // Donanım kontrolcüsünü başlat
                string arduinoPort = ConfigurationManager.AppSettings["ArduinoPort"];
                int baudRate = int.Parse(ConfigurationManager.AppSettings["ArduinoBaudRate"] ?? "9600");
                if (!string.IsNullOrEmpty(arduinoPort))
                {
                    HardwareController.Instance.Initialize(arduinoPort, baudRate);
                }

                // ONNX modellerini ön-yükle (ilk OCR'ı bekleme)
                PreloadOnnxModels();

                // Gece bakım modunu başlat
                InitializeMaintenanceMode();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", 
                    "Plaka tanıma formu başlatma hatası", 
                    "PlateRecognitionForm.Constructor", 
                    ex.ToString());
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                _cameraWorkerIN?.Start();
                _cameraWorkerOUT?.Start();

                DatabaseManager.Instance.LogSystem("INFO", 
                    "Kamera sistemleri başlatıldı", 
                    "PlateRecognitionForm.btnStart_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", 
                    "Kamera başlatma hatası", 
                    "PlateRecognitionForm.btnStart_Click", 
                    ex.ToString());
            }
        }


        private void OnPlateDetected(object sender, PlateDetectedEventArgs e)
        {
            try
            {
                // AccessDecisionManager'dan karar al
                var decision = AccessDecisionManager.Instance.ProcessPlateDetection(
                    e.Plate, 
                    e.Direction, 
                    e.Confidence
                );

                // Ignore ise hiçbir şey yapma (ancak duplicate owner ise ekranda göstermeye devam et)
                if (decision.Action == AccessAction.Ignore)
                {
                    if (decision.IsDuplicateOwnerEntry)
                    {
                        BeginInvoke(new Action(() => UpdateUIResult(decision)));
                    }
                    return;
                }

                // UI güncelle
                BeginInvoke(new Action(() => UpdateUIResult(decision)));

                // Database'e log at (Allow veya Deny için)
                if (decision.Action == AccessAction.Allow || decision.Action == AccessAction.Deny)
                {
                    string notes = $"ID:{decision.GateOpId}";
                    if (decision.IsDuplicateOwnerEntry)
                        notes += " - Giriş İzni Reddedildi";

                    _databaseManager.LogAccess(
                        decision.Plate,
                        decision.Owner,
                        decision.Direction,
                        decision.IsAuthorized,
                        decision.Confidence,
                        notes
                    );
                }

                // Kapı kontrolü (Sadece Allow aksiyonu için ve ShouldTriggerGate true ise)
                if (decision.Action == AccessAction.Allow)
                {
                    string ocrInfo = decision.OcrPlate != decision.Plate ? $"OCR:{decision.OcrPlate}" : "";

                    if (decision.ShouldTriggerGate)
                    {
                         string logMessage = decision.Direction == "IN"
                            ? $"Giriş İzni Verildi (KAPI AÇILIYOR) | {decision.Plate} | {decision.Owner} | {ocrInfo}"
                            : $"Çıkış İzni Verildi (KAPI AÇILIYOR) | {decision.Plate} | {decision.Owner} | {ocrInfo}";

                        DatabaseManager.Instance.LogSystem("INFO",
                            logMessage,
                            "Gate_Open",
                            $"ID:{decision.GateOpId}");

                        // Arduino'ya kapı açma komutu gönder
                        _ = HardwareController.Instance.OpenGateAsync();
                    }
                    else
                    {
                        // Kapı zaten açık, sadece log
                        string logMessage = decision.Direction == "IN"
                            ? $"Giriş Kaydedildi (KAPI ZATEN AÇIK) | {decision.Plate} | {decision.Owner} | {ocrInfo}"
                            : $"Çıkış Kaydedildi (KAPI ZATEN AÇIK) | {decision.Plate} | {decision.Owner} | {ocrInfo}";

                        DatabaseManager.Instance.LogSystem("INFO",
                            logMessage,
                            "Access_Recorded",
                            $"ID:{decision.GateOpId}");
                    }
                }

                // Aynı kişiye ait ikinci araç girişi engellendi - SystemLog
                if (decision.IsDuplicateOwnerEntry)
                {
                    string logMessage = $"Giriş Talebi | {decision.Plate} | {decision.Owner} - Giriş İzni Reddedildi";

                    DatabaseManager.Instance.LogSystem("INFO",
                        logMessage,
                        "DuplicateOwnerCheck",
                        $"ID:{decision.GateOpId}");
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    $"Plaka tespit event hatası: {e.CameraId}",
                    "PlateRecognitionForm.OnPlateDetected",
                    ex.ToString());
            }
        }

        private void btnToggleLiveViewIN_Click(object sender, EventArgs e)
        {
            try
            {
                if (_cameraWorkerIN == null) return;

                _cameraWorkerIN.LiveViewEnabled = !_cameraWorkerIN.LiveViewEnabled;
                bool isEnabled = _cameraWorkerIN.LiveViewEnabled;

                btnToggleLiveViewIN.Text = isEnabled ? "🌙 Kapat" : "☀️ Aç";
                btnToggleLiveViewIN.BackColor = isEnabled ? Color.FromArgb(0, 150, 136) : Color.FromArgb(244, 67, 54);

                DatabaseManager.Instance.LogSystem("INFO", 
                    $"Giriş kamerası canlı görüntüsü {(isEnabled ? "açıldı" : "kapatıldı")}", 
                    "PlateRecognitionForm.btnToggleLiveViewIN_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Giriş görüntü toggle hatası", "PlateRecognitionForm.btnToggleLiveViewIN_Click", ex.ToString());
            }
        }

        private void btnToggleLiveViewOUT_Click(object sender, EventArgs e)
        {
            try
            {
                if (_cameraWorkerOUT == null) return;

                _cameraWorkerOUT.LiveViewEnabled = !_cameraWorkerOUT.LiveViewEnabled;
                bool isEnabled = _cameraWorkerOUT.LiveViewEnabled;

                btnToggleLiveViewOUT.Text = isEnabled ? "🌙 Kapat" : "☀️ Aç";
                btnToggleLiveViewOUT.BackColor = isEnabled ? Color.FromArgb(0, 150, 136) : Color.FromArgb(244, 67, 54);

                DatabaseManager.Instance.LogSystem("INFO", 
                    $"Çıkış kamerası canlı görüntüsü {(isEnabled ? "açıldı" : "kapatıldı")}", 
                    "PlateRecognitionForm.btnToggleLiveViewOUT_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Çıkış görüntü toggle hatası", "PlateRecognitionForm.btnToggleLiveViewOUT_Click", ex.ToString());
            }
        }

        private void btnSettingsIN_Click(object sender, EventArgs e)
        {
            try
            {
                string rtspUrl = ConfigurationManager.AppSettings["RtspUrl_IN"];
                if (string.IsNullOrEmpty(rtspUrl)) return;

                // Pass the worker (can be null) and the URL
                var settingsForm = new CameraSettingsForm("IN", rtspUrl, _cameraWorkerIN);
                settingsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Giriş ayarları formu açma hatası", "PlateRecognitionForm.btnSettingsIN_Click", ex.ToString());
            }
        }

        private void btnSettingsOUT_Click(object sender, EventArgs e)
        {
            try
            {
                string rtspUrl = ConfigurationManager.AppSettings["RtspUrl_OUT"];
                if (string.IsNullOrEmpty(rtspUrl)) return;

                // Pass the worker (can be null) and the URL
                var settingsForm = new CameraSettingsForm("OUT", rtspUrl, _cameraWorkerOUT);
                settingsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Çıkış ayarları formu açma hatası", "PlateRecognitionForm.btnSettingsOUT_Click", ex.ToString());
            }
        }



        // Yardımcı UI metodu (kodun okunabilirliği için)
        private void UpdateUIResult(AccessDecision decision)
        {
            bool isIN = (decision.Direction == "IN");
            
            // İlgili kontrolleri seç
            Label lblResult = isIN ? lblResultIN : lblResultOUT;
            Label lblStatus = isIN ? lblStatusIN : lblStatusOUT;
            System.Windows.Forms.Timer timer = isIN ? _uiResetTimerIN : _uiResetTimerOUT;

            // Önce çalışan bir temizleme zamanlayıcısı varsa durdur
            timer.Stop();

            lblResult.Text = $"Tespit Edilen Plaka: {decision.Plate}";

            if (decision.IsDuplicateOwnerEntry)
            {
                // Turuncu: Kayıtlı araç ama aynı kişiye ait başka araç içeride
                lblResult.ForeColor = Color.FromArgb(255, 152, 0);
                lblStatus.Text = $"⚠️ Aynı daireye ait, en fazla {Utilities.SystemParameters.MaxAllowedVehiclesPerOwner} araç için giriş izni verilir";
                lblStatus.ForeColor = Color.FromArgb(255, 152, 0);
                timer.Interval = Utilities.SystemParameters.DuplicateOwnerShowSeconds * 1000;
            }
            else if (decision.IsAuthorized)
            {
                lblResult.ForeColor = Color.FromArgb(0, 200, 83);
                lblStatus.Text = "✅ KAYITLI";
                lblStatus.ForeColor = Color.FromArgb(0, 200, 83);
                timer.Interval = Utilities.SystemParameters.AuthorizedPlateShowSeconds * 1000;
            }
            else
            {
                lblResult.ForeColor = Color.FromArgb(244, 67, 54);
                lblStatus.Text = "❌ KAYITSIZ";
                lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
                timer.Interval = Utilities.SystemParameters.UnAuthorizedPlateShowSeconds * 1000;
            }

            timer.Start();
        }

        private void ResetUI(string direction)
        {
            if (direction == "IN")
            {
                _uiResetTimerIN.Stop();
                lblResultIN.Text = "Tespit Edilen Plaka: ---";
                lblResultIN.ForeColor = Color.Silver;
                lblStatusIN.Text = "Sistem Durumu: Bekleniyor...";
                lblStatusIN.ForeColor = Color.Silver;
            }
            else
            {
                _uiResetTimerOUT.Stop();
                lblResultOUT.Text = "Tespit Edilen Plaka: ---";
                lblResultOUT.ForeColor = Color.Silver;
                lblStatusOUT.Text = "Sistem Durumu: Bekleniyor...";
                lblStatusOUT.ForeColor = Color.Silver;
            }
        }

        private void UpdateFpsLabel(string direction, CameraWorkerV2 worker)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateFpsLabel(direction, worker)));
                return;
            }

            try
            {
                // FPS label'ı güncelle (eğer varsa)
                // Not: Designer'da lblFpsIN ve lblFpsOUT eklenmişse kullanılır
                string fpsText = $"FPS: {worker.CurrentFps:F1} | State: {worker.State}";
                
                if (direction == "IN")
                {
                    // lblFpsIN varsa güncelle
                    var lblFps = Controls.Find("lblFpsIN", true);
                    if (lblFps.Length > 0 && lblFps[0] is Label label)
                    {
                        label.Text = fpsText;
                    }
                }
                else
                {
                    // lblFpsOUT varsa güncelle
                    var lblFps = Controls.Find("lblFpsOUT", true);
                    if (lblFps.Length > 0 && lblFps[0] is Label label)
                    {
                        label.Text = fpsText;
                    }
                }
            }
            catch
            {
                // FPS label yoksa sessizce devam et
            }
        }




        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                _cameraWorkerIN?.Stop();
                _cameraWorkerIN?.Dispose();

                _cameraWorkerOUT?.Stop();
                _cameraWorkerOUT?.Dispose();

                DatabaseManager.Instance.LogSystem("INFO", 
                    "Plaka tanıma ekranı kapatıldı (Ana sayfaya yönlendiriliyor)", 
                    "PlateRecognitionForm.MainForm_FormClosing");

                // Form kapatıldığında SplashForm'u tekrar göster (arka planda asılı kalmaması için)
                var splashForm = Application.OpenForms["SplashForm"];
                if (splashForm != null && !splashForm.Visible)
                {
                    splashForm.Show();
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", 
                    "Form kapatma hatası", 
                    "PlateRecognitionForm.MainForm_FormClosing", 
                    ex.ToString());
            }
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                var testForm = new TestForm();
                testForm.Show();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Test formu açma hatası", "PlateRecognitionForm.btnTest_Click", ex.ToString());
            }
        }





        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                // PlateRecognitionForm'u kapatma, sadece SplashForm'u göster
                // PlateRecognitionForm arka planda çalışmaya devam edecek
                var splashForm = Application.OpenForms["SplashForm"];
                if (splashForm != null)
                {
                    splashForm.Show();
                    splashForm.BringToFront();
                }
                else
                {
                    // SplashForm bulunamazsa yeni bir tane oluştur
                    var newSplashForm = new SplashForm();
                    newSplashForm.Show();
                }
                
                //DatabaseManager.Instance.LogSystem("INFO", "Ana sayfaya dönüldü (PlateRecognitionForm arka planda çalışıyor)", "PlateRecognitionForm.btnBack_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Geri dönme hatası", "PlateRecognitionForm.btnBack_Click", ex.ToString());
            }
        }

        private async void btnOpenGate_Click(object sender, EventArgs e)
        {
            if (!HardwareController.Instance.IsConnected)
            {
                MessageBox.Show(
                    "Donanım bağlantısı aktif değil!\nLütfen sistem loglarını veya App.config'teki port ayarlarını kontrol edin.",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnOpenGate.Enabled = false;
            try
            {
                bool success = await HardwareController.Instance.OpenGateAsync();
                if (success)
                    MessageBox.Show("Kapı açma komutu (OPEN_GATE) başarıyla gönderildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Komut gönderilirken bir hata oluştu. Logları kontrol edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnOpenGate.Enabled = true;
            }
        }

        /// <summary>
        /// ONNX modellerini arka planda yükler
        /// </summary>
        private void PreloadOnnxModels()
        {
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    DatabaseManager.Instance.LogSystem("INFO", "ONNX model ön-yükleme başlatılıyor...", "PlateRecognitionForm.PreloadOnnxModels");
                    
                    // Accessing Instance property triggers initialization and model loading
                    var detectionEngine = WinForms_RTSP_Player.Business.PlateDetectionEngine.Instance;
                    var ocrEngine = WinForms_RTSP_Player.Business.OcrEngine.Instance;

                    DatabaseManager.Instance.LogSystem("INFO", "ONNX model ön-yükleme tamamlandı.", "PlateRecognitionForm.PreloadOnnxModels");
                }
                catch (Exception ex)
                {
                    DatabaseManager.Instance.LogSystem("ERROR", "ONNX model ön-yükleme hatası", "PlateRecognitionForm.PreloadOnnxModels", ex.ToString());
                }
            });
        }

        /// <summary>
        /// Gece bakım modunu başlatır (Her gece saat 03:00'da çalışır)
        /// </summary>
        private void InitializeMaintenanceMode()
        {
            try
            {
                var now = DateTime.Now;
                var scheduledTime = new DateTime(now.Year, now.Month, now.Day, 3, 0, 0);
                
                // Eğer bugünün 03:00'ı geçtiyse, yarının 03:00'ını ayarla
                if (now > scheduledTime)
                    scheduledTime = scheduledTime.AddDays(1);

                var timeUntil = scheduledTime - now;
                
                // Timer'ı ayarla (ilk çalışma zamanı ve 24 saat periyot)
                _maintenanceTimer = new System.Threading.Timer(
                    PerformMaintenanceCycle, 
                    null, 
                    (int)timeUntil.TotalMilliseconds, 
                    24 * 60 * 60 * 1000 // 24 saat
                );

                DatabaseManager.Instance.LogSystem("INFO", 
                    $"Gece bakım modu ayarlandı. İlk çalışma: {scheduledTime:yyyy-MM-dd HH:mm:ss}", 
                    "PlateRecognitionForm.InitializeMaintenanceMode");

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [INFO] Gece bakım modu ayarlandı. İlk çalışma: {scheduledTime:yyyy-MM-dd HH:mm:ss}");
#endif
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", 
                    "Gece bakım modu başlatma hatası", 
                    "PlateRecognitionForm.InitializeMaintenanceMode", 
                    ex.ToString());

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [ERROR] Gece bakım modu başlatma hatası: {ex.Message}");
#endif
            }
        }

        /// <summary>
        /// Gece bakım döngüsü - Kameraları durdur, GC yap, yeniden başlat
        /// </summary>
        private void PerformMaintenanceCycle(object state)
        {
            try
            {
                DatabaseManager.Instance.LogSystem("INFO", 
                    "Gece bakım modu başlatılıyor (03:00)", 
                    "PlateRecognitionForm.MaintenanceMode");

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [MAINTENANCE] Gece bakım modu başlatılıyor (03:00)");
#endif

                // 1. Kameraları durdur
                _cameraWorkerIN?.Stop();
                _cameraWorkerOUT?.Stop();

                DatabaseManager.Instance.LogSystem("INFO", 
                    "Kameralar durduruldu (Bakım modu)", 
                    "PlateRecognitionForm.MaintenanceMode");

                System.Threading.Thread.Sleep(2000);

                // 2. GC removed based on best practices
                // Memory management handles itself since we fixed the logical leaks
                // DatabaseManager.Instance.LogSystem("INFO", "Bellek temizliği (GC) atlandı", "PlateRecognitionForm.MaintenanceMode");

                System.Threading.Thread.Sleep(2000);

                // ====== YENİ: LOG TEMİZLEME ======
                // Log kayıtlarını (AccessLog ve SystemLog) temizle
                // Retention süresi SystemParameters.LogRetentionDays üzerinden dinamik olarak alınır
                DatabaseManager.Instance.LogSystem("INFO", 
                    $"Eski log kayıtları temizleniyor (Retention: {SystemParameters.LogRetentionDays} gün)", 
                    "PlateRecognitionForm.MaintenanceMode");

                DatabaseManager.Instance.CleanupOldLogs();

                System.Threading.Thread.Sleep(1000);

                // 3. Kameraları yeniden başlat
                _cameraWorkerIN?.Start();
                _cameraWorkerOUT?.Start();

                DatabaseManager.Instance.LogSystem("INFO", 
                    "Gece bakım modu tamamlandı - Kameralar yeniden başlatıldı", 
                    "PlateRecognitionForm.MaintenanceMode");

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [MAINTENANCE] Gece bakım modu tamamlandı");
#endif
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", 
                    "Gece bakım modu hatası", 
                    "PlateRecognitionForm.MaintenanceMode", 
                    ex.ToString());

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [ERROR] Gece bakım modu hatası: {ex.Message}");
#endif

                // Hata durumunda kameraları yeniden başlatmayı dene
                try
                {
                    _cameraWorkerIN?.Start();
                    _cameraWorkerOUT?.Start();
                }
                catch (Exception restartEx)
                {
                    DatabaseManager.Instance.LogSystem("ERROR",
                        "Bakım modu sonrası kamera başlatma hatası",
                        "PlateRecognitionForm.MaintenanceMode",
                        restartEx.ToString());
                }
            }
        }

        private void ApplySiteLabels()
        {
            string siteCode = ConfigurationManager.AppSettings["SiteCode"] ?? "";
            if (!string.IsNullOrWhiteSpace(siteCode))
            {
                lblTitle.Text = $"📷 {siteCode} Plaka Tanıma Sistemi";
                this.Text = $"{siteCode} Plaka Tanıma Sistemi - ÇOKLU KAMERA";
            }
        }
    }
}
