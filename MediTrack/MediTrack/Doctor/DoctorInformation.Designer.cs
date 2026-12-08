namespace MediTrack
{
    partial class DoctorInformation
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            titleBar = new Panel();
            infoCloseButton = new Button();
            closeButton = new Button();
            titleLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtDoctorName = new CustomControls.CustomTextBox();
            txtContactNo = new CustomControls.CustomTextBox();
            txtEmail = new CustomControls.CustomTextBox();
            btnSaveAndReturn = new RoundedButton();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            ddbSpecialization = new Guna.UI2.WinForms.Guna2ComboBox();
            titleBar.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // titleBar
            // 
            titleBar.BackColor = Color.FromArgb(44, 62, 80);
            titleBar.Controls.Add(infoCloseButton);
            titleBar.Controls.Add(closeButton);
            titleBar.Controls.Add(titleLabel);
            titleBar.Dock = DockStyle.Top;
            titleBar.Location = new Point(0, 0);
            titleBar.Name = "titleBar";
            titleBar.Size = new Size(1267, 43);
            titleBar.TabIndex = 18;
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
            infoCloseButton.Location = new Point(1223, 0);
            infoCloseButton.Name = "infoCloseButton";
            infoCloseButton.Size = new Size(41, 43);
            infoCloseButton.TabIndex = 18;
            infoCloseButton.Text = " X";
            infoCloseButton.UseVisualStyleBackColor = false;
            infoCloseButton.Click += infoCloseButton_Click_1;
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
            closeButton.Location = new Point(2293, 0);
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
            titleLabel.Size = new Size(169, 21);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Doctor's Information";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(45, 30);
            label1.Name = "label1";
            label1.Size = new Size(62, 21);
            label1.TabIndex = 19;
            label1.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(45, 96);
            label2.Name = "label2";
            label2.Size = new Size(121, 21);
            label2.TabIndex = 20;
            label2.Text = "Specialization:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(45, 195);
            label3.Name = "label3";
            label3.Size = new Size(112, 21);
            label3.TabIndex = 21;
            label3.Text = "Contact No.:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(364, 195);
            label4.Name = "label4";
            label4.Size = new Size(60, 21);
            label4.TabIndex = 22;
            label4.Text = "E-Mail:";
            // 
            // txtDoctorName
            // 
            txtDoctorName.BorderColor = SystemColors.ButtonFace;
            txtDoctorName.BorderFocusColor = Color.FromArgb(30, 45, 61);
            txtDoctorName.BorderRadius = 8;
            txtDoctorName.BorderThickness = 2;
            txtDoctorName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDoctorName.ForeColor = Color.Black;
            txtDoctorName.InnerBackColor = SystemColors.InactiveCaption;
            txtDoctorName.InnerForeColor = Color.Black;
            txtDoctorName.IsPasswordField = false;
            txtDoctorName.Location = new Point(45, 54);
            txtDoctorName.Name = "txtDoctorName";
            txtDoctorName.PasswordChar = '\0';
            txtDoctorName.PlaceholderColor = Color.Black;
            txtDoctorName.PlaceholderText = "";
            txtDoctorName.Size = new Size(586, 39);
            txtDoctorName.TabIndex = 29;
            // 
            // txtContactNo
            // 
            txtContactNo.BorderColor = SystemColors.ButtonFace;
            txtContactNo.BorderFocusColor = Color.FromArgb(30, 45, 61);
            txtContactNo.BorderRadius = 8;
            txtContactNo.BorderThickness = 2;
            txtContactNo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtContactNo.ForeColor = Color.Black;
            txtContactNo.InnerBackColor = SystemColors.InactiveCaption;
            txtContactNo.InnerForeColor = Color.Black;
            txtContactNo.IsPasswordField = false;
            txtContactNo.Location = new Point(45, 219);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.PasswordChar = '\0';
            txtContactNo.PlaceholderColor = Color.Black;
            txtContactNo.PlaceholderText = "";
            txtContactNo.Size = new Size(267, 39);
            txtContactNo.TabIndex = 30;
            txtContactNo.TextChanged += txtContactNo_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.BorderColor = SystemColors.ButtonFace;
            txtEmail.BorderFocusColor = Color.FromArgb(30, 45, 61);
            txtEmail.BorderRadius = 8;
            txtEmail.BorderThickness = 2;
            txtEmail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.Black;
            txtEmail.InnerBackColor = SystemColors.InactiveCaption;
            txtEmail.InnerForeColor = Color.Black;
            txtEmail.IsPasswordField = false;
            txtEmail.Location = new Point(364, 219);
            txtEmail.Name = "txtEmail";
            txtEmail.PasswordChar = '\0';
            txtEmail.PlaceholderColor = Color.Black;
            txtEmail.PlaceholderText = "";
            txtEmail.Size = new Size(267, 39);
            txtEmail.TabIndex = 32;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // btnSaveAndReturn
            // 
            btnSaveAndReturn.BackColor = Color.SteelBlue;
            btnSaveAndReturn.BorderColor = Color.Transparent;
            btnSaveAndReturn.BorderRadius = 10;
            btnSaveAndReturn.BorderSize = 0;
            btnSaveAndReturn.FlatAppearance.BorderSize = 0;
            btnSaveAndReturn.FlatStyle = FlatStyle.Flat;
            btnSaveAndReturn.Font = new Font("Microsoft Sans Serif", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveAndReturn.ForeColor = Color.White;
            btnSaveAndReturn.Location = new Point(475, 309);
            btnSaveAndReturn.Name = "btnSaveAndReturn";
            btnSaveAndReturn.Size = new Size(156, 40);
            btnSaveAndReturn.TabIndex = 33;
            btnSaveAndReturn.Text = "Save and Return";
            btnSaveAndReturn.UseVisualStyleBackColor = false;
            btnSaveAndReturn.Click += btnSaveAndReturn_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ddbSpecialization);
            groupBox1.Controls.Add(btnSaveAndReturn);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtContactNo);
            groupBox1.Controls.Add(txtDoctorName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(302, 226);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(682, 381);
            groupBox1.TabIndex = 34;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Location = new Point(302, 107);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(682, 129);
            groupBox2.TabIndex = 35;
            groupBox2.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(45, 80);
            label6.Name = "label6";
            label6.Size = new Size(296, 17);
            label6.TabIndex = 1;
            label6.Text = "Enter Practitioner Contact and Speciality Details\r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(45, 48);
            label5.Name = "label5";
            label5.Size = new Size(281, 32);
            label5.TabIndex = 0;
            label5.Text = "Doctor Profile Details";
            // 
            // ddbSpecialization
            // 
            ddbSpecialization.BackColor = Color.Transparent;
            ddbSpecialization.BorderColor = Color.White;
            ddbSpecialization.CustomizableEdges = customizableEdges1;
            ddbSpecialization.DrawMode = DrawMode.OwnerDrawFixed;
            ddbSpecialization.DropDownStyle = ComboBoxStyle.DropDownList;
            ddbSpecialization.FillColor = SystemColors.InactiveCaption;
            ddbSpecialization.FocusedColor = Color.FromArgb(94, 148, 255);
            ddbSpecialization.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            ddbSpecialization.Font = new Font("Segoe UI", 10F);
            ddbSpecialization.ForeColor = Color.FromArgb(68, 88, 112);
            ddbSpecialization.ItemHeight = 30;
            ddbSpecialization.Location = new Point(45, 134);
            ddbSpecialization.Name = "ddbSpecialization";
            ddbSpecialization.ShadowDecoration.CustomizableEdges = customizableEdges2;
            ddbSpecialization.Size = new Size(586, 36);
            ddbSpecialization.TabIndex = 56;
            // 
            // DoctorInformation
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 749);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(titleBar);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DoctorInformation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel titleBar;
        private Button closeButton;
        private Label titleLabel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private CustomControls.CustomTextBox txtDoctorName;
        private CustomControls.CustomTextBox txtContactNo;
        private CustomControls.CustomTextBox txtEmail;
        private RoundedButton btnSaveAndReturn;
        private Button infoCloseButton;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label6;
        private Label label5;
        private Guna.UI2.WinForms.Guna2ComboBox ddbSpecialization;
    }
}