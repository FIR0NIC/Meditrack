namespace MediTrack.Admin
{
    partial class Reports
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
            titleBar = new Panel();
            lblAdminName = new Label();
            closeButton = new Button();
            titleLabel = new Label();
            lblHeader = new Label();
            btnExport = new RoundedButton();
            btnBack = new RoundedButton();
            lblRecordCount = new Label();
            cmbReportType = new ComboBox();
            titleBar.SuspendLayout();
            SuspendLayout();
            // 
            // titleBar
            // 
            titleBar.BackColor = Color.FromArgb(44, 62, 80);
            titleBar.Controls.Add(lblAdminName);
            titleBar.Controls.Add(closeButton);
            titleBar.Controls.Add(titleLabel);
            titleBar.Dock = DockStyle.Top;
            titleBar.Location = new Point(0, 0);
            titleBar.Name = "titleBar";
            titleBar.Size = new Size(1266, 54);
            titleBar.TabIndex = 18;
            // 
            // lblAdminName
            // 
            lblAdminName.AutoSize = true;
            lblAdminName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdminName.ForeColor = Color.White;
            lblAdminName.Location = new Point(1012, 14);
            lblAdminName.Name = "lblAdminName";
            lblAdminName.Size = new Size(152, 20);
            lblAdminName.TabIndex = 21;
            lblAdminName.Text = "adminName | Admin";
            // 
            // closeButton
            // 
            closeButton.BackColor = Color.FromArgb(44, 62, 80);
            closeButton.BackgroundImageLayout = ImageLayout.None;
            closeButton.Cursor = Cursors.Hand;
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 76, 60);
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.ForeColor = Color.White;
            closeButton.Location = new Point(1216, 0);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(48, 54);
            closeButton.TabIndex = 17;
            closeButton.Text = " X";
            closeButton.UseVisualStyleBackColor = false;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(12, 14);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(148, 21);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "MediTrack System";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.ForeColor = Color.FromArgb(44, 62, 80);
            lblHeader.Location = new Point(28, 62);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(134, 37);
            lblHeader.TabIndex = 19;
            lblHeader.Text = "REPORTS";
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.SteelBlue;
            btnExport.BorderColor = Color.Transparent;
            btnExport.BorderRadius = 10;
            btnExport.BorderSize = 0;
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatAppearance.MouseDownBackColor = Color.FromArgb(44, 62, 80);
            btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 110, 155);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(1120, 124);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(118, 36);
            btnExport.TabIndex = 23;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.SteelBlue;
            btnBack.BorderColor = Color.Transparent;
            btnBack.BorderRadius = 10;
            btnBack.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(44, 62, 80);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 110, 155);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(28, 625);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(86, 35);
            btnBack.TabIndex = 24;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // lblRecordCount
            // 
            lblRecordCount.Anchor = AnchorStyles.Right;
            lblRecordCount.ForeColor = Color.FromArgb(44, 62, 80);
            lblRecordCount.Location = new Point(1160, 633);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(64, 17);
            lblRecordCount.TabIndex = 26;
            lblRecordCount.Text = "0 records";
            // 
            // cmbReportType
            // 
            cmbReportType.DropDownWidth = 121;
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "" });
            cmbReportType.Location = new Point(28, 130);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(220, 25);
            cmbReportType.TabIndex = 27;
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1266, 684);
            Controls.Add(cmbReportType);
            Controls.Add(lblRecordCount);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(lblHeader);
            Controls.Add(titleBar);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Reports";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports";
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel titleBar;
        private Label lblAdminName;
        private Button closeButton;
        private Label titleLabel;
        private Label lblHeader;
        private RoundedButton btnExport;
        private RoundedButton btnBack;
        private Label lblRecordCount;
        private ComboBox cmbReportType;
    }
}