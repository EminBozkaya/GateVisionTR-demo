using System;

namespace WinForms_RTSP_Player
{
    partial class TestForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelImage = new Panel();
            pictureBox1 = new PictureBox();
            panelControls = new Panel();
            lblPlate = new Label();
            btnNext = new Button();
            btnPrevious = new Button();
            btnSelectFolder = new Button();
            lblTitle = new Label();
            panelImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelControls.SuspendLayout();
            SuspendLayout();
            // 
            // panelImage
            // 
            panelImage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelImage.BackColor = Color.FromArgb(45, 45, 48);
            panelImage.Controls.Add(pictureBox1);
            panelImage.Location = new Point(18, 69);
            panelImage.Margin = new Padding(4, 3, 4, 3);
            panelImage.Name = "panelImage";
            panelImage.Size = new Size(1035, 424);
            panelImage.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(30, 30, 30);
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1035, 424);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panelControls
            // 
            panelControls.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelControls.BackColor = Color.FromArgb(45, 45, 48);
            panelControls.Controls.Add(lblPlate);
            panelControls.Controls.Add(btnNext);
            panelControls.Controls.Add(btnPrevious);
            panelControls.Controls.Add(btnSelectFolder);
            panelControls.Location = new Point(18, 643);
            panelControls.Margin = new Padding(4, 3, 4, 3);
            panelControls.Name = "panelControls";
            panelControls.Size = new Size(1035, 69);
            panelControls.TabIndex = 1;
            // 
            // lblPlate
            // 
            lblPlate.AutoSize = true;
            lblPlate.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblPlate.ForeColor = Color.White;
            lblPlate.Location = new Point(420, 21);
            lblPlate.Margin = new Padding(4, 0, 4, 0);
            lblPlate.Name = "lblPlate";
            lblPlate.Size = new Size(209, 25);
            lblPlate.TabIndex = 2;
            lblPlate.Text = "Tespit Edilen Plaka: ---";
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(0, 150, 136);
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(292, 17);
            btnNext.Margin = new Padding(4, 3, 4, 3);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(105, 35);
            btnNext.TabIndex = 1;
            btnNext.Text = "Sonraki ▶";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.BackColor = Color.FromArgb(0, 150, 136);
            btnPrevious.FlatAppearance.BorderSize = 0;
            btnPrevious.FlatStyle = FlatStyle.Flat;
            btnPrevious.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnPrevious.ForeColor = Color.White;
            btnPrevious.Location = new Point(175, 17);
            btnPrevious.Margin = new Padding(4, 3, 4, 3);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(105, 35);
            btnPrevious.TabIndex = 1;
            btnPrevious.Text = "◀ Önceki";
            btnPrevious.UseVisualStyleBackColor = false;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnSelectFolder
            // 
            btnSelectFolder.BackColor = Color.FromArgb(0, 122, 204);
            btnSelectFolder.FlatAppearance.BorderSize = 0;
            btnSelectFolder.FlatStyle = FlatStyle.Flat;
            btnSelectFolder.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSelectFolder.ForeColor = Color.White;
            btnSelectFolder.Location = new Point(18, 17);
            btnSelectFolder.Margin = new Padding(4, 3, 4, 3);
            btnSelectFolder.Name = "btnSelectFolder";
            btnSelectFolder.Size = new Size(140, 35);
            btnSelectFolder.TabIndex = 1;
            btnSelectFolder.Text = "📁 Klasör Seç";
            btnSelectFolder.UseVisualStyleBackColor = false;
            btnSelectFolder.Click += btnSelectFolder_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.FromArgb(0, 122, 204);
            lblTitle.Location = new Point(23, 23);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 30);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "\U0001f9ea Plaka Test Formu";
            // 
            // TestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1070, 724);
            Controls.Add(lblTitle);
            Controls.Add(panelControls);
            Controls.Add(panelImage);
            ForeColor = Color.White;
            Margin = new Padding(4, 3, 4, 3);
            Name = "TestForm";
            Text = "Plaka Tanıma Test Modülü";
            FormClosing += TestForm_FormClosing;
            panelImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelControls.ResumeLayout(false);
            panelControls.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.Label lblTitle;
    }
}