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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            titleBar = new Panel();
            lblAdminName = new Label();
            closeButton = new Button();
            titleLabel = new Label();
            lblHeader = new Label();
            btnExport = new RoundedButton();
            btnBack = new RoundedButton();
            lblRecordCount = new Label();
            cmbReportType = new ComboBox();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            cmbPeriod = new ComboBox();
            btnGenerate = new RoundedButton();
            dgvReport = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            titleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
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
            btnBack.Click += btnBack_Click;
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
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.DropDownWidth = 121;
            cmbReportType.FlatStyle = FlatStyle.Flat;
            cmbReportType.FormattingEnabled = true;
            cmbReportType.IntegralHeight = false;
            cmbReportType.Items.AddRange(new object[] { "Daily Appointments", "Patient Visits" });
            cmbReportType.Location = new Point(28, 130);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(220, 25);
            cmbReportType.TabIndex = 27;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(264, 130);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(150, 25);
            dtpFrom.TabIndex = 28;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(430, 130);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(150, 25);
            dtpTo.TabIndex = 29;
            // 
            // cmbPeriod
            // 
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.DropDownWidth = 121;
            cmbPeriod.FlatStyle = FlatStyle.Flat;
            cmbPeriod.FormattingEnabled = true;
            cmbPeriod.IntegralHeight = false;
            cmbPeriod.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly" });
            cmbPeriod.Location = new Point(596, 130);
            cmbPeriod.Name = "cmbPeriod";
            cmbPeriod.Size = new Size(150, 25);
            cmbPeriod.TabIndex = 30;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.SteelBlue;
            btnGenerate.BorderColor = Color.Transparent;
            btnGenerate.BorderRadius = 10;
            btnGenerate.BorderSize = 0;
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatAppearance.MouseDownBackColor = Color.FromArgb(44, 62, 80);
            btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 110, 155);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(988, 124);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(118, 36);
            btnGenerate.TabIndex = 31;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = false;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 247, 250);
            dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvReport.ColumnHeadersHeight = 34;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvReport.DefaultCellStyle = dataGridViewCellStyle3;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.GridColor = Color.FromArgb(225, 228, 232);
            dgvReport.Location = new Point(28, 200);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowTemplate.Height = 30;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1210, 400);
            dgvReport.TabIndex = 32;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(44, 62, 80);
            label1.Location = new Point(264, 108);
            label1.Name = "label1";
            label1.Size = new Size(38, 17);
            label1.TabIndex = 33;
            label1.Text = "From";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(28, 108);
            label2.Name = "label2";
            label2.Size = new Size(77, 17);
            label2.TabIndex = 34;
            label2.Text = "Report type";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(430, 108);
            label3.Name = "label3";
            label3.Size = new Size(22, 17);
            label3.TabIndex = 35;
            label3.Text = "To";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(596, 108);
            label4.Name = "label4";
            label4.Size = new Size(63, 17);
            label4.TabIndex = 36;
            label4.Text = "Group by";
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1266, 684);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvReport);
            Controls.Add(btnGenerate);
            Controls.Add(cmbPeriod);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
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
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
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
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private ComboBox cmbPeriod;
        private RoundedButton btnGenerate;
        private DataGridView dgvReport;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}