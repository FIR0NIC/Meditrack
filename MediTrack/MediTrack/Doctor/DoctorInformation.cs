using MediTrack;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace MediTrack
{
    public partial class DoctorInformation : BaseForm
    {
        private readonly string _username, _companyName, _companyId, _userId, _sessionToken;
        private readonly DoctorDashboard _dashboard;
        public DoctorInformation(string username, string companyName, string userId, string sessionToken, DoctorDashboard dashboard)
        {
            InitializeComponent();
            InitializeTitleBar(closeButton, titleBar, titleLabel);
            _username = username;
            _companyName = companyName;
            _userId = userId;
            _sessionToken = sessionToken;
            _dashboard = dashboard;

            var saved = ProfileStore.Get(_userId);
            if (saved != null)
            {
                txtDoctorName.Text = saved.Name;
                txtSpeciality.Text = saved.Specialization;
                txtContactNo.Text = saved.ContactNo;
                txtEmail.Text = saved.Email;
            }
        }
        private void TitleBar_MouseUp(object sender, MouseEventArgs e)
        {
            var titleBar = sender as Control;
            titleBar.MouseMove -= TitleBar_MouseMove;
            titleBar.MouseUp -= TitleBar_MouseUp;
        }
        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseOffset.X, mouseOffset.Y);
                Location = mousePos;
            }
        }
        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOffset = new Point(-e.X, -e.Y);
                var titleBar = sender as Control;
                titleBar.MouseMove += TitleBar_MouseMove;
                titleBar.MouseUp += TitleBar_MouseUp;
            }
        }
        public virtual async void CloseButton_Click(object sender, EventArgs e)
        {
            if (_isClosing) return;
            _isClosing = true;


            if (RequireExitConfirmation)
            {
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to exit?",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                {
                    _isClosing = false;
                    return;
                }
            }


            await PerformLogoutAsync();
            StopSessionMonitoring();
            Application.Exit();
        }
        protected void InitializeTitleBar(Button closeButton, params Control[] draggableControls)
        {
            foreach (var control in draggableControls)
                control.MouseDown += TitleBar_MouseDown;

            if (closeButton != null)
                closeButton.Click += CloseButton_Click;
        }
        private bool AllFieldsEmpty()
        {
            return string.IsNullOrWhiteSpace(txtDoctorName.Text)
                && string.IsNullOrWhiteSpace(txtContactNo.Text)
                && string.IsNullOrWhiteSpace(txtSpeciality.Text)
                && string.IsNullOrWhiteSpace(txtEmail.Text);
        }

        private void ValidateName()
        {
            string name = txtDoctorName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidFieldException("Name Cannot be Empty. ", txtDoctorName);
            if (!Regex.IsMatch(name, @"^[A-Za-z\s.\-']+$"))
                throw new InvalidFieldException("Name can only contain letters, spaces, periods, hyphens and apostrophes.", txtDoctorName);
        }
        private void ValidateContactNo()
        {
            string contact = txtContactNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(contact))
                throw new InvalidFieldException("Contact number cannot be empty.", txtContactNo);

            if (!Regex.IsMatch(contact, @"^\d+$"))
                throw new InvalidFieldException("Contact number can only contain digits.", txtContactNo);

            if (contact.Length != 11)
                throw new InvalidFieldException("Contact number must be exactly 11 digits (e.g. 09123456789).", txtContactNo);
        }

        private void ValidateSpeciality()
        {
            string spec = txtSpeciality.Text.Trim();

            if (string.IsNullOrWhiteSpace(spec))
                throw new InvalidFieldException("Speciality cannot be empty.", txtSpeciality);

            if (!Regex.IsMatch(spec, @"^[A-Za-z\s\-]+$"))
                throw new InvalidFieldException("Speciality can only contain letters, spaces and hyphens.", txtSpeciality);
        }

        private void ValidateEmail()
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidFieldException("E-mail cannot be empty.", txtEmail);

            try
            {
                var addr = new MailAddress(email);
                if (addr.Address != email || !email.Contains("."))
                    throw new FormatException();
            }
            catch (FormatException)
            {
                throw new InvalidFieldException("Please enter a valid e-mail address (e.g. name@example.com).", txtEmail);
            }
        }
        private void btnSaveAndReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (AllFieldsEmpty())
                {
                    MessageBox.Show(
                        "All fields are empty. Please fill in your information before saving.",
                        "Incomplete Profile",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtDoctorName.Focus();
                    return;
                }

                ValidateName();
                ValidateContactNo();
                ValidateSpeciality();
                ValidateEmail();

                DialogResult result = MessageBox.Show(
                    "Are Your Credentials Correct?",
                    "Confirm Profile Change",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                _dashboard.UpdateProfile(
                    txtDoctorName.Text.Trim(),
                    txtSpeciality.Text.Trim(),
                    txtContactNo.Text.Trim(),
                    txtEmail.Text.Trim());

                _dashboard.Show();
                _dashboard.BringToFront();
                this.Hide();
            }
            catch (InvalidFieldException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ex.Field.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtContactNo_TextChanged(object sender, EventArgs e)
        {
            string digitsOnly = new string(txtContactNo.Text.Where(char.IsDigit).ToArray());
            if (txtContactNo.Text != digitsOnly)
            {
                txtContactNo.Text = digitsOnly;
            }
        }

        private void txtSpeciality_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void infoCloseButton_Click(object sender, EventArgs e)
        {
        
        }

        private void infoCloseButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (AllFieldsEmpty())
                {
                    MessageBox.Show(
                        "All fields are empty. Please fill in your information before saving.",
                        "Incomplete Profile",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtDoctorName.Focus();
                    return;
                }

                ValidateName();
                ValidateContactNo();
                ValidateSpeciality();
                ValidateEmail();

                DialogResult result = MessageBox.Show(
                    "Are Your Credentials Correct?",
                    "Confirm Profile Change",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                _dashboard.UpdateProfile(
                    txtDoctorName.Text.Trim(),
                    txtSpeciality.Text.Trim(),
                    txtContactNo.Text.Trim(),
                    txtEmail.Text.Trim());

                _dashboard.Show();
                _dashboard.BringToFront();
                this.Hide();
            }
            catch (InvalidFieldException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ex.Field.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
