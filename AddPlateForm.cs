using System;
using System.Windows.Forms;
using WinForms_RTSP_Player.Data;

namespace WinForms_RTSP_Player
{
    public partial class AddPlateForm : Form
    {
        private DatabaseManager _dbManager;
        private int _recordId = 0;

        // ── Ekle Modu ──────────────────────────────────────────────────────────
        public AddPlateForm()
        {
            try
            {
                InitializeComponent();
                _dbManager = DatabaseManager.Instance;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka ekleme ekranı başlatma hatası", "AddPlateForm.Constructor", ex.ToString());
            }
        }

        // ── Düzenle Modu ────────────────────────────────────────────────────────
        public AddPlateForm(int id, string plate, string owner, string type, bool isActive,
                            string phoneNumber, string aptName, string aptNumber)
        {
            try
            {
                InitializeComponent();
                _dbManager = DatabaseManager.Instance;

                _recordId         = id;
                txtPlate.Text     = plate;
                txtPlate.ReadOnly = true; // Düzenleme modunda plaka değiştirilemez
                txtOwner.Text     = owner;
                cmbType.Text      = type;
                txtPhone.Text     = phoneNumber;
                txtAptName.Text   = aptName;
                txtAptNumber.Text = aptNumber;

                if (isActive)
                    rbActive.Checked = true;
                else
                    rbPassive.Checked = true;

                this.Text    = "Araç Düzenle";
                btnSave.Text = "Kaydet";
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka düzenleme ekranı başlatma hatası", "AddPlateForm.Constructor_Edit", ex.ToString());
            }
        }

        // ── Yardımcı: Trim + Türkçe → Büyük Harf ──────────────────────────────
        /// <summary>
        /// Girilen metnin başındaki/sonundaki boşlukları temizler ve
        /// Türkçe karakterler dahil tüm karakterleri büyük harfe çevirir.
        /// PlateNumber için kullanılmaz (zaten .ToUpper() uygulanıyor).
        /// </summary>
        private static string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            return input.Trim()
                        .Replace('ı', 'I').Replace('i', 'İ')
                        .Replace('ş', 'Ş').Replace('ğ', 'Ğ')
                        .Replace('ü', 'Ü').Replace('ö', 'Ö')
                        .Replace('ç', 'Ç')
                        .ToUpperInvariant();
        }

        // ── Kaydet Butonu ───────────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Boşluk temizleme + büyük harf dönüşümü
                string plate   = txtPlate.Text.Replace(" ", "").ToUpper();
                string owner   = NormalizeText(txtOwner.Text);
                string type    = cmbType.Text.Trim();
                string phone   = NormalizeText(txtPhone.Text);      // Opsiyonel
                string aptName = NormalizeText(txtAptName.Text);    // Zorunlu
                string aptNum  = NormalizeText(txtAptNumber.Text);  // Zorunlu
                string aptKey  = $"{aptName}-{aptNum}";             // Otomatik: AptName-AptNumber

                // ── 1. PlateNumber Validasyonu ──
                if (string.IsNullOrEmpty(plate) ||
                    plate.Length < WinForms_RTSP_Player.Utilities.SystemParameters.PlateMinimumLength ||
                    plate.Length > WinForms_RTSP_Player.Utilities.SystemParameters.PlateMaximumLength)
                {
                    MessageBox.Show(
                        $"Plaka en az {WinForms_RTSP_Player.Utilities.SystemParameters.PlateMinimumLength}, " +
                        $"en fazla {WinForms_RTSP_Player.Utilities.SystemParameters.PlateMaximumLength} " +
                        $"karakterden oluşmalıdır (boşluklar hariç)!",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPlate.Focus();
                    return;
                }

                // ── 2. Ad Soyad Validasyonu ──
                if (string.IsNullOrEmpty(owner) || owner.Length < 3)
                {
                    MessageBox.Show("Ad Soyad alanı en az 3 karakterden oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOwner.Focus();
                    return;
                }
                if (owner.Length > 50) owner = owner.Substring(0, 50);

                // ── 3. Araç Tipi Validasyonu ──
                if (string.IsNullOrEmpty(type))
                {
                    MessageBox.Show("Lütfen araç tipini seçin veya girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbType.Focus();
                    return;
                }

                // ── 4. Blok (AptName) Validasyonu — ZORUNLU ──
                if (string.IsNullOrEmpty(aptName))
                {
                    MessageBox.Show("Blok alanı zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAptName.Focus();
                    return;
                }

                // ── 5. Daire No (AptNumber) Validasyonu — ZORUNLU ──
                if (string.IsNullOrEmpty(aptNum))
                {
                    MessageBox.Show("Daire No alanı zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAptNumber.Focus();
                    return;
                }

                // ── Ekle veya Güncelle ──
                bool success;
                bool isActive = rbActive.Checked;

                if (_recordId > 0)
                {
                    success = _dbManager.UpdatePlate(_recordId, plate, phone, owner, type, aptName, aptNum, aptKey, isActive);
                    if (success) DatabaseManager.Instance.LogSystem("INFO",
                        $"Plaka güncellendi: {plate} | AptKey: {aptKey} | Aktif: {isActive}", "AddPlateForm.btnSave_Click");
                }
                else
                {
                    success = _dbManager.AddPlate(plate, phone, owner, type, aptName, aptNum, aptKey, isActive);
                    if (success) DatabaseManager.Instance.LogSystem("INFO",
                        $"Yeni plaka eklendi: {plate} | AptKey: {aptKey} | Aktif: {isActive}", "AddPlateForm.btnSave_Click");
                }

                if (success)
                {
                    MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("İşlem sırasında bir hata oluştu. (Plaka tekrarı vb.)", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DatabaseManager.Instance.LogSystem("ERROR", $"Plaka kaydetme başarısız: {plate}", "AddPlateForm.btnSave_Click");
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Kaydet butonu hatası", "AddPlateForm.btnSave_Click", ex.ToString());
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "İptal butonu hatası", "AddPlateForm.btnCancel_Click", ex.ToString());
            }
        }
    }
}
