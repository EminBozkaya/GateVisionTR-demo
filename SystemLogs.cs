using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using WinForms_RTSP_Player.Data;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player
{
    public partial class SystemLogs : Form
    {
        private DatabaseManager _dbManager;

        public SystemLogs()
        {
            try
            {
                InitializeComponent();
                _dbManager = DatabaseManager.Instance;
                
                // Tarih aralığını ayarla (Varsayılan N gün öncesinden bugüne)
                dtpStart.Value = DateTime.Now.Date.AddDays(-SystemParameters.LogDisplayDays);
                dtpEnd.Value = DateTime.Now;

                InitializeFilters();
                LoadSystemLogs();
                
                // Allow multiple row selection
                dataGridViewLogs.MultiSelect = true;
                dataGridViewLogs.EditingControlShowing += dataGridViewLogs_EditingControlShowing;
                
                // DatabaseManager.Instance.LogSystem("INFO", "Sistem genel kayıtları ekranı açıldı", "SystemLogs.Constructor");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Sistem genel kayıtları ekranı yükleme hatası", "SystemLogs.Constructor", ex.ToString());
            }
        }

        private void LoadSystemLogs()
        {
            try
            {
                // Artık zaman bazlı getiriyoruz
                DataTable dt = _dbManager.GetSystemLog(dtpStart.Value, dtpEnd.Value);
                dataGridViewLogs.DataSource = dt;
                FormatGrid();
                ApplyFilters(); // Tablo yenilendiğinde mevcut UI filtrelerini tekrar uygula
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Sistem kayıtları yükleme hatası", "SystemLogs.LoadSystemLogs", ex.ToString());
            }
        }

        private void FormatGrid()
        {
            try
            {
                if (dataGridViewLogs.Columns.Count == 0) return;

                // Hide Id column
                if (dataGridViewLogs.Columns.Contains("Id"))
                    dataGridViewLogs.Columns["Id"].Visible = false;

                // Rename headers
                if (dataGridViewLogs.Columns.Contains("LogLevel"))
                    dataGridViewLogs.Columns["LogLevel"].HeaderText = "Seviye";

                if (dataGridViewLogs.Columns.Contains("Message"))
                    dataGridViewLogs.Columns["Message"].HeaderText = "Mesaj";

                if (dataGridViewLogs.Columns.Contains("LogTime"))
                    dataGridViewLogs.Columns["LogTime"].HeaderText = "Zaman";

                if (dataGridViewLogs.Columns.Contains("Component"))
                    dataGridViewLogs.Columns["Component"].HeaderText = "Bileşen";

                if (dataGridViewLogs.Columns.Contains("Details"))
                    dataGridViewLogs.Columns["Details"].HeaderText = "Detaylar";
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Grid formatlama hatası", "SystemLogs.FormatGrid", ex.ToString());
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewLogs.SelectedRows.Count > 0)
                {
                    // Prompt for password
                    string password = PromptForPassword();
                    
                    if (password == null)
                    {
                        // User cancelled
                        return;
                    }

                    // Verify password from User.config
                    string correctPassword = ConfigurationManager.AppSettings["SuperAdminPassword"];
                    
                    if (password != correctPassword)
                    {
                        MessageBox.Show("Şifreyi yanlış girdiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        DatabaseManager.Instance.LogSystem("WARNING", "Yanlış şifre ile sistem log silme denemesi", "SystemLogs.btnDelete_Click");
                        return;
                    }

                    // Collect selected IDs
                    List<int> idsToDelete = new List<int>();
                    foreach (DataGridViewRow row in dataGridViewLogs.SelectedRows)
                    {
                        int id = Convert.ToInt32(row.Cells["Id"].Value);
                        idsToDelete.Add(id);
                    }

                    // Confirm deletion
                    DialogResult result = MessageBox.Show(
                        $"{idsToDelete.Count} adet sistem kaydı silinecek. Emin misiniz?",
                        "Silme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        if (_dbManager.DeleteSystemLogs(idsToDelete))
                        {
                            MessageBox.Show("Kayıtlar başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DatabaseManager.Instance.LogSystem("INFO", $"{idsToDelete.Count} adet sistem kaydı silindi", "SystemLogs.btnDelete_Click");
                            LoadSystemLogs(); // Refresh grid
                        }
                        else
                        {
                            MessageBox.Show("Silme işlemi sırasında hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen silmek için en az bir satır seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Sistem kayıt silme butonu hatası", "SystemLogs.btnDelete_Click", ex.ToString());
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PromptForPassword()
        {
            // Create a simple password prompt dialog
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Şifre Gerekli",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 350, Text = "Silme işlemi için süper admin şifresini giriniz:" };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 350, PasswordChar = '*' };
            Button confirmation = new Button() { Text = "Tamam", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "İptal", Left = 290, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            cancel.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : null;
        }

        private void btnFetchLogs_Click(object sender, EventArgs e)
        {
            LoadSystemLogs();
            // DatabaseManager.Instance.LogSystem("INFO", $"Sistem kayıtları tarih aralığına göre getirildi: {dtpStart.Value.ToShortDateString()} - {dtpEnd.Value.ToShortDateString()}", "SystemLogs.btnFetchLogs_Click");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dtpEnd.Value = DateTime.Now;
                LoadSystemLogs();
                // DatabaseManager.Instance.LogSystem("INFO", "Sistem kayıtları yenilendi", "SystemLogs.btnRefresh_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Sistem kayıtları yenileme hatası", "SystemLogs.btnRefresh_Click", ex.ToString());
            }
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            try
            {
                // Reset search text
                txtSearchMessage.Text = string.Empty;

                // Reset level filter
                if (cmbLevelFilter.Items.Count > 0)
                    cmbLevelFilter.SelectedIndex = 0;

                // Reset date range to default (Last 3 days)
                dtpStart.Value = DateTime.Now.Date.AddDays(-SystemParameters.LogDisplayDays);
                dtpEnd.Value = DateTime.Now;

                // Refresh data
                LoadSystemLogs();
                
                // DatabaseManager.Instance.LogSystem("INFO", "Filtreler temizlendi ve liste sıfırlandı", "SystemLogs.btnClearFilters_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Filtre temizleme hatası", "SystemLogs.btnClearFilters_Click", ex.ToString());
            }
        }

        private void btnClearOldData_Click(object sender, EventArgs e)
        {
            try
            {
                // Prompt for password
                string password = PromptForPassword();
                if (password == null) return;

                // Verify password from User.config
                string correctPassword = ConfigurationManager.AppSettings["SuperAdminPassword"];
                if (password != correctPassword)
                {
                    MessageBox.Show("Şifreyi yanlış girdiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DatabaseManager.Instance.LogSystem("WARNING", "Yanlış şifre ile toplu sistem log temizleme denemesi", "SystemLogs.btnClearOldData_Click");
                    return;
                }

                // Confirm deletion
                DialogResult result = MessageBox.Show(
                    "Bir haftadan eski tüm sistem kayıtları temizlenecek. Bu işlem geri alınamaz. Emin misiniz?",
                    "Toplu Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (_dbManager.DeleteOldSystemLogs(7))
                    {
                        MessageBox.Show("Eski kayıtlar başarıyla temizlendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DatabaseManager.Instance.LogSystem("INFO", "Bir haftadan eski sistem kayıtları temizlendi", "SystemLogs.btnClearOldData_Click");
                        LoadSystemLogs(); // Refresh grid
                    }
                    else
                    {
                        MessageBox.Show("Temizleme işlemi sırasında hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Toplu sistem kayıt temizleme hatası", "SystemLogs.btnClearOldData_Click", ex.ToString());
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeFilters()
        {
            cmbLevelFilter.Items.Add("Tümü");
            cmbLevelFilter.Items.Add("INFO");
            cmbLevelFilter.Items.Add("WARNING");
            cmbLevelFilter.Items.Add("ERROR");
            cmbLevelFilter.SelectedIndex = 0;
        }

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            try
            {
                if (dataGridViewLogs.DataSource is DataTable dt)
                {
                    List<string> filters = new List<string>();

                    // Message Filter
                    if (!string.IsNullOrWhiteSpace(txtSearchMessage.Text))
                    {
                        filters.Add($"Message LIKE '%{txtSearchMessage.Text.Replace("'", "''")}%'");
                    }

                    // Level Filter
                    if (cmbLevelFilter.SelectedIndex > 0)
                    {
                        filters.Add($"LogLevel = '{cmbLevelFilter.SelectedItem}'");
                    }

                    dt.DefaultView.RowFilter = string.Join(" AND ", filters);
                }
                UpdateRecordCount();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Filtreleme hatası", "SystemLogs.ApplyFilters", ex.ToString());
            }
        }

        private void UpdateRecordCount()
        {
            try
            {
                lblRecordCount.Text = $"Görüntülenen Kayıt Sayısı: {dataGridViewLogs.Rows.Count}";
            }
            catch { }
        }

        private void dataGridViewLogs_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                // Metni seçebilmeleri için düzenleme kontrolünü ReadOnly yapıyoruz.
                // Böylece kullanıcı metni mouse ile karartıp seçebilir ama değiştiremez.
                tb.ReadOnly = true;
            }
        }

        // ── EXCEL: Görüntülenen Kayıtları Excel'e Aktar ─────────────────────────
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter   = "Excel Dosyası |*.xlsx";
                    sfd.FileName = $"Sistem_Kayitlari_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("SistemKayitlari");
                        var labelStyle  = ClosedXML.Excel.XLColor.FromHtml("#F0F0F0");
                        var filterTitle = ClosedXML.Excel.XLColor.FromHtml("#D0D0D0");

                        // ── Filtre bilgi bloğu ──────────────────────────────
                        ws.Cell(1, 1).Value = "Dışa Aktarma Tarihi:";
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 2).Value = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

                        ws.Cell(3, 1).Value = "Uygulanan Filtreler";
                        ws.Cell(3, 1).Style.Font.Bold = true;
                        ws.Cell(3, 1).Style.Fill.BackgroundColor = filterTitle;

                        string msgSearch = string.IsNullOrWhiteSpace(txtSearchMessage.Text) ? "—" : txtSearchMessage.Text.Trim();
                        string levelFilter = cmbLevelFilter.SelectedItem?.ToString() ?? "Tümü";
                        string startDate   = dtpStart.Value.ToString("dd.MM.yyyy");
                        string endDate     = dtpEnd.Value.ToString("dd.MM.yyyy");

                        ws.Cell(4, 1).Value = "Mesaj Arama:";    ws.Cell(4, 2).Value = msgSearch;
                        ws.Cell(5, 1).Value = "Seviye:";         ws.Cell(5, 2).Value = levelFilter;
                        ws.Cell(6, 1).Value = "Tarih Aralığı:";  ws.Cell(6, 2).Value = $"{startDate} — {endDate}";

                        for (int r = 4; r <= 6; r++)
                        {
                            ws.Cell(r, 1).Style.Font.Bold = true;
                            ws.Cell(r, 1).Style.Fill.BackgroundColor = labelStyle;
                        }

                        // ── Veri başlık satırı (8. satır) ──────────────────
                        int headerRow = 8;
                        ws.Cell(headerRow, 1).Value = "Seviye";
                        ws.Cell(headerRow, 2).Value = "Mesaj";
                        ws.Cell(headerRow, 3).Value = "Zaman";
                        ws.Cell(headerRow, 4).Value = "Bileşen";
                        ws.Cell(headerRow, 5).Value = "Detaylar";

                        var headerRange = ws.Range(headerRow, 1, headerRow, 5);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;

                        // ── Veri satırları ──────────────────────────────────
                        int rowNum = headerRow + 1;
                        foreach (DataGridViewRow row in dataGridViewLogs.Rows)
                        {
                            ws.Cell(rowNum, 1).Value = row.Cells["LogLevel"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 2).Value = row.Cells["Message"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 3).Value = row.Cells["LogTime"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 4).Value = row.Cells["Component"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 5).Value = row.Cells["Details"].Value?.ToString() ?? "";
                            rowNum++;
                        }

                        ws.Cell(7, 1).Value = $"Toplam Kayıt: {dataGridViewLogs.Rows.Count}";
                        ws.Cell(7, 1).Style.Font.Italic = true;

                        ws.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }

                    int count = dataGridViewLogs.Rows.Count;
                    MessageBox.Show(
                        $"Kayıtlar başarıyla dışa aktarıldı.\nToplam Kayıt: {count}\nDosya: {sfd.FileName}",
                        "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DatabaseManager.Instance.LogSystem("INFO",
                        $"Sistem logları Excel dışa aktarma: {count} kayıt",
                        "SystemLogs.btnExportExcel_Click");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Excel dışa aktarma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DatabaseManager.Instance.LogSystem("ERROR", "Sistem logları Excel dışa aktarma hatası", "SystemLogs.btnExportExcel_Click", ex.ToString());
            }
        }

        private void menuItemCopyCell_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewLogs.CurrentCell != null && dataGridViewLogs.CurrentCell.Value != null)
                {
                    Clipboard.SetText(dataGridViewLogs.CurrentCell.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kopyalama hatası: " + ex.Message);
            }
        }

        private void menuItemCopyRow_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewLogs.SelectedRows.Count > 0)
                {
                    DataObject dataObj = dataGridViewLogs.GetClipboardContent();
                    if (dataObj != null)
                        Clipboard.SetDataObject(dataObj);
                }
                else if (dataGridViewLogs.CurrentRow != null)
                {
                    // Eğer satır seçili değilse ama üzerine sağ tıklanmışsa o satırı seçip kopyala
                    dataGridViewLogs.CurrentRow.Selected = true;
                    DataObject dataObj = dataGridViewLogs.GetClipboardContent();
                    if (dataObj != null)
                        Clipboard.SetDataObject(dataObj);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kopyalama hatası: " + ex.Message);
            }
        }
    }
}
