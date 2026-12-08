namespace MediTrack.Doctor
{
    partial class DoctorDiagnosis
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            titleBar = new Panel();
            btnClose = new Button();
            infoCloseButton = new Button();
            closeButton = new Button();
            titleLabel = new Label();
            label1 = new Label();
            txtFirstName = new CustomControls.CustomTextBox();
            txtLastName = new CustomControls.CustomTextBox();
            dtpDateOfBirth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            dtpDateOfService = new Guna.UI2.WinForms.Guna2DateTimePicker();
            label4 = new Label();
            txtDiagnosis = new CustomControls.CustomTextBox();
            label5 = new Label();
            txtAdditionalNotes = new CustomControls.CustomTextBox();
            btnSave = new RoundedButton();
            titleBar.SuspendLayout();
            SuspendLayout();
            // 
            // titleBar
            // 
            titleBar.BackColor = Color.FromArgb(44, 62, 80);
            titleBar.Controls.Add(btnClose);
            titleBar.Controls.Add(infoCloseButton);
            titleBar.Controls.Add(closeButton);
            titleBar.Controls.Add(titleLabel);
            titleBar.Dock = DockStyle.Top;
            titleBar.Location = new Point(0, 0);
            titleBar.Name = "titleBar";
            titleBar.Size = new Size(875, 43);
            titleBar.TabIndex = 19;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(44, 62, 80);
            btnClose.BackgroundImageLayout = ImageLayout.None;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 76, 60);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(834, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(41, 43);
            btnClose.TabIndex = 19;
            btnClose.Text = " X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // infoCloseButton
            // 
            infoCloseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            infoCloseButton.BackColor = Color.FromArgb(44, 62, 80);
            infoCloseButton.BackgroundImageLayout = ImageLayout.None;
            infoCloseButton.Cursor = Cursors.Hand;
            infoCloseButton.FlatAppearance.BorderSize = 0;
            infoCloseButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 76, 60);
            infoCloseButton.FlatStyle = FlatStyle.Flat;
            infoCloseButton.ForeColor = Color.White;
            infoCloseButton.Location = new Point(1898, 0);
            infoCloseButton.Name = "infoCloseButton";
            infoCloseButton.Size = new Size(41, 43);
            infoCloseButton.TabIndex = 18;
            infoCloseButton.Text = " X";
            infoCloseButton.UseVisualStyleBackColor = false;
            // 
            // closeButton
            // 
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.BackColor = Color.FromArgb(44, 62, 80);
            closeButton.BackgroundImageLayout = ImageLayout.None;
            closeButton.Cursor = Cursors.Hand;
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 76, 60);
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.ForeColor = Color.White;
            closeButton.Location = new Point(2968, 0);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(41, 43);
            closeButton.TabIndex = 17;
            closeButton.Text = " X";
            closeButton.UseVisualStyleBackColor = false;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(25, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(141, 21);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Doctor Diagnosis";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 64);
            label1.Name = "label1";
            label1.Size = new Size(132, 21);
            label1.TabIndex = 20;
            label1.Text = "Patient's Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.BorderColor = SystemColors.ButtonFace;
            txtFirstName.BorderFocusColor = Color.FromArgb(30, 45, 61);
            txtFirstName.BorderRadius = 8;
            txtFirstName.BorderThickness = 2;
            txtFirstName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFirstName.ForeColor = Color.Black;
            txtFirstName.InnerBackColor = SystemColors.InactiveCaption;
            txtFirstName.InnerForeColor = Color.Black;
            txtFirstName.IsPasswordField = false;
            txtFirstName.Location = new Point(25, 88);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PasswordChar = '\0';
            txtFirstName.PlaceholderColor = Color.Black;
            txtFirstName.PlaceholderText = "First Name";
            txtFirstName.Size = new Size(392, 39);
            txtFirstName.TabIndex = 30;
            txtFirstName.Text = "FirstName";
            // 
            // txtLastName
            // 
            txtLastName.BorderColor = SystemColors.ButtonFace;
            txtLastName.BorderFocusColor = Color.FromArgb(30, 45, 61);
            txtLastName.BorderRadius = 8;
            txtLastName.BorderThickness = 2;
            txtLastName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtLastName.ForeColor = Color.Black;
            txtLastName.InnerBackColor = SystemColors.InactiveCaption;
            txtLastName.InnerForeColor = Color.Black;
            txtLastName.IsPasswordField = false;
            txtLastName.Location = new Point(437, 88);
            txtLastName.Name = "txtLastName";
            txtLastName.PasswordChar = '\0';
            txtLastName.PlaceholderColor = Color.Black;
            txtLastName.PlaceholderText = "";
            txtLastName.Size = new Size(392, 39);
            txtLastName.TabIndex = 31;
            txtLastName.Text = "Last Name";
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Checked = true;
            dtpDateOfBirth.CustomizableEdges = customizableEdges5;
            dtpDateOfBirth.FillColor = SystemColors.InactiveCaption;
            dtpDateOfBirth.Font = new Font("Segoe UI", 9F);
            dtpDateOfBirth.Format = DateTimePickerFormat.Long;
            dtpDateOfBirth.Location = new Point(25, 161);
            dtpDateOfBirth.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpDateOfBirth.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.ShadowDecoration.CustomizableEdges = customizableEdges6;
            dtpDateOfBirth.Size = new Size(392, 36);
            dtpDateOfBirth.TabIndex = 58;
            dtpDateOfBirth.Value = new DateTime(2026, 5, 12, 18, 57, 31, 485);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 137);
            label2.Name = "label2";
            label2.Size = new Size(181, 21);
            label2.TabIndex = 59;
            label2.Text = "Patient's Date of Birth:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(437, 137);
            label3.Name = "label3";
            label3.Size = new Size(133, 21);
            label3.TabIndex = 60;
            label3.Text = "Date of Service:";
            // 
            // dtpDateOfService
            // 
            dtpDateOfService.Checked = true;
            dtpDateOfService.CustomizableEdges = customizableEdges7;
            dtpDateOfService.FillColor = SystemColors.InactiveCaption;
            dtpDateOfService.Font = new Font("Segoe UI", 9F);
            dtpDateOfService.Format = DateTimePickerFormat.Long;
            dtpDateOfService.Location = new Point(437, 161);
            dtpDateOfService.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpDateOfService.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpDateOfService.Name = "dtpDateOfService";
            dtpDateOfService.ShadowDecoration.CustomizableEdges = customizableEdges8;
            dtpDateOfService.Size = new Size(392, 36);
            dtpDateOfService.TabIndex = 61;
            dtpDateOfService.Value = new DateTime(2026, 5, 12, 18, 57, 31, 485);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(25, 216);
            label4.Name = "label4";
            label4.Size = new Size(86, 21);
            label4.TabIndex = 62;
            label4.Text = "Diagnosis:";
            // 
            // txtDiagnosis
            // 
            txtDiagnosis.BorderColor = SystemColors.ButtonFace;
            txtDiagnosis.BorderFocusColor = Color.FromArgb(30, 45, 61);
            txtDiagnosis.BorderRadius = 8;
            txtDiagnosis.BorderThickness = 2;
            txtDiagnosis.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDiagnosis.ForeColor = Color.Black;
            txtDiagnosis.InnerBackColor = SystemColors.InactiveCaption;
            txtDiagnosis.InnerForeColor = Color.Black;
            txtDiagnosis.IsPasswordField = false;
            txtDiagnosis.Location = new Point(25, 240);
            txtDiagnosis.Name = "txtDiagnosis";
            txtDiagnosis.PasswordChar = '\0';
            txtDiagnosis.PlaceholderColor = Color.Black;
            txtDiagnosis.PlaceholderText = "";
            txtDiagnosis.Size = new Size(804, 96);
            txtDiagnosis.TabIndex = 63;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(25, 348);
            label5.Name = "label5";
            label5.Size = new Size(145, 21);
            label5.TabIndex = 64;
            label5.Text = "Additional Notes:";
            // 
            // txtAdditionalNotes
            // 
            txtAdditionalNotes.BorderColor = SystemColors.ButtonFace;
            txtAdditionalNotes.BorderFocusColor = Color.FromArgb(30, 45, 61);
            txtAdditionalNotes.BorderRadius = 8;
            txtAdditionalNotes.BorderThickness = 2;
            txtAdditionalNotes.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAdditionalNotes.ForeColor = Color.Black;
            txtAdditionalNotes.InnerBackColor = SystemColors.InactiveCaption;
            txtAdditionalNotes.InnerForeColor = Color.Black;
            txtAdditionalNotes.IsPasswordField = false;
            txtAdditionalNotes.Location = new Point(25, 372);
            txtAdditionalNotes.Name = "txtAdditionalNotes";
            txtAdditionalNotes.PasswordChar = '\0';
            txtAdditionalNotes.PlaceholderColor = Color.Black;
            txtAdditionalNotes.PlaceholderText = "";
            txtAdditionalNotes.Size = new Size(804, 96);
            txtAdditionalNotes.TabIndex = 65;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SteelBlue;
            btnSave.BorderColor = Color.Transparent;
            btnSave.BorderRadius = 10;
            btnSave.BorderSize = 0;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Microsoft Sans Serif", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(351, 474);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(156, 40);
            btnSave.TabIndex = 66;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // DoctorDiagnosis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(875, 524);
            Controls.Add(btnSave);
            Controls.Add(txtAdditionalNotes);
            Controls.Add(label5);
            Controls.Add(txtDiagnosis);
            Controls.Add(label4);
            Controls.Add(dtpDateOfService);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dtpDateOfBirth);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label1);
            Controls.Add(titleBar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DoctorDiagnosis";
            Text = "DoctorDiagnosis";
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel titleBar;
        private Button infoCloseButton;
        private Button closeButton;
        private Label titleLabel;
        private Button btnClose;
        private Label label1;
        private CustomControls.CustomTextBox txtFirstName;
        private CustomControls.CustomTextBox txtLastName;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDateOfBirth;
        private Label label2;
        private Label label3;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDateOfService;
        private Label label4;
        private CustomControls.CustomTextBox txtDiagnosis;
        private Label label5;
        private CustomControls.CustomTextBox txtAdditionalNotes;
        private RoundedButton btnSave;
    }
}