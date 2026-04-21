using System;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace WinForms_RTSP_Player
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
            ApplySiteLabels();
            try
            {
            // WinForms_RTSP_Player.Data.DatabaseManager.Instance.LogSystem("INFO", "Uygulama açıldı (SplashForm)", "SplashForm.Constructor");
            }
            catch { /* Log failure shouldn't crash app start */ }
        }

        private void ApplySiteLabels()
        {
            string siteCode = ConfigurationManager.AppSettings["SiteCode"] ?? "";
            string siteName = ConfigurationManager.AppSettings["SiteName"] ?? "";

            if (!string.IsNullOrWhiteSpace(siteCode))
                btnPlateRecognition.Text = $"📷 {siteCode} PLAKA TANIMA PROGRAMI";

            if (!string.IsNullOrWhiteSpace(siteCode) && !string.IsNullOrWhiteSpace(siteName))
                lblInfo.Text = $"© {siteCode} ({siteName}) Plaka Tanıma Sistemi - Tüm hakları saklıdır";
            else if (!string.IsNullOrWhiteSpace(siteName))
                lblInfo.Text = $"© {siteName} Plaka Tanıma Sistemi - Tüm hakları saklıdır";
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            try
            {
                // Mevcut bir AdminForm varsa (zaten giriş yapıldıysa) onu ön plana getir
                var existingForm = Application.OpenForms["AdminForm"];
                if (existingForm != null)
                {
                    if (existingForm.WindowState == FormWindowState.Minimized)
                        existingForm.WindowState = FormWindowState.Normal;
                    
                    existingForm.Show();
                    existingForm.BringToFront();
                    this.Hide();
                    return;
                }

                var loginForm = new LoginForm();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    var adminForm = new AdminForm();
                    adminForm.FormClosed += (s, args) => this.Show();
                    adminForm.Show();
                    this.Hide();
                    // WinForms_RTSP_Player.Data.DatabaseManager.Instance.LogSystem("INFO", "Yönetici paneli geçişi", "SplashForm.BtnAdmin_Click");
                }
            }
            catch (Exception ex)
            {
                WinForms_RTSP_Player.Data.DatabaseManager.Instance.LogSystem("ERROR", "Yönetici paneli açma hatası", "SplashForm.BtnAdmin_Click", ex.ToString());
            }
        }

        private void BtnPlateRecognition_Click(object sender, EventArgs e)
        {
            try
            {
                // PlateRecognitionForm'un zaten açık olup olmadığını kontrol et
                var existingForm = Application.OpenForms["PlateRecognitionForm"];
                if (existingForm != null)
                {
                    // Zaten açıksa ön plana getir
                    if (existingForm.WindowState == FormWindowState.Minimized)
                        existingForm.WindowState = FormWindowState.Normal;
                        
                    existingForm.Show();
                    existingForm.BringToFront();
                }
                else
                {
                    // Yeni PlateRecognitionForm aç (modeless)
                    var plateRecognitionForm = new PlateRecognitionForm();
                    plateRecognitionForm.Show();
                }
                
                // SplashForm'u gizle (kapatma, böylece Application.OpenForms'da kalır)
                this.Hide();
                
                // WinForms_RTSP_Player.Data.DatabaseManager.Instance.LogSystem("INFO", "Plaka tanıma ekranı geçişi", "SplashForm.BtnPlateRecognition_Click");
            }
            catch (Exception ex)
            {
                WinForms_RTSP_Player.Data.DatabaseManager.Instance.LogSystem("ERROR", "Plaka tanıma ekranı açma hatası", "SplashForm.BtnPlateRecognition_Click", ex.ToString());
            }
        }

        private void SplashForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                WinForms_RTSP_Player.Data.DatabaseManager.Instance.LogSystem("INFO", "Kullanıcı ana pencereyi kapattı (Uygulama sonlanıyor)", "SplashForm.FormClosing");
                Application.Exit();
            }
        }
    }
} 