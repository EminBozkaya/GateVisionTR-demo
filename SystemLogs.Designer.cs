namespace WinForms_RTSP_Player
{
    partial class SystemLogs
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
            components = new System.ComponentModel.Container();
            dataGridViewLogs = new DataGridView();
            contextMenuStripLogs = new ContextMenuStrip(components);
            menuItemCopyCell = new ToolStripMenuItem();
            menuItemCopyRow = new ToolStripMenuItem();
            panelButtons = new Panel();
            btnClearOldData = new Button();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnExportExcel = new Button();
            panelStatus = new Panel();
            lblRecordCount = new Label();
            panelFilters = new Panel();
            btnFetchLogs = new Button();
            btnClearFilters = new Button();
            dtpEnd = new DateTimePicker();
            lblEndDate = new Label();
            dtpStart = new DateTimePicker();
            lblStartDate = new Label();
            cmbLevelFilter = new ComboBox();
            lblLevelFilter = new Label();
            txtSearchMessage = new TextBox();
            lblMessageFilter = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).BeginInit();
            contextMenuStripLogs.SuspendLayout();
            panelButtons.SuspendLayout();
            panelFilters.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewLogs
            // 
            dataGridViewLogs.AllowUserToAddRows = false;
            dataGridViewLogs.AllowUserToDeleteRows = false;
            dataGridViewLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLogs.BackgroundColor = Color.White;
            dataGridViewLogs.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            dataGridViewLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLogs.ContextMenuStrip = contextMenuStripLogs;
            dataGridViewLogs.Dock = DockStyle.Fill;
            dataGridViewLogs.Location = new Point(0, 0);
            dataGridViewLogs.Margin = new Padding(4, 3, 4, 3);
            dataGridViewLogs.Name = "dataGridViewLogs";
            dataGridViewLogs.Size = new Size(967, 638);
            dataGridViewLogs.TabIndex = 0;
            // 
            // contextMenuStripLogs
            // 
            contextMenuStripLogs.Items.AddRange(new ToolStripItem[] { menuItemCopyCell, menuItemCopyRow });
            contextMenuStripLogs.Name = "contextMenuStripLogs";
            contextMenuStripLogs.Size = new Size(161, 48);
            // 
            // menuItemCopyCell
            // 
            menuItemCopyCell.Name = "menuItemCopyCell";
            menuItemCopyCell.Size = new Size(160, 22);
            menuItemCopyCell.Text = "Hücreyi Kopyala";
            menuItemCopyCell.Click += menuItemCopyCell_Click;
            // 
            // menuItemCopyRow
            // 
            menuItemCopyRow.Name = "menuItemCopyRow";
            menuItemCopyRow.Size = new Size(160, 22);
            menuItemCopyRow.Text = "Satırı Kopyala";
            menuItemCopyRow.Click += menuItemCopyRow_Click;
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.WhiteSmoke;
            panelButtons.Controls.Add(btnExportExcel);
            panelButtons.Controls.Add(btnClearOldData);
            panelButtons.Controls.Add(btnRefresh);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Dock = DockStyle.Right;
            panelButtons.Location = new Point(773, 87);
            panelButtons.Margin = new Padding(4, 3, 4, 3);
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(12, 12, 12, 12);
            panelButtons.Size = new Size(194, 551);
            panelButtons.TabIndex = 1;
            // 
            // btnClearOldData
            // 
            btnClearOldData.BackColor = Color.FromArgb(127, 140, 141);
            btnClearOldData.Dock = DockStyle.Top;
            btnClearOldData.FlatAppearance.BorderSize = 0;
            btnClearOldData.FlatStyle = FlatStyle.Flat;
            btnClearOldData.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearOldData.ForeColor = Color.White;
            btnClearOldData.Location = new Point(12, 116);
            btnClearOldData.Margin = new Padding(4, 3, 4, 3);
            btnClearOldData.Name = "btnClearOldData";
            btnClearOldData.Size = new Size(170, 69);
            btnClearOldData.TabIndex = 2;
            btnClearOldData.Text = "Son bir hafta verilerinin dışındakileri temizle";
            btnClearOldData.UseVisualStyleBackColor = false;
            btnClearOldData.Click += btnClearOldData_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(52, 152, 219);
            btnRefresh.Dock = DockStyle.Top;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(12, 64);
            btnRefresh.Margin = new Padding(4, 3, 4, 3);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(170, 52);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "🔄 Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.Dock = DockStyle.Top;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(12, 12);
            btnDelete.Margin = new Padding(4, 3, 4, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(170, 52);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Seçileni Sil";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // btnExportExcel
            //
            btnExportExcel.BackColor = Color.FromArgb(39, 174, 96);
            btnExportExcel.Dock = DockStyle.Top;
            btnExportExcel.FlatAppearance.BorderSize = 0;
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Location = new Point(12, 185);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(170, 52);
            btnExportExcel.TabIndex = 3;
            btnExportExcel.Text = "Kayıtları Excel'e Aktar";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;
            //
            // panelStatus
            // 
            panelStatus.BackColor = Color.LightGray;
            panelStatus.Controls.Add(lblRecordCount);
            panelStatus.Dock = DockStyle.Bottom;
            panelStatus.Location = new Point(0, 608);
            panelStatus.Name = "panelStatus";
            panelStatus.Padding = new Padding(10, 5, 10, 5);
            panelStatus.Size = new Size(773, 30);
            panelStatus.TabIndex = 3;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Dock = DockStyle.Left;
            lblRecordCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecordCount.Location = new Point(10, 5);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(160, 15);
            lblRecordCount.TabIndex = 0;
            lblRecordCount.Text = "Görüntülenen Kayıt Sayısı: 0";
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(btnClearFilters);
            panelFilters.Controls.Add(btnFetchLogs);
            panelFilters.Controls.Add(dtpEnd);
            panelFilters.Controls.Add(lblEndDate);
            panelFilters.Controls.Add(dtpStart);
            panelFilters.Controls.Add(lblStartDate);
            panelFilters.Controls.Add(cmbLevelFilter);
            panelFilters.Controls.Add(lblLevelFilter);
            panelFilters.Controls.Add(txtSearchMessage);
            panelFilters.Controls.Add(lblMessageFilter);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 0);
            panelFilters.Margin = new Padding(4, 3, 4, 3);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(967, 87);
            panelFilters.TabIndex = 2;
            // 
            // btnClearFilters
            // 
            btnClearFilters.BackColor = Color.FromArgb(149, 165, 166);
            btnClearFilters.FlatAppearance.BorderSize = 0;
            btnClearFilters.FlatStyle = FlatStyle.Flat;
            btnClearFilters.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearFilters.ForeColor = Color.White;
            btnClearFilters.Location = new Point(738, 14);
            btnClearFilters.Margin = new Padding(4, 3, 4, 3);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(110, 47);
            btnClearFilters.TabIndex = 9;
            btnClearFilters.Text = "Filtreleri Temizle";
            btnClearFilters.UseVisualStyleBackColor = false;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // btnFetchLogs
            // 
            btnFetchLogs.BackColor = Color.FromArgb(46, 204, 113);
            btnFetchLogs.FlatAppearance.BorderSize = 0;
            btnFetchLogs.FlatStyle = FlatStyle.Flat;
            btnFetchLogs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFetchLogs.ForeColor = Color.White;
            btnFetchLogs.Location = new Point(648, 14);
            btnFetchLogs.Margin = new Padding(4, 3, 4, 3);
            btnFetchLogs.Name = "btnFetchLogs";
            btnFetchLogs.Size = new Size(82, 47);
            btnFetchLogs.TabIndex = 8;
            btnFetchLogs.Text = "Listeyi Getir";
            btnFetchLogs.UseVisualStyleBackColor = false;
            btnFetchLogs.Click += btnFetchLogs_Click;
            // 
            // dtpEnd
            // 
            dtpEnd.Format = DateTimePickerFormat.Short;
            dtpEnd.Location = new Point(525, 32);
            dtpEnd.Margin = new Padding(4, 3, 4, 3);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(110, 23);
            dtpEnd.TabIndex = 7;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(525, 14);
            lblEndDate.Margin = new Padding(4, 0, 4, 0);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(32, 15);
            lblEndDate.TabIndex = 6;
            lblEndDate.Text = "Bitiş:";
            // 
            // dtpStart
            // 
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(402, 32);
            dtpStart.Margin = new Padding(4, 3, 4, 3);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(110, 23);
            dtpStart.TabIndex = 5;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(402, 14);
            lblStartDate.Margin = new Padding(4, 0, 4, 0);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(60, 15);
            lblStartDate.TabIndex = 4;
            lblStartDate.Text = "Başlangıç:";
            // 
            // cmbLevelFilter
            // 
            cmbLevelFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevelFilter.FormattingEnabled = true;
            cmbLevelFilter.Location = new Point(268, 32);
            cmbLevelFilter.Margin = new Padding(4, 3, 4, 3);
            cmbLevelFilter.Name = "cmbLevelFilter";
            cmbLevelFilter.Size = new Size(116, 23);
            cmbLevelFilter.TabIndex = 3;
            cmbLevelFilter.SelectedIndexChanged += FilterControl_Changed;
            // 
            // lblLevelFilter
            // 
            lblLevelFilter.AutoSize = true;
            lblLevelFilter.Location = new Point(268, 14);
            lblLevelFilter.Margin = new Padding(4, 0, 4, 0);
            lblLevelFilter.Name = "lblLevelFilter";
            lblLevelFilter.Size = new Size(43, 15);
            lblLevelFilter.TabIndex = 2;
            lblLevelFilter.Text = "Seviye:";
            // 
            // txtSearchMessage
            // 
            txtSearchMessage.Location = new Point(14, 32);
            txtSearchMessage.Margin = new Padding(4, 3, 4, 3);
            txtSearchMessage.Name = "txtSearchMessage";
            txtSearchMessage.Size = new Size(233, 23);
            txtSearchMessage.TabIndex = 1;
            txtSearchMessage.TextChanged += FilterControl_Changed;
            // 
            // lblMessageFilter
            // 
            lblMessageFilter.AutoSize = true;
            lblMessageFilter.Location = new Point(14, 14);
            lblMessageFilter.Margin = new Padding(4, 0, 4, 0);
            lblMessageFilter.Name = "lblMessageFilter";
            lblMessageFilter.Size = new Size(41, 15);
            lblMessageFilter.TabIndex = 0;
            lblMessageFilter.Text = "Mesaj:";
            // 
            // SystemLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(967, 638);
            Controls.Add(dataGridViewLogs);
            Controls.Add(panelStatus);
            Controls.Add(panelButtons);
            Controls.Add(panelFilters);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SystemLogs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistem Genel Kayıtları";
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).EndInit();
            contextMenuStripLogs.ResumeLayout(false);
            panelButtons.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewLogs;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripLogs;
        private System.Windows.Forms.ToolStripMenuItem menuItemCopyCell;
        private System.Windows.Forms.ToolStripMenuItem menuItemCopyRow;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClearOldData;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Label lblMessageFilter;
        private System.Windows.Forms.TextBox txtSearchMessage;
        private System.Windows.Forms.Label lblLevelFilter;
        private System.Windows.Forms.ComboBox cmbLevelFilter;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Button btnFetchLogs;
        private System.Windows.Forms.Button btnClearFilters;
    }
}
