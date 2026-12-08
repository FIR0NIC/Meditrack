
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediTrack.Doctor
{
    public partial class DoctorDiagnosis : Form
    {
        private readonly BsonValue _patientId;
        private readonly string _appointmentId;
        private readonly string _doctorId, _doctorName;

        public DoctorDiagnosis(BsonValue patientId, string appointmentId, string patientName, string doctorId, string doctorName)
        {
            InitializeComponent();

            _patientId = patientId;
            _doctorId = doctorId;
            _doctorName = doctorName;
            _appointmentId = appointmentId;


            txtFirstName.Enabled = false;
            txtLastName.Enabled = false;
            dtpDateOfBirth.Enabled = false;

            LoadPatient(patientName);
            LoadLatestDiagnosis();

            btnSave.Click += (s, e) => SaveDiagnosis();
        }

        private IMongoDatabase Db => DatabaseService.GetDatabase();

        private void LoadPatient(string fullName)
        {
            var parts = (fullName ?? "").Trim().Split(' ', 2);
            string first = parts.Length > 0 ? parts[0] : "";
            string last = parts.Length > 1 ? parts[1] : "";

            try
            {
                var p = Db.GetCollection<BsonDocument>("patients")
                    .Find(Builders<BsonDocument>.Filter.Eq("_id", _patientId))
                    .FirstOrDefault();

                if (p != null)
                {
                    first = p.GetValue("firstName", first).ToString();
                    last = p.GetValue("lastName", last).ToString();

                    var dob = p.GetValue("dateOfBirth", p.GetValue("birthDate", BsonNull.Value));
                    if (dob.IsValidDateTime)
                        dtpDateOfBirth.Value = dob.ToUniversalTime().ToLocalTime();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load patient: " + ex.Message);
            }

            txtFirstName.Text = first;
            txtLastName.Text = last;
        }

        private void LoadLatestDiagnosis()
        {
            try
            {
                var d = Db.GetCollection<BsonDocument>("diagnoses")
                    .Find(Builders<BsonDocument>.Filter.Eq("patientId", _patientId))
                    .Sort(Builders<BsonDocument>.Sort.Descending("dateOfService"))
                    .FirstOrDefault();

                if (d == null) return;

                txtDiagnosis.Text = d.GetValue("diagnosis", "").ToString();
                txtAdditionalNotes.Text = d.GetValue("additionalNotes", "").ToString();
                dtpDateOfService.Value = d["dateOfService"].ToUniversalTime().ToLocalTime();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load diagnosis: " + ex.Message);
            }
        }

        private void SaveDiagnosis()
        {
            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show("Please enter a diagnosis.");
                return;
            }

            if (!ObjectId.TryParse(_appointmentId, out var apptOid))
            {
                MessageBox.Show("Could not identify the appointment. Please close and reopen this form.");
                return;
            }

            try
            {
                Db.GetCollection<BsonDocument>("diagnoses").InsertOne(new BsonDocument
        {
            { "patientId", _patientId },
            { "doctorId", ObjectId.Parse(_doctorId) },
            { "doctorName", _doctorName },
            { "dateOfService", dtpDateOfService.Value.ToUniversalTime() },
            { "diagnosis", txtDiagnosis.Text.Trim() },
            { "additionalNotes", txtAdditionalNotes.Text.Trim() },
            { "createdAt", DateTime.UtcNow }
        });

                Db.GetCollection<BsonDocument>("appointments").UpdateOne(
                    Builders<BsonDocument>.Filter.Eq("_id", apptOid),
                    Builders<BsonDocument>.Update.Set("status", "Completed"));

                MessageBox.Show("Diagnosis saved.");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save diagnosis: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDiagnosis.Text) &&
            MessageBox.Show("Close without saving?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Close();
        }
    }
}