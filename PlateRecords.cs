using System;
using System.Data;
using System.Windows.Forms;
using WinForms_RTSP_Player.Data;

namespace WinForms_RTSP_Player
{
    public partial class PlateRecords : Form
    {
        private DatabaseManager _dbManager;

        public PlateRecords()
        {
            try
            {
                InitializeComponent();
                _dbManager = DatabaseManager.Instance;
                InitializeFilters();
                LoadPlates();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka kayıtları ekranı yükleme hatası", "PlateRecords.Constructor", ex.ToString());
            }
        }

        // ── Veri Yükleme ────────────────────────────────────────────────────────
        private void LoadPlates()
        {
            try
            {
                DataTable dt = _dbManager.GetPlates(false); // Aktif + pasif tümü
                dataGridViewPlates.DataSource = dt;
                FormatGrid();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka listesi yükleme hatası", "PlateRecords.LoadPlates", ex.ToString());
            }
        }

        // ── Grid Formatlama ──────────────────────────────────────────────────────
        private void FormatGrid()
        {
            try
            {
                if (dataGridViewPlates.Columns.Count == 0) return;

                if (dataGridViewPlates.Columns.Contains("PlateNumber"))
                    dataGridViewPlates.Columns["PlateNumber"].HeaderText = "Plaka";
                if (dataGridViewPlates.Columns.Contains("OwnerName"))
                    dataGridViewPlates.Columns["OwnerName"].HeaderText = "Ad Soyad";
                if (dataGridViewPlates.Columns.Contains("VehicleType"))
                    dataGridViewPlates.Columns["VehicleType"].HeaderText = "Araç Tipi";
                if (dataGridViewPlates.Columns.Contains("PhoneNumber"))
                    dataGridViewPlates.Columns["PhoneNumber"].HeaderText = "Telefon";
                if (dataGridViewPlates.Columns.Contains("AptName"))
                    dataGridViewPlates.Columns["AptName"].HeaderText = "Blok";
                if (dataGridViewPlates.Columns.Contains("AptNumber"))
                    dataGridViewPlates.Columns["AptNumber"].HeaderText = "Daire No";
                if (dataGridViewPlates.Columns.Contains("AptKey"))
                    dataGridViewPlates.Columns["AptKey"].Visible = false; // Kullanıcıya gösterilmez
                if (dataGridViewPlates.Columns.Contains("CreatedDate"))
                    dataGridViewPlates.Columns["CreatedDate"].HeaderText = "Kayıt Tarihi";
                if (dataGridViewPlates.Columns.Contains("UpdatedDate"))
                    dataGridViewPlates.Columns["UpdatedDate"].HeaderText = "Güncelleme Tarihi";
                if (dataGridViewPlates.Columns.Contains("Id"))
                    dataGridViewPlates.Columns["Id"].Visible = false;

                dataGridViewPlates.CellFormatting += (s, e) =>
                {
                    if (e.RowIndex >= 0 && dataGridViewPlates.Columns[e.ColumnIndex].Name == "IsActive")
                    {
                        if (e.Value != null && !(e.Value is string))
                        {
                            try
                            {
                                int val = Convert.ToInt32(e.Value);
                                e.Value = val == 1 ? "Aktif" : "Pasif";
                                e.FormattingApplied = true;
                            }
                            catch { }
                        }
                    }
                };

                if (dataGridViewPlates.Columns.Contains("IsActive"))
                {
                    dataGridViewPlates.Columns["IsActive"].HeaderText = "Durum";
                    dataGridViewPlates.Columns["IsActive"].DisplayIndex = 2;
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Grid formatlama hatası", "PlateRecords.FormatGrid", ex.ToString());
            }
        }

        // ── Butonlar ─────────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                AddPlateForm addForm = new AddPlateForm();
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadPlates();
                    DatabaseManager.Instance.LogSystem("INFO", "Yeni plaka eklendi (Dialog OK)", "PlateRecords.btnAdd_Click");
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka ekleme butonu hatası", "PlateRecords.btnAdd_Click", ex.ToString());
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewPlates.SelectedRows.Count > 0)
                {
                    var row = dataGridViewPlates.SelectedRows[0];
                    int    id       = Convert.ToInt32(row.Cells["Id"].Value);
                    string plate    = row.Cells["PlateNumber"].Value?.ToString() ?? "";
                    string owner    = row.Cells["OwnerName"].Value?.ToString() ?? "";
                    string type     = row.Cells["VehicleType"].Value?.ToString() ?? "";
                    bool   isActive = Convert.ToInt32(row.Cells["IsActive"].Value) == 1;
                    string phone    = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
                    string aptName  = row.Cells["AptName"].Value?.ToString() ?? "";
                    string aptNum   = row.Cells["AptNumber"].Value?.ToString() ?? "";

                    AddPlateForm editForm = new AddPlateForm(id, plate, owner, type, isActive, phone, aptName, aptNum);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadPlates();
                        DatabaseManager.Instance.LogSystem("INFO", $"Plaka düzenlendi: {plate}", "PlateRecords.btnEdit_Click");
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen düzenlemek için bir satır seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka düzenleme butonu hatası", "PlateRecords.btnEdit_Click", ex.ToString());
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewPlates.SelectedRows.Count > 0)
                {
                    var row = dataGridViewPlates.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["Id"].Value);
                    string plate = row.Cells["PlateNumber"].Value.ToString();
                    bool isActive = Convert.ToInt32(row.Cells["IsActive"].Value) == 1;

                    if (isActive)
                    {
                        DialogResult result = MessageBox.Show(
                            $"'{plate}' plakalı aracı pasife çekmek (silmek) istediğinize emin misiniz?",
                            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            if (_dbManager.SoftDeletePlate(id))
                            {
                                MessageBox.Show("Kayıt başarıyla pasif duruma getirildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                DatabaseManager.Instance.LogSystem("INFO", $"Plaka pasife çekildi: {plate}", "PlateRecords.btnDelete_Click");
                                LoadPlates();
                            }
                            else
                            {
                                MessageBox.Show("İşlem sırasında hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        DialogResult result = MessageBox.Show(
                            $"'{plate}' plakalı araç zaten PASİF durumdadır.\n\nPasif olan bir kaydı sistemden TAMAMEN kaldırmak istediğinize emin misiniz?",
                            "Kalıcı Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.Yes)
                        {
                            if (_dbManager.HardDeletePlate(id))
                            {
                                MessageBox.Show("Kayıt sistemden kalıcı olarak silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                DatabaseManager.Instance.LogSystem("INFO", $"Plaka KALICI SİLİNDİ: {plate}", "PlateRecords.btnDelete_Click");
                                LoadPlates();
                            }
                            else
                            {
                                MessageBox.Show("Silme işlemi sırasında hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen silmek için bir satır seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka silme butonu hatası", "PlateRecords.btnDelete_Click", ex.ToString());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPlates();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Plaka kayıtları yenileme hatası", "PlateRecords.btnRefresh_Click", ex.ToString());
            }
        }

        // ── Filtreler ────────────────────────────────────────────────────────────
        private void InitializeFilters()
        {
            try
            {
                cmbStatusFilter.Items.Add("Tümü");
                cmbStatusFilter.Items.Add("Aktif Olan Kayıtlar");
                cmbStatusFilter.Items.Add("Silinen Kayıtlar");
                cmbStatusFilter.SelectedIndex = 1;

                cmbVehicleType.Items.Add("Tümü");
                string[] vehicleTypes = { "Binek Araç", "Motosiklet", "Dolmuş/Panelvan", "Minibüs/Otobüs", "Kamyon/Tır", "Kamu Aracı", "Ticari Araç" };
                cmbVehicleType.Items.AddRange(vehicleTypes);
                cmbVehicleType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Filtre başlatma hatası", "PlateRecords.InitializeFilters", ex.ToString());
            }
        }

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            try
            {
                if (dataGridViewPlates.DataSource is DataTable dt)
                {
                    System.Collections.Generic.List<string> filters = new System.Collections.Generic.List<string>();

                    if (!string.IsNullOrWhiteSpace(txtSearchPlate.Text))
                        filters.Add($"PlateNumber LIKE '%{txtSearchPlate.Text.Replace("'", "''")}%'");

                    if (!string.IsNullOrWhiteSpace(txtSearchOwner.Text))
                        filters.Add($"OwnerName LIKE '%{txtSearchOwner.Text.Replace("'", "''")}%'");

                    if (cmbVehicleType.SelectedIndex > 0)
                        filters.Add($"VehicleType = '{cmbVehicleType.SelectedItem}'");

                    if (cmbStatusFilter.SelectedIndex == 1)
                        filters.Add("IsActive = 1");
                    else if (cmbStatusFilter.SelectedIndex == 2)
                        filters.Add("IsActive = 0");

                    dt.DefaultView.RowFilter = string.Join(" AND ", filters);
                }
                UpdateRecordCount();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Filtreleme hatası", "PlateRecords.ApplyFilters", ex.ToString());
            }
        }

        private void UpdateRecordCount()
        {
            try
            {
                lblRecordCount.Text = $"Görüntülenen Kayıt Sayısı: {dataGridViewPlates.Rows.Count}";
            }
            catch { }
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearchPlate.Text = string.Empty;
                txtSearchOwner.Text = string.Empty;
                if (cmbVehicleType.Items.Count > 0) cmbVehicleType.SelectedIndex = 0;
                if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 1;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR", "Filtre temizleme hatası", "PlateRecords.btnClearFilters_Click", ex.ToString());
            }
        }

        // ── EXCEL: Örnek Şablon İndir (5 kolon) ─────────────────────────────────
        private void btnDownloadSample_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter   = "Excel Dosyası |*.xlsx";
                    sfd.FileName = "Plaka_Listesi_Ornek.xlsx";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (var workbook = new ClosedXML.Excel.XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("PlakaListesi");

                            // Başlık satırı
                            ws.Cell(1, 1).Value = "Plaka";
                            ws.Cell(1, 2).Value = "Ad Soyad";
                            ws.Cell(1, 3).Value = "Telefon";
                            ws.Cell(1, 4).Value = "Blok";
                            ws.Cell(1, 5).Value = "Daire No";

                            var headerRange = ws.Range("A1:E1");
                            headerRange.Style.Font.Bold = true;
                            headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;

                            // Örnek veri satırı
                            ws.Cell(2, 1).Value = "34ABC123";
                            ws.Cell(2, 2).Value = "ABCD EFGH";
                            ws.Cell(2, 3).Value = "5555555555";
                            ws.Cell(2, 4).Value = "A";
                            ws.Cell(2, 5).Value = "1";

                            ws.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Örnek dosya başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya oluşturulurken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DatabaseManager.Instance.LogSystem("ERROR", "Örnek excel indirme hatası", "PlateRecords.btnDownloadSample_Click", ex.ToString());
            }
        }

        // ── EXCEL: Excel'den Plaka Listesi Yükle (5 kolon) ──────────────────────
        private void btnUploadExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Excel Dosyası |*.xlsx";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (var workbook = new ClosedXML.Excel.XLWorkbook(ofd.FileName))
                        {
                            var worksheet = workbook.Worksheet(1);

                            // ── Header doğrulaması (5 kolon) ──
                            string h1 = worksheet.Cell(1, 1).GetString();
                            string h2 = worksheet.Cell(1, 2).GetString();
                            string h3 = worksheet.Cell(1, 3).GetString();
                            string h4 = worksheet.Cell(1, 4).GetString();
                            string h5 = worksheet.Cell(1, 5).GetString();

                            if (h1 != "Plaka" || h2 != "Ad Soyad" || h3 != "Telefon" || h4 != "Blok" || h5 != "Daire No")
                            {
                                MessageBox.Show(
                                    "Lütfen güncel Örnek Excel Formatına uygun bir dosya yükleyiniz.\n\n" +
                                    "Beklenen Format (5 kolon):\n" +
                                    "  A=Plaka | B=Ad Soyad | C=Telefon | D=Blok | E=Daire No\n\n" +
                                    "\"Örnek Excel Dosyası İndir\" butonunu kullanarak yeni şablonu indirebilirsiniz.",
                                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            int totalExcelCount   = 0;
                            int successCount      = 0;
                            int duplicateCount    = 0;
                            int invalidPlateCount = 0;
                            int missingNameCount  = 0;
                            int missingAptCount   = 0;
                            int errorCount        = 0;

                            System.Collections.Generic.List<string>   duplicatePlates    = new System.Collections.Generic.List<string>();
                            System.Collections.Generic.List<string>   errorDetails       = new System.Collections.Generic.List<string>();
                            System.Collections.Generic.HashSet<string> uniquePlatesInExcel = new System.Collections.Generic.HashSet<string>();

                            var rows = worksheet.RangeUsed().RowsUsed();
                            foreach (var row in rows)
                            {
                                if (row.RowNumber() == 1) continue; // Başlık satırını atla

                                string rawPlate   = row.Cell(1).GetString();
                                string rawOwner   = row.Cell(2).GetString();
                                string rawPhone   = row.Cell(3).GetString();
                                string rawAptName = row.Cell(4).GetString();
                                string rawAptNum  = row.Cell(5).GetString();

                                if (string.IsNullOrWhiteSpace(rawPlate) && string.IsNullOrWhiteSpace(rawOwner)) continue;

                                totalExcelCount++;

                                // Plaka normalleştir
                                string normalizedPlate = rawPlate.Replace(" ", "").ToUpper();

                                // Excel içi tekrar kontrolü
                                if (uniquePlatesInExcel.Contains(normalizedPlate)) continue;
                                uniquePlatesInExcel.Add(normalizedPlate);

                                // Plaka uzunluk kontrolü
                                if (string.IsNullOrWhiteSpace(normalizedPlate) ||
                                    normalizedPlate.Length < WinForms_RTSP_Player.Utilities.SystemParameters.PlateMinimumLength ||
                                    normalizedPlate.Length > WinForms_RTSP_Player.Utilities.SystemParameters.PlateMaximumLength)
                                {
                                    invalidPlateCount++;
                                    continue;
                                }

                                // Ad Soyad normalleştir + kontrol
                                string finalOwnerName = NormalizeText(rawOwner);
                                if (string.IsNullOrWhiteSpace(finalOwnerName) || finalOwnerName.Length < 3)
                                {
                                    missingNameCount++;
                                    continue;
                                }
                                if (finalOwnerName.Length > 50) finalOwnerName = finalOwnerName.Substring(0, 50);

                                // Yeni alanları normalleştir
                                string finalPhone   = NormalizeText(rawPhone ?? "");     // Opsiyonel
                                string finalAptName = NormalizeText(rawAptName ?? "");  // Zorunlu
                                string finalAptNum  = NormalizeText(rawAptNum ?? "");   // Zorunlu

                                // Blok ve Daire No zorunlu kontrolü
                                if (string.IsNullOrWhiteSpace(finalAptName) || string.IsNullOrWhiteSpace(finalAptNum))
                                {
                                    missingAptCount++;
                                    continue;
                                }

                                // AptKey otomatik oluştur
                                string aptKey = $"{finalAptName}-{finalAptNum}";

                                try
                                {
                                    // DB'de var mı kontrolü
                                    if (_dbManager.IsPlateExists(normalizedPlate))
                                    {
                                        duplicateCount++;
                                        duplicatePlates.Add(normalizedPlate);
                                        continue;
                                    }

                                    // DB'ye ekle
                                    if (_dbManager.AddPlate(normalizedPlate, finalPhone, finalOwnerName, "Binek Araç", finalAptName, finalAptNum, aptKey, true))
                                    {
                                        successCount++;
                                    }
                                    else
                                    {
                                        errorCount++;
                                        errorDetails.Add($"{normalizedPlate}: db hatası");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    errorCount++;
                                    errorDetails.Add($"{normalizedPlate}: {ex.Message}");
                                }
                            }

                            LoadPlates();

                            string resultMessage = $@"İşlem Tamamlandı.

Exceldeki Benzersiz Plaka Toplam Kayıt Sayısı : {uniquePlatesInExcel.Count}
Veri Tabanına Eklenen Başarılı Kayıt Sayısı   : {successCount}
Veri Tabanı ile Çakışan Kayıt Sayısı          : {duplicateCount}{(duplicatePlates.Count > 0 ? " (" + string.Join(", ", duplicatePlates) + ")" : "")}
Plaka Bilgisi Eksik Veya Hatalı Kayıt Sayısı  : {invalidPlateCount}
Ad-Soyad Bilgisi Eksik Kayıt Sayısı           : {missingNameCount}
Blok / Daire No Eksik Kayıt Sayısı            : {missingAptCount}
Hata Alınan Kayıt Sayısı                      : {errorCount}{(errorDetails.Count > 0 ? " (" + string.Join(", ", errorDetails) + ")" : "")}";

                            MessageBox.Show(resultMessage, "Yükleme Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Excel yükleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DatabaseManager.Instance.LogSystem("ERROR", "Excel plaka yükleme hatası", "PlateRecords.btnUploadExcel_Click", ex.ToString());
            }
        }

        // ── EXCEL: Aktif Kayıtları Import Formatında Dışa Aktar (DB → Excel) ──────
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var activePlates = DatabaseManager.Instance.GetPlates(onlyActive: true);

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter   = "Excel Dosyası |*.xlsx";
                    sfd.FileName = $"Plaka_Listesi_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("PlakaListesi");

                        ws.Cell(1, 1).Value = "Plaka";
                        ws.Cell(1, 2).Value = "Ad Soyad";
                        ws.Cell(1, 3).Value = "Telefon";
                        ws.Cell(1, 4).Value = "Blok";
                        ws.Cell(1, 5).Value = "Daire No";

                        var headerRange = ws.Range("A1:E1");
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;

                        int rowNum = 2;
                        foreach (DataRow row in activePlates.Rows)
                        {
                            ws.Cell(rowNum, 1).Value = row["PlateNumber"]?.ToString() ?? "";
                            ws.Cell(rowNum, 2).Value = row["OwnerName"]?.ToString() ?? "";
                            ws.Cell(rowNum, 3).Value = row["PhoneNumber"]?.ToString() ?? "";
                            ws.Cell(rowNum, 4).Value = row["AptName"]?.ToString() ?? "";
                            ws.Cell(rowNum, 5).Value = row["AptNumber"]?.ToString() ?? "";
                            rowNum++;
                        }

                        ws.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }

                    int count = activePlates.Rows.Count;
                    MessageBox.Show(
                        $"Aktif kayıtlar başarıyla dışa aktarıldı.\nToplam Kayıt: {count}\nDosya: {sfd.FileName}",
                        "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DatabaseManager.Instance.LogSystem("INFO",
                        $"Excel dışa aktarma tamamlandı: {count} aktif kayıt",
                        "PlateRecords.btnExportExcel_Click");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Excel dışa aktarma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DatabaseManager.Instance.LogSystem("ERROR", "Excel dışa aktarma hatası", "PlateRecords.btnExportExcel_Click", ex.ToString());
            }
        }

        // ── Yardımcı: Trim + Türkçe → Büyük Harf ───────────────────────────────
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
    }
}
