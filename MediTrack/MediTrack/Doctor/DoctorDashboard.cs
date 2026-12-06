using MediTrack;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediTrack
{
    public partial class DoctorDashboard : BaseForm
    {
        private readonly string _username, _companyName, _companyId, _userId, _sessionToken;
        private DataTable _productsTable;
        private bool _isCartView = false;
        private bool _suppressSelectionChanged = false;
        private bool _isSearching = false;
        private readonly LoginService _loginService = new LoginService();
        private decimal _vatRate = 12m;
        public DoctorDashboard(string username, string companyName, string userId, string sessionToken)
        {
            InitializeComponent();
            InitializeTitleBar(closeButton, titleBar, titleLabel);

            _username = username;
            _companyName = companyName;

            _userId = userId;
            _sessionToken = sessionToken;

            lblDoctorName.Text = $"{_username} | Doctor";
            titleLabel.Text = $"{_companyName}";
            SetUserContext(_username, _userId, _sessionToken);
            SetUserContext(_username, _companyId);

            ShowProfile();

        }

        public void ShowProfile()
        {
            var p = ProfileStore.Get(_userId);
            if (p == null) return;

            lblDoctorName.Text = $"{(string.IsNullOrWhiteSpace(p.Name) ? _username : p.Name)} | Doctor";
            lblSpecialization.Text = p.Specialization;
            lblContactNo.Text = p.ContactNo;
            lblEmail.Text = p.Email;
        }
        public void UpdateProfile(string doctorName, string specialization, string contactNo, string enail)
        {
            ProfileStore.Save(_userId, new DoctorProfile
            {
                Name = doctorName,
                Specialization = specialization,
                ContactNo = contactNo,
                Email = enail
            });

            ShowProfile();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void lblCashierName_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            var doctorInformation = new DoctorInformation(
                _username,
                _companyName,
                _userId,
                _sessionToken,
                this);
            doctorInformation.Show();
        }

        private void btnDoctorAvailability_Click(object sender, EventArgs e)
        {
            if (btnDoctorAvailability.Text == "Unavailable")
            {
                btnDoctorAvailability.Text = "Available";
                btnDoctorAvailability.BackColor = Color.Green;
            }
            else
            {
                DialogResult result = MessageBox.Show(
                    "Set your status to Unavailable?",
                    "Confirm Status Change",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    btnDoctorAvailability.Text = "Unavailable";
                    btnDoctorAvailability.BackColor = Color.Firebrick;
                }
            }
        }

        private void DoctorDashboard_Load(object sender, EventArgs e)
        {

        }

        private async void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            _isClosing = true;
            // CRITICAL: Set static flag first
            BaseForm.SetAppExiting(true);

            // Stop the session timer
            StopSessionMonitoring();

            try
            {
                // Terminate session in database
                await _loginService.LogoutSessionAsync(_userId, _sessionToken);
                await LogLogoutAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
            }

            // Navigate to login form and close current
            new LogInForm().Show();
            this.Close();
        }
        private async Task LogLogoutAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(_companyId))
                {
                    //await AuditService.LogLogoutAsync(_username, _companyId, Environment.MachineName);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout audit failed: {ex.Message}");
            }
        }

        private async void closeButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            _isClosing = true;
            // CRITICAL: Set static flag first
            BaseForm.SetAppExiting(true);

            // Stop the session timer
            StopSessionMonitoring();

            try
            {
                // Terminate session in database
                await _loginService.LogoutSessionAsync(_userId, _sessionToken);
                await LogLogoutAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
            }

            // Navigate to login form and close current
            new LogInForm().Show();
            this.Close();
        }
    }
}