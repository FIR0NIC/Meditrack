using MongoDB.Bson;
using MongoDB.Driver;
using MediTrack;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MediTrack.Doctor;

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
        private readonly System.Windows.Forms.Timer _apptTimer = new System.Windows.Forms.Timer { Interval = 5000 };
        private List<(string Date, string Number, string Patient, string Doctor, string Status, BsonValue PatientId, string AppointmentId)> _appts = new();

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

            dgvPatientRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            txtPatientNumber.TextChanged += (s, e) => ShowAppointments();
            txtPatientName.TextChanged += (s, e) => ShowAppointments();

            LoadAppointments();
            dgvPatientRecords.CellClick += dgvPatientRecords_CellClick;

            dgvPatientRecords.CellMouseEnter += (s, e) =>
            {
                bool onName = e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                              dgvPatientRecords.Columns[e.ColumnIndex].Name == "Patient";
                dgvPatientRecords.Cursor = onName ? Cursors.Hand : Cursors.Default;
            };
            dgvPatientRecords.CellMouseLeave += (s, e) => dgvPatientRecords.Cursor = Cursors.Default;
            _apptTimer.Tick += (s, e) => LoadAppointments();
            _apptTimer.Start();
            FormClosed += (s, e) => _apptTimer.Dispose();
        }

        private void LoadAppointments()
        {
            try
            {
                var db = DatabaseService.GetDatabase();

                var list = db.GetCollection<BsonDocument>("appointments")
                .Find(Builders<BsonDocument>.Filter.And(
                Builders<BsonDocument>.Filter.Eq("doctorId", ObjectId.Parse(_userId)),
                Builders<BsonDocument>.Filter.Ne("status", "Completed")))
                .Sort(Builders<BsonDocument>.Sort.Ascending("appointmentDate"))
                .ToList();

                var ids = list.Select(a => a.GetValue("patientId", BsonNull.Value)).ToList();
                var codes = db.GetCollection<BsonDocument>("patients")
                    .Find(Builders<BsonDocument>.Filter.In("_id", ids))
                    .ToList()
                    .ToDictionary(p => p["_id"], p => p.GetValue("patientCode", "").ToString());

                _appts = list.Select(a => (
                a["appointmentDate"].ToUniversalTime().ToLocalTime().ToString("g"),
                codes.GetValueOrDefault(a.GetValue("patientId", BsonNull.Value), ""),
                a.GetValue("patientName", "").ToString(),
                a.GetValue("doctorName", "").ToString(),
                a.GetValue("status", "").ToString(),
                a.GetValue("patientId", BsonNull.Value),
                a["_id"].ToString())).ToList();

                ShowAppointments();
            }
            catch (Exception ex)
            {
                _apptTimer.Stop();
                MessageBox.Show("Could not load appointments: " + ex.Message);
            }
        }

        private void ShowAppointments()
        {
            string number = txtPatientNumber.Text.Trim();
            string name = txtPatientName.Text.Trim();

            var shown = _appts
                .Where(a => a.Number.Contains(number, StringComparison.OrdinalIgnoreCase)
                         && a.Patient.Contains(name, StringComparison.OrdinalIgnoreCase))
                .Select(a => new { a.Date, a.Number, a.Patient, a.Doctor, a.Status, a.PatientId, a.AppointmentId })
                .ToList();

            dgvPatientRecords.DataSource = shown;
            dgvPatientRecords.Columns["PatientId"].Visible = false;
            dgvPatientRecords.Columns["AppointmentId"].Visible = false;

            var nameCol = dgvPatientRecords.Columns["Patient"];
            nameCol.DefaultCellStyle.ForeColor = Color.RoyalBlue;
            nameCol.DefaultCellStyle.Font = new Font(dgvPatientRecords.Font, FontStyle.Underline);

            lblNoOfPatients.Text = shown.Select(a => (a.Number, a.Patient)).Distinct().Count().ToString();
        }

        public void ShowProfile()
        {
            try
            {
                var p = DoctorProfileService.Get(_userId);
                SetStatusButton(DoctorProfileService.GetAvailability(_userId));
                if (p == null) return;

                lblDoctorName.Text = $"{(string.IsNullOrWhiteSpace(p.Name) ? _username : p.Name)} | Doctor";
                lblSpecialization.Text = p.Specialization;
                lblContactNo.Text = p.ContactNo;
                lblEmail.Text = p.Email;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your profile: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void UpdateProfile(string doctorName, string specialization, string contactNo, string email)
        {
            DoctorProfileService.Save(_userId,
                new DoctorProfile(doctorName, specialization, contactNo, email));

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

        private void SetStatusButton(string status)
        {
            btnDoctorAvailability.Text = status;
            btnDoctorAvailability.BackColor = status == "Available" ? Color.Green : Color.Firebrick;
        }

        private void btnDoctorAvailability_Click(object sender, EventArgs e)
        {
            string newStatus = btnDoctorAvailability.Text == "Unavailable" ? "Available" : "Unavailable";

            if (newStatus == "Unavailable" && MessageBox.Show("Set your status to Unavailable?",
                    "Confirm Status Change", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DoctorProfileService.SetAvailability(_userId, newStatus);
                SetStatusButton(newStatus);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update status: " + ex.Message);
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

            // Stop the timers
            _apptTimer.Stop();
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

        private void closeButton_Click(object sender, EventArgs e)
        {
            // same steps as the Logout button
            btnLogOut_Click(sender, e);
        }

        private void dgvPatientRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;                                              
            if (dgvPatientRecords.Columns[e.ColumnIndex].Name != "Patient") return;  

            var row = dgvPatientRecords.Rows[e.RowIndex];
            var patientId = (BsonValue)row.Cells["PatientId"].Value;
            var appointmentId = row.Cells["AppointmentId"].Value?.ToString();
            if (patientId.IsBsonNull) return;

            new DoctorDiagnosis(
                patientId,
                appointmentId,                                                       
                row.Cells["Patient"].Value?.ToString(),
                _userId,
                row.Cells["Doctor"].Value?.ToString()).ShowDialog(this);

            LoadAppointments();
        }
    }
}
