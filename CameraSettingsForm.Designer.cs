namespace WinForms_RTSP_Player
{
    partial class CameraSettingsForm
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

        private void InitializeComponent()
        {
            this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnResetMotion = new System.Windows.Forms.Button();
            this.btnResetYolo = new System.Windows.Forms.Button();
            this.lblHelp = new System.Windows.Forms.Label();
            
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxPreview
            // 
            this.pictureBoxPreview.BackColor = System.Drawing.Color.Black;
            this.pictureBoxPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxPreview.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxPreview.Name = "pictureBoxPreview";
            this.pictureBoxPreview.Size = new System.Drawing.Size(950, 680);
            this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPreview.TabIndex = 0;
            this.pictureBoxPreview.TabStop = false;
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panelControls.Controls.Add(this.lblHelp);
            this.panelControls.Controls.Add(this.btnResetYolo);
            this.panelControls.Controls.Add(this.btnResetMotion);
            this.panelControls.Controls.Add(this.btnSave);
            this.panelControls.Controls.Add(this.lblTitle);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelControls.Location = new System.Drawing.Point(950, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(300, 680);
            this.panelControls.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 610);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(260, 50);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Ayarları Kaydet";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(236, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Algılama Alanları";
            // 
            // btnResetMotion
            // 
            this.btnResetMotion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnResetMotion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetMotion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnResetMotion.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnResetMotion.Location = new System.Drawing.Point(20, 80);
            this.btnResetMotion.Name = "btnResetMotion";
            this.btnResetMotion.Size = new System.Drawing.Size(260, 40);
            this.btnResetMotion.TabIndex = 4;
            this.btnResetMotion.Text = "Hareket Alanını Sıfırla";
            this.btnResetMotion.UseVisualStyleBackColor = false;
            this.btnResetMotion.Click += new System.EventHandler(this.btnResetMotion_Click);
            // 
            // btnResetYolo
            // 
            this.btnResetYolo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnResetYolo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetYolo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnResetYolo.ForeColor = System.Drawing.Color.Gold;
            this.btnResetYolo.Location = new System.Drawing.Point(20, 140);
            this.btnResetYolo.Name = "btnResetYolo";
            this.btnResetYolo.Size = new System.Drawing.Size(260, 40);
            this.btnResetYolo.TabIndex = 5;
            this.btnResetYolo.Text = "Plaka Tespit Alanını Sıfırla";
            this.btnResetYolo.UseVisualStyleBackColor = false;
            this.btnResetYolo.Click += new System.EventHandler(this.btnResetYolo_Click);
            // 
            // lblHelp
            // 
            this.lblHelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHelp.ForeColor = System.Drawing.Color.Silver;
            this.lblHelp.Location = new System.Drawing.Point(20, 200);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(260, 300);
            this.lblHelp.TabIndex = 6;
            this.lblHelp.Text = "Kamera görüntüsü üzerindeki noktalari Mouse ile sürükleyerek ayarlayabilirsiniz.\r\n\r\n" +
                "Mavi Alan: Hareket Algılama\r\nSarı Alan: Plaka Okuma\r\n\r\nNoktaları sürüklerken 'SHIFT' tuşuna " +
                "basılı tutarak daha hassas ayar yapabilirsiniz.";
            // 
            // CameraSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1250, 680);
            this.Controls.Add(this.pictureBoxPreview);
            this.Controls.Add(this.panelControls);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CameraSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kamera Ayarları";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CameraSettingsForm_FormClosing);
            this.Load += new System.EventHandler(this.CameraSettingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnResetMotion;
        private System.Windows.Forms.Button btnResetYolo;
        private System.Windows.Forms.Label lblHelp;
    }
}
