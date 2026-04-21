using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using WinForms_RTSP_Player.Data;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player
{
    public partial class SystemParametersForm : Form
    {
        public SystemParametersForm()
        {
            InitializeComponent();
        }

        private void SystemParametersForm_Load(object sender, EventArgs e)
        {
            LoadParameters();
        }

        private void LoadParameters()
        {
            try
            {
                DataTable dt = DatabaseManager.Instance.GetAllSystemParameters();
                dataGridView1.DataSource = dt;

                // Adjust column headers
                if (dataGridView1.Columns.Count > 0)
                {
                    if (dataGridView1.Columns.Contains("Id")) dataGridView1.Columns["Id"].Visible = false;
                    if (dataGridView1.Columns.Contains("Name")) dataGridView1.Columns["Name"].Visible = false;
                    if (dataGridView1.Columns.Contains("CreatedDate")) dataGridView1.Columns["CreatedDate"].Visible = false;
                    if (dataGridView1.Columns.Contains("UpdatedDate")) dataGridView1.Columns["UpdatedDate"].Visible = false;

                    if (dataGridView1.Columns.Contains("Detail")) dataGridView1.Columns["Detail"].HeaderText = "Parametre Açıklaması";
                    if (dataGridView1.Columns.Contains("Value")) dataGridView1.Columns["Value"].HeaderText = "Değer";
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Parametre yükleme hatası", "SystemParametersForm.LoadParameters", ex.ToString());
                MessageBox.Show("Parametreler yüklenirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    DataRow row = ((DataRowView)dataGridView1.SelectedRows[0].DataBoundItem).Row;
                    int id = Convert.ToInt32(row["Id"]);
                    string name = row["Name"].ToString();
                    string detail = row["Detail"].ToString();
                    string value = row["Value"].ToString();

                    // LogRetentionDays hariç tüm parametreler için şifre sor
                    if (name != "LogRetentionDays")
                    {
                        string password = PromptForPassword();
                        if (password == null) return; // İptal edildi

                        if (!IsValidSystemParamPassword(password))
                        {
                            MessageBox.Show("Hatalı şifre. Düzenleme yetkiniz yok.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    using (var editForm = new EditParameterForm(id, name, detail, value))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadParameters();
                        }
                    }
                }
                catch (Exception ex)
                {
                    DatabaseManager.Instance.LogSystem("ERROR", "Düzenleme formu açma hatası", "SystemParametersForm.btnEdit_Click", ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz bir parametre seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    DataRow row = ((DataRowView)dataGridView1.SelectedRows[0].DataBoundItem).Row;
                    int id = Convert.ToInt32(row["Id"]);
                    string name = row["Name"].ToString();

                    // Delete password protection
                    string password = PromptForPassword();
                    if (password == null) return;

                    if (!IsValidSystemParamPassword(password))
                    {
                        MessageBox.Show("Hatalı şifre. Parametre silme yetkiniz yok.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var result = MessageBox.Show($"'{name}' parametresini kalıcı olarak silmek istediğinize emin misiniz?", 
                        "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        bool success = DatabaseManager.Instance.DeleteSystemParameter(id);
                        if (success)
                        {
                            SystemParameters.Load(); // Reload memory state
                            LoadParameters(); // Refresh UI
                            DatabaseManager.Instance.LogSystem("WARNING", $"Parametre silindi: {name}", "SystemParametersForm.btnDelete_Click");
                            MessageBox.Show("Parametre başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Parametre silinirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    DatabaseManager.Instance.LogSystem("ERROR", "Parametre silme hatası", "SystemParametersForm.btnDelete_Click", ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz bir parametre seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Yeni parametre ekleme için her zaman şifre sor
                string password = PromptForPassword();
                if (password == null) return; // İptal edildi

                if (!IsValidSystemParamPassword(password))
                {
                    MessageBox.Show("Hatalı şifre. Parametre ekleme yetkiniz yok.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var addForm = new AddParameterForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadParameters();
                    }
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Ekleme formu açma hatası", "SystemParametersForm.btnAdd_Click", ex.ToString());
            }
        }

        private bool IsValidSystemParamPassword(string password)
        {
            string expected = ConfigurationManager.AppSettings["SystemParamPassword"] ?? "";
            return !string.IsNullOrEmpty(expected) && password == expected;
        }

        private string PromptForPassword()
        {
            // Create a simple password prompt dialog
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Yönetici Şifresi",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(40, 44, 52),
                ForeColor = Color.White
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 350, Text = "Bu işlem için yönetici şifresini giriniz:", Font = new Font("Segoe UI", 10) };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 350, PasswordChar = '*', Font = new Font("Segoe UI", 10) };
            Button confirmation = new Button() { Text = "Tamam", Left = 190, Width = 85, Top = 85, DialogResult = DialogResult.OK, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(60, 65, 75) };
            Button cancel = new Button() { Text = "İptal", Left = 285, Width = 85, Top = 85, DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat, BackColor = Color.Maroon };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : null;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ──────────────────────────────────────────────────────────────────
        // Excel Export / Import
        // ──────────────────────────────────────────────────────────────────
        //
        // Yalnızca bu proje tarafından üretilmiş dosyalar kabul edilsin diye:
        //   - Worksheet adı: SYSPARAM_SHEET_NAME
        //   - A1 hücresinde: SYSPARAM_MAGIC (sürüm etiketli sabit imza)
        //   - 2. satır tam olarak: Name | Detail | Value
        //   - 3. satırdan itibaren veri; Name sütunundaki her değer DB'de
        //     önceden tanımlı bir parametre adıyla eşleşmek zorunda.
        //
        // Tek eşleşmeyen satır veya eksik/bozuk imza → tüm işlem reddedilir
        // ve "format uygun değildir" uyarısı gösterilir.
        private const string SYSPARAM_SHEET_NAME = "SystemParameters";
        private const string SYSPARAM_MAGIC = "GATEVISION_SYSPARAM_V1";

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = DatabaseManager.Instance.GetAllSystemParameters();
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak parametre bulunamadı.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Dosyası |*.xlsx";
                    sfd.FileName = $"SistemParametreleri_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add(SYSPARAM_SHEET_NAME);

                        // İmza satırı
                        ws.Cell(1, 1).Value = SYSPARAM_MAGIC;
                        ws.Cell(1, 2).Value = $"Export: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                        ws.Range(1, 1, 1, 3).Style.Font.Bold = true;
                        ws.Range(1, 1, 1, 3).Style.Fill.BackgroundColor = XLColor.FromHtml("#D0D0D0");

                        // Başlık satırı
                        ws.Cell(2, 1).Value = "Name";
                        ws.Cell(2, 2).Value = "Detail";
                        ws.Cell(2, 3).Value = "Value";
                        var headerRange = ws.Range(2, 1, 2, 3);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;

                        int rowNum = 3;
                        foreach (DataRow row in dt.Rows)
                        {
                            ws.Cell(rowNum, 1).Value = row["Name"]?.ToString() ?? "";
                            ws.Cell(rowNum, 2).Value = row["Detail"]?.ToString() ?? "";
                            ws.Cell(rowNum, 3).Value = row["Value"]?.ToString() ?? "";
                            rowNum++;
                        }

                        ws.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show(
                        $"Parametreler başarıyla dışa aktarıldı.\nToplam Kayıt: {dt.Rows.Count}\nDosya: {sfd.FileName}",
                        "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DatabaseManager.Instance.LogSystem("INFO",
                        $"Sistem parametreleri Excel'e aktarıldı: {dt.Rows.Count} kayıt",
                        "SystemParametersForm.btnExportExcel_Click");
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    "Sistem parametreleri Excel dışa aktarma hatası",
                    "SystemParametersForm.btnExportExcel_Click", ex.ToString());
                MessageBox.Show("Excel dışa aktarma sırasında hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Şifre doğrulaması (Ekle/Sil/Değiştir ile aynı kapı)
                string password = PromptForPassword();
                if (password == null) return;
                if (!IsValidSystemParamPassword(password))
                {
                    MessageBox.Show("Hatalı şifre. Excel'den yükleme yetkiniz yok.", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string path;
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Excel Dosyası |*.xlsx";
                    ofd.Title = "Sistem Parametreleri Excel Dosyası Seçiniz";
                    if (ofd.ShowDialog() != DialogResult.OK) return;
                    path = ofd.FileName;
                }

                if (!File.Exists(path))
                {
                    MessageBox.Show("Seçilen dosya bulunamadı.", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Bilinen parametre adlarını DB'den çek (whitelist)
                var knownNames = new HashSet<string>(StringComparer.Ordinal);
                DataTable current = DatabaseManager.Instance.GetAllSystemParameters();
                foreach (DataRow r in current.Rows)
                {
                    string n = r["Name"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(n)) knownNames.Add(n);
                }

                var parsed = new List<(string Name, string Value)>();

                try
                {
                    using (var workbook = new XLWorkbook(path))
                    {
                        if (!workbook.Worksheets.TryGetWorksheet(SYSPARAM_SHEET_NAME, out var ws))
                        {
                            ShowInvalidFormat();
                            return;
                        }

                        // İmza kontrolü (A1)
                        string magic = ws.Cell(1, 1).GetString()?.Trim() ?? "";
                        if (magic != SYSPARAM_MAGIC)
                        {
                            ShowInvalidFormat();
                            return;
                        }

                        // Başlık kontrolü (2. satır)
                        string h1 = ws.Cell(2, 1).GetString()?.Trim() ?? "";
                        string h2 = ws.Cell(2, 2).GetString()?.Trim() ?? "";
                        string h3 = ws.Cell(2, 3).GetString()?.Trim() ?? "";
                        if (!h1.Equals("Name", StringComparison.Ordinal) ||
                            !h2.Equals("Detail", StringComparison.Ordinal) ||
                            !h3.Equals("Value", StringComparison.Ordinal))
                        {
                            ShowInvalidFormat();
                            return;
                        }

                        // Veri satırları
                        var usedRange = ws.RangeUsed();
                        if (usedRange == null)
                        {
                            ShowInvalidFormat();
                            return;
                        }

                        int lastRow = usedRange.LastRow().RowNumber();
                        var seenNames = new HashSet<string>(StringComparer.Ordinal);

                        for (int r = 3; r <= lastRow; r++)
                        {
                            string name = ws.Cell(r, 1).GetString()?.Trim() ?? "";
                            string value = ws.Cell(r, 3).GetString()?.Trim() ?? "";

                            // Tamamen boş satır → atla
                            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(value))
                                continue;

                            if (string.IsNullOrWhiteSpace(name))
                            {
                                ShowInvalidFormat();
                                return;
                            }

                            if (!knownNames.Contains(name))
                            {
                                ShowInvalidFormat();
                                return;
                            }

                            if (!seenNames.Add(name))
                            {
                                // Aynı parametre iki kez listelenmiş → bozuk
                                ShowInvalidFormat();
                                return;
                            }

                            parsed.Add((name, value));
                        }

                        if (parsed.Count == 0)
                        {
                            ShowInvalidFormat();
                            return;
                        }
                    }
                }
                catch
                {
                    // ClosedXML hiç açamadıysa veya bozuksa → aynı mesaj
                    ShowInvalidFormat();
                    return;
                }

                // Onay
                var confirm = MessageBox.Show(
                    $"{parsed.Count} adet parametre güncellenecek. Devam edilsin mi?",
                    "Yükleme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                int updated = 0, failed = 0;
                foreach (var (name, value) in parsed)
                {
                    if (DatabaseManager.Instance.UpdateSystemParameterByName(name, value))
                        updated++;
                    else
                        failed++;
                }

                SystemParameters.Load();
                LoadParameters();

                DatabaseManager.Instance.LogSystem("WARNING",
                    $"Sistem parametreleri Excel'den yüklendi: {updated} güncellendi, {failed} hatalı",
                    "SystemParametersForm.btnImportExcel_Click");

                MessageBox.Show(
                    $"Yükleme tamamlandı.\nGüncellenen: {updated}\nHatalı: {failed}",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    "Sistem parametreleri Excel'den yükleme hatası",
                    "SystemParametersForm.btnImportExcel_Click", ex.ToString());
                MessageBox.Show("Yükleme sırasında hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowInvalidFormat()
        {
            MessageBox.Show(
                "Yüklemeye çalıştığınız Excel formatı parametrelere uygun değildir.",
                "Geçersiz Dosya", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DatabaseManager.Instance.LogSystem("WARNING",
                "Geçersiz sistem parametreleri Excel yükleme denemesi",
                "SystemParametersForm.btnImportExcel_Click");
        }
    }
}
