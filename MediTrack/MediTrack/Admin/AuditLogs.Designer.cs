namespace MediTrack.Admin
{
    partial class AuditLogs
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
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            cmbAction = new ComboBox();
            txtSearch = new TextBox();
            btnRefresh = new RoundedButton();
            dgvLogs = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblRecordCount = new Label();
            colDateTime = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            colComputer = new DataGridViewTextBoxColumn();
            titleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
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
            titleBar.TabIndex = 19;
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
            lblHeader.Size = new Size(175, 37);
            lblHeader.TabIndex = 20;
            lblHeader.Text = "AUDIT LOGS";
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
            btnExport.TabIndex = 24;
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
            btnBack.TabIndex = 25;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(28, 130);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(150, 25);
            dtpFrom.TabIndex = 26;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(194, 130);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(150, 25);
            dtpTo.TabIndex = 27;
            // 
            // cmbAction
            // 
            cmbAction.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAction.FlatStyle = FlatStyle.Flat;
            cmbAction.FormattingEnabled = true;
            cmbAction.Items.AddRange(new object[] { "All", "Login", "Failed Login", "Logout" });
            cmbAction.Location = new Point(360, 130);
            cmbAction.Name = "cmbAction";
            cmbAction.Size = new Size(170, 25);
            cmbAction.TabIndex = 28;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(546, 130);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(270, 25);
            txtSearch.TabIndex = 29;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.SteelBlue;
            btnRefresh.BorderColor = Color.Transparent;
            btnRefresh.BorderRadius = 10;
            btnRefresh.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(44, 62, 80);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 110, 155);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(988, 124);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 36);
            btnRefresh.TabIndex = 30;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // dgvLogs
            // 
            dgvLogs.AllowUserToAddRows = false;
            dgvLogs.AllowUserToDeleteRows = false;
            dgvLogs.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 247, 250);
            dgvLogs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLogs.BackgroundColor = Color.White;
            dgvLogs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLogs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLogs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLogs.ColumnHeadersHeight = 34;
            dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLogs.Columns.AddRange(new DataGridViewColumn[] { colDateTime, colUsername, colAction, colDetails, colComputer });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLogs.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLogs.EnableHeadersVisualStyles = false;
            dgvLogs.GridColor = Color.FromArgb(225, 228, 232);
            dgvLogs.Location = new Point(28, 200);
            dgvLogs.MultiSelect = false;
            dgvLogs.Name = "dgvLogs";
            dgvLogs.ReadOnly = true;
            dgvLogs.RowHeadersVisible = false;
            dgvLogs.RowTemplate.Height = 30;
            dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLogs.Size = new Size(1210, 400);
            dgvLogs.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(44, 62, 80);
            label1.Location = new Point(28, 108);
            label1.Name = "label1";
            label1.Size = new Size(38, 17);
            label1.TabIndex = 0;
            label1.Text = "From";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(194, 108);
            label2.Name = "label2";
            label2.Size = new Size(22, 17);
            label2.TabIndex = 32;
            label2.Text = "To";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(360, 108);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 33;
            label3.Text = "Action";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(546, 108);
            label4.Name = "label4";
            label4.Size = new Size(78, 17);
            label4.TabIndex = 34;
            label4.Text = "Search User";
            // 
            // lblRecordCount
            // 
            lblRecordCount.Anchor = AnchorStyles.Right;
            lblRecordCount.ForeColor = Color.FromArgb(44, 62, 80);
            lblRecordCount.Location = new Point(1160, 633);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(64, 17);
            lblRecordCount.TabIndex = 35;
            lblRecordCount.Text = "0 records";
            // 
            // colDateTime
            // 
            colDateTime.HeaderText = "Date & Time";
            colDateTime.Name = "colDateTime";
            colDateTime.ReadOnly = true;
            // 
            // colUsername
            // 
            colUsername.HeaderText = "Username";
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.HeaderText = "Action";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // colDetails
            // 
            colDetails.HeaderText = "Details";
            colDetails.Name = "colDetails";
            colDetails.ReadOnly = true;
            // 
            // colComputer
            // 
            colComputer.HeaderText = "Computer";
            colComputer.Name = "colComputer";
            colComputer.ReadOnly = true;
            // 
            // AuditLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1266, 684);
            Controls.Add(lblRecordCount);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvLogs);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearch);
            Controls.Add(cmbAction);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(lblHeader);
            Controls.Add(titleBar);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AuditLogs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AuditLogs";
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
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
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private ComboBox cmbAction;
        private TextBox txtSearch;
        private RoundedButton btnRefresh;
        private DataGridView dgvLogs;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblRecordCount;
        private DataGridViewTextBoxColumn colDateTime;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colDetails;
        private DataGridViewTextBoxColumn colComputer;
    }
}