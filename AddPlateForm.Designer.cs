namespace WinForms_RTSP_Player
{
    partial class AddPlateForm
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
            lblPlate     = new Label();
            txtPlate     = new TextBox();
            lblOwner     = new Label();
            txtOwner     = new TextBox();
            lblType      = new Label();
            cmbType      = new ComboBox();
            lblPhone     = new Label();
            txtPhone     = new TextBox();
            lblAptName   = new Label();
            txtAptName   = new TextBox();
            lblAptNumber = new Label();
            txtAptNumber = new TextBox();
            lblStatus    = new Label();
            rbActive     = new RadioButton();
            rbPassive    = new RadioButton();
            btnSave      = new Button();
            btnCancel    = new Button();
            panelContent = new Panel();
            panelContent.SuspendLayout();
            SuspendLayout();

            // ── panelContent ────────────────────────────────────────────────────
            panelContent.BackColor = Color.White;
            panelContent.Controls.Add(btnSave);
            panelContent.Controls.Add(btnCancel);
            panelContent.Controls.Add(rbPassive);
            panelContent.Controls.Add(rbActive);
            panelContent.Controls.Add(lblStatus);
            panelContent.Controls.Add(txtAptNumber);
            panelContent.Controls.Add(lblAptNumber);
            panelContent.Controls.Add(txtAptName);
            panelContent.Controls.Add(lblAptName);
            panelContent.Controls.Add(txtPhone);
            panelContent.Controls.Add(lblPhone);
            panelContent.Controls.Add(cmbType);
            panelContent.Controls.Add(lblType);
            panelContent.Controls.Add(txtOwner);
            panelContent.Controls.Add(lblOwner);
            panelContent.Controls.Add(txtPlate);
            panelContent.Controls.Add(lblPlate);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 0);
            panelContent.Margin = new Padding(4, 3, 4, 3);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(23, 23, 23, 23);
            panelContent.Size = new Size(467, 640);
            panelContent.TabIndex = 0;

            // ── lblPlate ────────────────────────────────────────────────────────
            lblPlate.AutoSize = true;
            lblPlate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPlate.Location = new Point(23, 25);
            lblPlate.Margin = new Padding(4, 0, 4, 0);
            lblPlate.Name = "lblPlate";
            lblPlate.Size = new Size(75, 19);
            lblPlate.TabIndex = 0;
            lblPlate.Text = "Plaka *";

            // ── txtPlate ────────────────────────────────────────────────────────
            txtPlate.Font = new Font("Segoe UI", 10F);
            txtPlate.Location = new Point(28, 50);
            txtPlate.Margin = new Padding(4, 3, 4, 3);
            txtPlate.Name = "txtPlate";
            txtPlate.Size = new Size(410, 25);
            txtPlate.TabIndex = 1;

            // ── lblOwner ────────────────────────────────────────────────────────
            lblOwner.AutoSize = true;
            lblOwner.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOwner.Location = new Point(23, 95);
            lblOwner.Margin = new Padding(4, 0, 4, 0);
            lblOwner.Name = "lblOwner";
            lblOwner.Size = new Size(105, 19);
            lblOwner.TabIndex = 2;
            lblOwner.Text = "Ad Soyad *";

            // ── txtOwner ────────────────────────────────────────────────────────
            txtOwner.Font = new Font("Segoe UI", 10F);
            txtOwner.Location = new Point(28, 120);
            txtOwner.Margin = new Padding(4, 3, 4, 3);
            txtOwner.Name = "txtOwner";
            txtOwner.Size = new Size(410, 25);
            txtOwner.TabIndex = 2;

            // ── lblType ─────────────────────────────────────────────────────────
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblType.Location = new Point(23, 165);
            lblType.Margin = new Padding(4, 0, 4, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(89, 19);
            lblType.TabIndex = 4;
            lblType.Text = "Araç Tipi *";

            // ── cmbType ─────────────────────────────────────────────────────────
            cmbType.Font = new Font("Segoe UI", 10F);
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "Binek Araç", "Motosiklet", "Dolmuş/Panelvan", "Minibüs/Otobüs", "Kamyon/Tır", "Kamu Aracı", "Ticari Araç" });
            cmbType.Location = new Point(28, 190);
            cmbType.Margin = new Padding(4, 3, 4, 3);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(410, 25);
            cmbType.TabIndex = 3;
            cmbType.Text = "Binek Araç";

            // ── lblPhone ────────────────────────────────────────────────────────
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhone.Location = new Point(23, 235);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(145, 19);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Telefon Numarası";

            // ── txtPhone ────────────────────────────────────────────────────────
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(28, 260);
            txtPhone.Margin = new Padding(4, 3, 4, 3);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(410, 25);
            txtPhone.TabIndex = 4;

            // ── lblAptName ──────────────────────────────────────────────────────
            lblAptName.AutoSize = true;
            lblAptName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAptName.Location = new Point(23, 305);
            lblAptName.Margin = new Padding(4, 0, 4, 0);
            lblAptName.Name = "lblAptName";
            lblAptName.Size = new Size(60, 19);
            lblAptName.TabIndex = 6;
            lblAptName.Text = "Blok *";

            // ── txtAptName ──────────────────────────────────────────────────────
            txtAptName.Font = new Font("Segoe UI", 10F);
            txtAptName.Location = new Point(28, 330);
            txtAptName.Margin = new Padding(4, 3, 4, 3);
            txtAptName.Name = "txtAptName";
            txtAptName.Size = new Size(410, 25);
            txtAptName.TabIndex = 5;

            // ── lblAptNumber ────────────────────────────────────────────────────
            lblAptNumber.AutoSize = true;
            lblAptNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAptNumber.Location = new Point(23, 375);
            lblAptNumber.Margin = new Padding(4, 0, 4, 0);
            lblAptNumber.Name = "lblAptNumber";
            lblAptNumber.Size = new Size(90, 19);
            lblAptNumber.TabIndex = 7;
            lblAptNumber.Text = "Daire No *";

            // ── txtAptNumber ────────────────────────────────────────────────────
            txtAptNumber.Font = new Font("Segoe UI", 10F);
            txtAptNumber.Location = new Point(28, 400);
            txtAptNumber.Margin = new Padding(4, 3, 4, 3);
            txtAptNumber.Name = "txtAptNumber";
            txtAptNumber.Size = new Size(410, 25);
            txtAptNumber.TabIndex = 6;

            // ── lblStatus ───────────────────────────────────────────────────────
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(23, 445);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(54, 19);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Durum";

            // ── rbActive ────────────────────────────────────────────────────────
            rbActive.AutoSize = true;
            rbActive.Checked = true;
            rbActive.Font = new Font("Segoe UI", 10F);
            rbActive.Location = new Point(28, 470);
            rbActive.Name = "rbActive";
            rbActive.Size = new Size(55, 23);
            rbActive.TabIndex = 7;
            rbActive.TabStop = true;
            rbActive.Text = "Aktif";
            rbActive.UseVisualStyleBackColor = true;

            // ── rbPassive ───────────────────────────────────────────────────────
            rbPassive.AutoSize = true;
            rbPassive.Font = new Font("Segoe UI", 10F);
            rbPassive.Location = new Point(100, 470);
            rbPassive.Name = "rbPassive";
            rbPassive.Size = new Size(125, 23);
            rbPassive.TabIndex = 8;
            rbPassive.Text = "Pasif (Silinmiş)";
            rbPassive.UseVisualStyleBackColor = true;

            // ── btnSave ─────────────────────────────────────────────────────────
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(233, 525);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(205, 52);
            btnSave.TabIndex = 9;
            btnSave.Text = "Kaydı Ekle";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // ── btnCancel ───────────────────────────────────────────────────────
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(28, 525);
            btnCancel.Margin = new Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(175, 52);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "İptal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // ── AddPlateForm ────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 640);
            Controls.Add(panelContent);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddPlateForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni Araç Ekle";
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.TextBox txtOwner;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAptName;
        private System.Windows.Forms.TextBox txtAptName;
        private System.Windows.Forms.Label lblAptNumber;
        private System.Windows.Forms.TextBox txtAptNumber;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.RadioButton rbActive;
        private System.Windows.Forms.RadioButton rbPassive;
    }
}
