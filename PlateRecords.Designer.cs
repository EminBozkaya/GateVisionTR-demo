namespace WinForms_RTSP_Player
{
    partial class PlateRecords
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridViewPlates = new System.Windows.Forms.DataGridView();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnUploadExcel = new System.Windows.Forms.Button();
            this.btnDownloadSample = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.lblPlateFilter = new System.Windows.Forms.Label();
            this.txtSearchPlate = new System.Windows.Forms.TextBox();
            this.lblOwnerFilter = new System.Windows.Forms.Label();
            this.txtSearchOwner = new System.Windows.Forms.TextBox();
            this.lblTypeFilter = new System.Windows.Forms.Label();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.btnClearFilters = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlates)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewPlates
            // 
            this.dataGridViewPlates.AllowUserToAddRows = false;
            this.dataGridViewPlates.AllowUserToDeleteRows = false;
            this.dataGridViewPlates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPlates.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewPlates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPlates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPlates.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewPlates.MultiSelect = false;
            this.dataGridViewPlates.Name = "dataGridViewPlates";
            this.dataGridViewPlates.ReadOnly = true;
            this.dataGridViewPlates.RowTemplate.Height = 25;
            this.dataGridViewPlates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPlates.Size = new System.Drawing.Size(634, 450);
            this.dataGridViewPlates.TabIndex = 0;
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.LightGray;
            this.panelStatus.Controls.Add(this.lblRecordCount);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(0, 608);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.panelStatus.Size = new System.Drawing.Size(801, 30);
            this.panelStatus.TabIndex = 3;
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblRecordCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRecordCount.Location = new System.Drawing.Point(10, 5);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(160, 15);
            this.lblRecordCount.TabIndex = 0;
            this.lblRecordCount.Text = "Görüntülenen Kayıt Sayısı: 0";
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.White;
            this.panelFilters.Controls.Add(this.btnClearFilters);
            this.panelFilters.Controls.Add(this.cmbStatusFilter);
            this.panelFilters.Controls.Add(this.lblStatusFilter);
            this.panelFilters.Controls.Add(this.cmbVehicleType);
            this.panelFilters.Controls.Add(this.lblTypeFilter);
            this.panelFilters.Controls.Add(this.txtSearchOwner);
            this.panelFilters.Controls.Add(this.lblOwnerFilter);
            this.panelFilters.Controls.Add(this.txtSearchPlate);
            this.panelFilters.Controls.Add(this.lblPlateFilter);
            this.panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilters.Location = new System.Drawing.Point(0, 0);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(801, 75);
            this.panelFilters.TabIndex = 2;
            // 
            // lblPlateFilter
            // 
            this.lblPlateFilter.AutoSize = true;
            this.lblPlateFilter.Location = new System.Drawing.Point(12, 12);
            this.lblPlateFilter.Name = "lblPlateFilter";
            this.lblPlateFilter.Size = new System.Drawing.Size(37, 13);
            this.lblPlateFilter.TabIndex = 0;
            this.lblPlateFilter.Text = "Plaka:";
            // 
            // txtSearchPlate
            // 
            this.txtSearchPlate.Location = new System.Drawing.Point(12, 28);
            this.txtSearchPlate.Name = "txtSearchPlate";
            this.txtSearchPlate.Size = new System.Drawing.Size(100, 20);
            this.txtSearchPlate.TabIndex = 1;
            this.txtSearchPlate.TextChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblOwnerFilter
            // 
            this.lblOwnerFilter.AutoSize = true;
            this.lblOwnerFilter.Location = new System.Drawing.Point(120, 12);
            this.lblOwnerFilter.Name = "lblOwnerFilter";
            this.lblOwnerFilter.Size = new System.Drawing.Size(65, 13);
            this.lblOwnerFilter.TabIndex = 2;
            this.lblOwnerFilter.Text = "Araç Sahibi:";
            // 
            // txtSearchOwner
            // 
            this.txtSearchOwner.Location = new System.Drawing.Point(120, 28);
            this.txtSearchOwner.Name = "txtSearchOwner";
            this.txtSearchOwner.Size = new System.Drawing.Size(150, 20);
            this.txtSearchOwner.TabIndex = 3;
            this.txtSearchOwner.TextChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblTypeFilter
            // 
            this.lblTypeFilter.AutoSize = true;
            this.lblTypeFilter.Location = new System.Drawing.Point(280, 12);
            this.lblTypeFilter.Name = "lblTypeFilter";
            this.lblTypeFilter.Size = new System.Drawing.Size(52, 13);
            this.lblTypeFilter.TabIndex = 4;
            this.lblTypeFilter.Text = "Araç Tipi:";
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.FormattingEnabled = true;
            this.cmbVehicleType.Location = new System.Drawing.Point(280, 28);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(120, 21);
            this.cmbVehicleType.TabIndex = 5;
            this.cmbVehicleType.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Location = new System.Drawing.Point(410, 12);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(41, 13);
            this.lblStatusFilter.TabIndex = 6;
            this.lblStatusFilter.Text = "Durum:";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(410, 28);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(120, 21);
            this.cmbStatusFilter.TabIndex = 7;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnClearFilters.FlatAppearance.BorderSize = 0;
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearFilters.ForeColor = System.Drawing.Color.White;
            this.btnClearFilters.Location = new System.Drawing.Point(540, 12);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(110, 41);
            this.btnClearFilters.TabIndex = 8;
            this.btnClearFilters.Text = "Filtreleri Temizle";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.btnClearFilters_Click);
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelButtons.Controls.Add(this.btnExportExcel);
            this.panelButtons.Controls.Add(this.btnDownloadSample);
            this.panelButtons.Controls.Add(this.btnUploadExcel);
            this.panelButtons.Controls.Add(this.btnRefresh);
            this.panelButtons.Controls.Add(this.btnDelete);
            this.panelButtons.Controls.Add(this.btnEdit);
            this.panelButtons.Controls.Add(this.btnAdd);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelButtons.Location = new System.Drawing.Point(634, 0);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(10);
            this.panelButtons.Size = new System.Drawing.Size(166, 450);
            this.panelButtons.TabIndex = 1;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(10, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(146, 45);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Yeni Araç Ekle";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnEdit.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(10, 55);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(146, 45);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Seçileni Düzenle";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(10, 100);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(146, 45);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Seçilen Kaydı Sil";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(10, 145);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(146, 45);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "🔄 Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnUploadExcel
            // 
            this.btnUploadExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnUploadExcel.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUploadExcel.FlatAppearance.BorderSize = 0;
            this.btnUploadExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUploadExcel.ForeColor = System.Drawing.Color.White;
            this.btnUploadExcel.Location = new System.Drawing.Point(10, 190);
            this.btnUploadExcel.Name = "btnUploadExcel";
            this.btnUploadExcel.Size = new System.Drawing.Size(146, 45);
            this.btnUploadExcel.TabIndex = 4;
            this.btnUploadExcel.Text = "Excel'den Plaka Listesi Yükle";
            this.btnUploadExcel.UseVisualStyleBackColor = false;
            this.btnUploadExcel.Click += new System.EventHandler(this.btnUploadExcel_Click);
            // 
            // btnDownloadSample
            // 
            this.btnDownloadSample.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnDownloadSample.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDownloadSample.FlatAppearance.BorderSize = 0;
            this.btnDownloadSample.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownloadSample.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDownloadSample.ForeColor = System.Drawing.Color.White;
            this.btnDownloadSample.Location = new System.Drawing.Point(10, 235);
            this.btnDownloadSample.Name = "btnDownloadSample";
            this.btnDownloadSample.Size = new System.Drawing.Size(146, 45);
            this.btnDownloadSample.TabIndex = 5;
            this.btnDownloadSample.Text = "Örnek Excel Dosyası İndir";
            this.btnDownloadSample.UseVisualStyleBackColor = false;
            this.btnDownloadSample.Click += new System.EventHandler(this.btnDownloadSample_Click);
            //
            // btnExportExcel
            //
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnExportExcel.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnExportExcel.FlatAppearance.BorderSize = 0;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(10, 280);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(146, 45);
            this.btnExportExcel.TabIndex = 6;
            this.btnExportExcel.Text = "Kayıtları Excel'e Aktar";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            //
            // PlateRecords
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(967, 638);
            this.Controls.Add(this.dataGridViewPlates);
            this.Controls.Add(this.panelStatus);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelFilters);
            this.Name = "PlateRecords";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kayıtlı Araç Plaka Listesi";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlates)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewPlates;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnUploadExcel;
        private System.Windows.Forms.Button btnDownloadSample;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Label lblPlateFilter;
        private System.Windows.Forms.TextBox txtSearchPlate;
        private System.Windows.Forms.Label lblOwnerFilter;
        private System.Windows.Forms.TextBox txtSearchOwner;
        private System.Windows.Forms.Label lblTypeFilter;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Button btnClearFilters;
    }
}
