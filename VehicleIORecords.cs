using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using WinForms_RTSP_Player.Data;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player
{
    public partial class VehicleIORecords : Form
    {
        private DatabaseManager _dbManager;

        public VehicleIORecords()
        {
            try
            {
                InitializeComponent();
                _dbManager = DatabaseManager.Instance;
                
                // Tarih aralığını ayarla (Varsayılan N gün öncesinden bugüne)
                dtpStart.Value = DateTime.Now.Date.AddDays(-SystemParameters.LogDisplayDays);
                dtpEnd.Value = DateTime.Now;

                // Subscribe to CellFormatting event before loading data
                dataGridViewLogs.CellFormatting += DataGridViewLogs_CellFormatting;
                
                InitializeFilters();
                LoadAccessLogs();
                
                // Allow multiple row selection
                dataGridViewLogs.MultiSelect = true;
                dataGridViewLogs.EditingControlShowing += dataGridViewLogs_EditingControlShowing;
                
                // DatabaseManager.Instance.LogSystem("INFO", "Araç giriş/çıkış kayıtları ekranı açıldı", "VehicleIORecords.Constructor");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Araç giriş/çıkış kayıtları ekranı yükleme hatası", "VehicleIORecords.Constructor", ex.ToString());
            }
        }

        private void LoadAccessLogs()
        {
            try
            {
                // Artık zaman bazlı getiriyoruz
                DataTable dt = _dbManager.GetAccessLog(dtpStart.Value, dtpEnd.Value);
                dataGridViewLogs.DataSource = dt;
                FormatGrid();
                ApplyFilters(); // Tablo yenilendiğinde mevcut UI filtrelerini tekrar uygula
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Giriş/çıkış kayıtları yükleme hatası", "VehicleIORecords.LoadAccessLogs", ex.ToString());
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

                // AptKey (PlateOwner) iş mantığı için DataTable'da tutulur ama kullanıcıya gösterilmez
                if (dataGridViewLogs.Columns.Contains("PlateOwner"))
                    dataGridViewLogs.Columns["PlateOwner"].Visible = false;

                // Rename headers
                if (dataGridViewLogs.Columns.Contains("PlateNumber"))
                    dataGridViewLogs.Columns["PlateNumber"].HeaderText = "Plaka";

                if (dataGridViewLogs.Columns.Contains("OwnerName"))
                    dataGridViewLogs.Columns["OwnerName"].HeaderText = "Araç Sahibi";

                if (dataGridViewLogs.Columns.Contains("AptName"))
                    dataGridViewLogs.Columns["AptName"].HeaderText = "Blok";

                if (dataGridViewLogs.Columns.Contains("AptNumber"))
                    dataGridViewLogs.Columns["AptNumber"].HeaderText = "Daire No";

                if (dataGridViewLogs.Columns.Contains("AccessType"))
                    dataGridViewLogs.Columns["AccessType"].HeaderText = "Giriş/Çıkış";

                if (dataGridViewLogs.Columns.Contains("AccessTime"))
                    dataGridViewLogs.Columns["AccessTime"].HeaderText = "Zaman";

                if (dataGridViewLogs.Columns.Contains("IsAuthorized"))
                    dataGridViewLogs.Columns["IsAuthorized"].HeaderText = "Yetki_Durumu";

                if (dataGridViewLogs.Columns.Contains("Confidence"))
                    dataGridViewLogs.Columns["Confidence"].HeaderText = "Doğruluk_Oranı";

                if (dataGridViewLogs.Columns.Contains("Notes"))
                    dataGridViewLogs.Columns["Notes"].HeaderText = "Notlar";

                // Sütun sırası: Plaka, Araç Sahibi, Blok, Daire No, Giriş/Çıkış, ...
                SetDisplayIndex("PlateNumber", 0);
                SetDisplayIndex("OwnerName", 1);
                SetDisplayIndex("AptName", 2);
                SetDisplayIndex("AptNumber", 3);
                SetDisplayIndex("AccessType", 4);
                SetDisplayIndex("AccessTime", 5);
                SetDisplayIndex("IsAuthorized", 6);
                SetDisplayIndex("Confidence", 7);
                SetDisplayIndex("Notes", 8);
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Grid formatlama hatası", "VehicleIORecords.FormatGrid", ex.ToString());
            }
        }

        private void SetDisplayIndex(string columnName, int index)
        {
            if (dataGridViewLogs.Columns.Contains(columnName))
                dataGridViewLogs.Columns[columnName].DisplayIndex = index;
        }

        private void DataGridViewLogs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (dataGridViewLogs.Columns[e.ColumnIndex].Name == "AccessType" && e.Value != null)
                {
                    string accessType = e.Value.ToString();
                    if (accessType == "IN")
                        e.Value = "Giriş";
                    else if (accessType == "OUT")
                        e.Value = "Çıkış";
                }
                else if (dataGridViewLogs.Columns[e.ColumnIndex].Name == "IsAuthorized" && e.Value != null)
                {
                    int isAuthorized = Convert.ToInt32(e.Value);
                    e.Value = isAuthorized == 1 ? "Kayıtlı" : "Kayıtsız";
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Hücre formatlama hatası", "VehicleIORecords.DataGridViewLogs_CellFormatting", ex.ToString());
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
                        DatabaseManager.Instance.LogSystem("WARNING", "Yanlış şifre ile silme denemesi", "VehicleIORecords.btnDelete_Click");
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
                        $"{idsToDelete.Count} adet kayıt silinecek. Emin misiniz?",
                        "Silme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        if (_dbManager.DeleteAccessLogs(idsToDelete))
                        {
                            MessageBox.Show("Kayıtlar başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DatabaseManager.Instance.LogSystem("INFO", $"{idsToDelete.Count} adet giriş/çıkış kaydı silindi", "VehicleIORecords.btnDelete_Click");
                            LoadAccessLogs(); // Refresh grid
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
                DatabaseManager.Instance.LogSystem("ERROR", "Kayıt silme butonu hatası", "VehicleIORecords.btnDelete_Click", ex.ToString());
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
            LoadAccessLogs();
            // DatabaseManager.Instance.LogSystem("INFO", $"Erişim kayıtları tarih aralığına göre getirildi: {dtpStart.Value.ToShortDateString()} - {dtpEnd.Value.ToShortDateString()}", "VehicleIORecords.btnFetchLogs_Click");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dtpEnd.Value = DateTime.Now;
                LoadAccessLogs();
                // DatabaseManager.Instance.LogSystem("INFO", "Araç giriş/çıkış kayıtları yenilendi", "VehicleIORecords.btnRefresh_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Giriş/çıkış kayıtları yenileme hatası", "VehicleIORecords.btnRefresh_Click", ex.ToString());
            }
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            try
            {
                // Reset search text
                txtSearchPlate.Text = string.Empty;

                // Reset combo boxes
                if (cmbTypeFilter.Items.Count > 0) cmbTypeFilter.SelectedIndex = 0;
                if (cmbAuthFilter.Items.Count > 0) cmbAuthFilter.SelectedIndex = 0;

                // Reset date range to default (Last 3 days)
                dtpStart.Value = DateTime.Now.Date.AddDays(-SystemParameters.LogDisplayDays);
                dtpEnd.Value = DateTime.Now;

                // Refresh data
                LoadAccessLogs();
                
                // DatabaseManager.Instance.LogSystem("INFO", "Filtreler temizlendi ve liste sıfırlandı", "VehicleIORecords.btnClearFilters_Click");
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Filtre temizleme hatası", "VehicleIORecords.btnClearFilters_Click", ex.ToString());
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
                    DatabaseManager.Instance.LogSystem("WARNING", "Yanlış şifre ile toplu log temizleme denemesi", "VehicleIORecords.btnClearOldData_Click");
                    return;
                }

                // Confirm deletion
                DialogResult result = MessageBox.Show(
                    "Bir haftadan eski tüm giriş/çıkış kayıtları temizlenecek. Bu işlem geri alınamaz. Emin misiniz?",
                    "Toplu Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (_dbManager.DeleteOldAccessLogs(7))
                    {
                        MessageBox.Show("Eski kayıtlar başarıyla temizlendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DatabaseManager.Instance.LogSystem("INFO", "Bir haftadan eski giriş/çıkış kayıtları temizlendi", "VehicleIORecords.btnClearOldData_Click");
                        LoadAccessLogs(); // Refresh grid
                    }
                    else
                    {
                        MessageBox.Show("Temizleme işlemi sırasında hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Toplu kayıt temizleme hatası", "VehicleIORecords.btnClearOldData_Click", ex.ToString());
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeFilters()
        {
            cmbTypeFilter.Items.Add("Tümü");
            cmbTypeFilter.Items.Add("Giriş");
            cmbTypeFilter.Items.Add("Çıkış");
            cmbTypeFilter.SelectedIndex = 0;

            cmbAuthFilter.Items.Add("Tümü");
            cmbAuthFilter.Items.Add("Kayıtlı");
            cmbAuthFilter.Items.Add("Kayıtsız");
            cmbAuthFilter.SelectedIndex = 0;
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

                    // Serbest metin araması: Plaka + Araç Sahibi + Blok + Daire No
                    // sütunlarının hepsinde eşleşme arar.
                    if (!string.IsNullOrWhiteSpace(txtSearchPlate.Text))
                    {
                        string term = txtSearchPlate.Text.Replace("'", "''");
                        string combined =
                            $"(PlateNumber LIKE '%{term}%' " +
                            $"OR IsNull(OwnerName, '') LIKE '%{term}%' " +
                            $"OR IsNull(AptName, '') LIKE '%{term}%' " +
                            $"OR IsNull(AptNumber, '') LIKE '%{term}%')";
                        filters.Add(combined);
                    }

                    // Type Filter (IN/OUT)
                    if (cmbTypeFilter.SelectedIndex > 0)
                    {
                        string type = cmbTypeFilter.SelectedItem.ToString() == "Giriş" ? "IN" : "OUT";
                        filters.Add($"AccessType = '{type}'");
                    }

                    // Auth Filter (1/0)
                    if (cmbAuthFilter.SelectedIndex > 0)
                    {
                        int auth = cmbAuthFilter.SelectedItem.ToString() == "Kayıtlı" ? 1 : 0;
                        filters.Add($"IsAuthorized = {auth}");
                    }

                    dt.DefaultView.RowFilter = string.Join(" AND ", filters);
                }
                UpdateRecordCount();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Filtreleme hatası", "VehicleIORecords.ApplyFilters", ex.ToString());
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
                    sfd.FileName = $"Giris_Cikis_Kayitlari_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("GirisCikisKayitlari");
                        var labelStyle  = ClosedXML.Excel.XLColor.FromHtml("#F0F0F0");
                        var filterTitle = ClosedXML.Excel.XLColor.FromHtml("#D0D0D0");

                        // ── Filtre bilgi bloğu ──────────────────────────────
                        ws.Cell(1, 1).Value = "Dışa Aktarma Tarihi:";
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 2).Value = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

                        ws.Cell(3, 1).Value = "Uygulanan Filtreler";
                        ws.Cell(3, 1).Style.Font.Bold = true;
                        ws.Cell(3, 1).Style.Fill.BackgroundColor = filterTitle;

                        string plateSearch  = string.IsNullOrWhiteSpace(txtSearchPlate.Text) ? "—" : txtSearchPlate.Text.Trim();
                        string typeFilter   = cmbTypeFilter.SelectedItem?.ToString() ?? "Tümü";
                        string authFilter   = cmbAuthFilter.SelectedItem?.ToString() ?? "Tümü";
                        string startDate    = dtpStart.Value.ToString("dd.MM.yyyy");
                        string endDate      = dtpEnd.Value.ToString("dd.MM.yyyy");

                        ws.Cell(4, 1).Value = "Plaka Arama:";    ws.Cell(4, 2).Value = plateSearch;
                        ws.Cell(5, 1).Value = "Giriş/Çıkış:";   ws.Cell(5, 2).Value = typeFilter;
                        ws.Cell(6, 1).Value = "Yetki Durumu:";   ws.Cell(6, 2).Value = authFilter;
                        ws.Cell(7, 1).Value = "Tarih Aralığı:";  ws.Cell(7, 2).Value = $"{startDate} — {endDate}";

                        for (int r = 4; r <= 7; r++)
                        {
                            ws.Cell(r, 1).Style.Font.Bold = true;
                            ws.Cell(r, 1).Style.Fill.BackgroundColor = labelStyle;
                        }

                        // ── Veri başlık satırı (9. satır) ──────────────────
                        int headerRow = 9;
                        ws.Cell(headerRow, 1).Value = "Plaka";
                        ws.Cell(headerRow, 2).Value = "Araç Sahibi";
                        ws.Cell(headerRow, 3).Value = "Blok";
                        ws.Cell(headerRow, 4).Value = "Daire No";
                        ws.Cell(headerRow, 5).Value = "Giriş/Çıkış";
                        ws.Cell(headerRow, 6).Value = "Zaman";
                        ws.Cell(headerRow, 7).Value = "Yetki Durumu";
                        ws.Cell(headerRow, 8).Value = "Doğruluk Oranı (%)";
                        ws.Cell(headerRow, 9).Value = "Notlar";

                        var headerRange = ws.Range(headerRow, 1, headerRow, 9);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;

                        // ── Veri satırları ──────────────────────────────────
                        int rowNum = headerRow + 1;
                        foreach (DataGridViewRow row in dataGridViewLogs.Rows)
                        {
                            string accessType = row.Cells["AccessType"].Value?.ToString() ?? "";
                            string accessTypeLabel = accessType == "IN" ? "Giriş" : accessType == "OUT" ? "Çıkış" : accessType;

                            int.TryParse(row.Cells["IsAuthorized"].Value?.ToString(), out int isAuth);
                            string authLabel = isAuth == 1 ? "Kayıtlı" : "Kayıtsız";

                            ws.Cell(rowNum, 1).Value = row.Cells["PlateNumber"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 2).Value = row.Cells["OwnerName"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 3).Value = row.Cells["AptName"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 4).Value = row.Cells["AptNumber"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 5).Value = accessTypeLabel;
                            ws.Cell(rowNum, 6).Value = row.Cells["AccessTime"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 7).Value = authLabel;
                            ws.Cell(rowNum, 8).Value = row.Cells["Confidence"].Value?.ToString() ?? "";
                            ws.Cell(rowNum, 9).Value = row.Cells["Notes"].Value?.ToString() ?? "";
                            rowNum++;
                        }

                        ws.Cell(8, 1).Value = $"Toplam Kayıt: {dataGridViewLogs.Rows.Count}";
                        ws.Cell(8, 1).Style.Font.Italic = true;

                        ws.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }

                    int count = dataGridViewLogs.Rows.Count;
                    MessageBox.Show(
                        $"Kayıtlar başarıyla dışa aktarıldı.\nToplam Kayıt: {count}\nDosya: {sfd.FileName}",
                        "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DatabaseManager.Instance.LogSystem("INFO",
                        $"Araç giriş/çıkış Excel dışa aktarma: {count} kayıt",
                        "VehicleIORecords.btnExportExcel_Click");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Excel dışa aktarma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DatabaseManager.Instance.LogSystem("ERROR", "Araç giriş/çıkış Excel dışa aktarma hatası", "VehicleIORecords.btnExportExcel_Click", ex.ToString());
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
