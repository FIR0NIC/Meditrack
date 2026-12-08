using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediTrack.Admin
{
    public partial class Reports : BaseForm
    {
        private readonly string _username, _companyName, _companyId, _userId, _sessionToken;
        private bool _goingBack = false;

        private static readonly FindOptions CaseInsensitive = new FindOptions
        {
            Collation = new Collation("en", strength: CollationStrength.Primary)
        };

        private static IMongoCollection<BsonDocument> Appointments =>
            DatabaseService.GetDatabase().GetCollection<BsonDocument>("appointments");
        private static IMongoCollection<BsonDocument> Patients =>
            DatabaseService.GetDatabase().GetCollection<BsonDocument>("patients");
        private static IMongoCollection<BsonDocument> Consultations =>
            DatabaseService.GetDatabase().GetCollection<BsonDocument>("consultations");

        public Reports(string username, string companyName, string userId, string sessionToken)
        {
            InitializeComponent();
            InitializeTitleBar(closeButton, titleBar, titleLabel);

            _username = username;
            _companyName = companyName;
            _userId = userId;
            _sessionToken = sessionToken;
            _companyId = CompanyService.GetCompanyId(companyName);

            SetUserContext(_username, _userId, _sessionToken);   
            SetUserContext(_username, _companyId);              

            lblAdminName.Text = _username + " | Admin";
            titleLabel.Text = _companyName + " ";

            SetupFilters();

            cmbReportType.SelectedIndexChanged += cmbReportType_SelectedIndexChanged;
            btnGenerate.Click += btnGenerate_Click;
            btnExport.Click += btnExport_Click;
            btnBack.Click += btnBack_Click;
        }

        private void SetupFilters()
        {
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbReportType.Items.AddRange(new string[] { "Daily Appointments", "Patient Visits", "Common Diagnoses" });
            cmbPeriod.Items.AddRange(new string[] { "Daily", "Weekly", "Monthly" });
            cmbReportType.SelectedIndex = 0;
            cmbPeriod.SelectedIndex = 0;

            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            cmbPeriod.Enabled = false;
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbPeriod.Enabled = (cmbReportType.Text == "Patient Visits");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_goingBack) return;
            _goingBack = true;

            SetNavigating(true);
            new AdminDashboard(_username, _companyName, _userId, _sessionToken).Show();
            Hide();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportGridToCsv(dgvReport, cmbReportType.Text.Replace(' ', '_'));
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date can't be later than the 'To' date.", "Invalid Dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnGenerate.Enabled = false;
                Cursor = Cursors.WaitCursor;

                if (cmbReportType.Text == "Daily Appointments") await LoadDailyAppointmentsAsync();
                else if (cmbReportType.Text == "Patient Visits") await LoadPatientVisitsAsync();
                else if (cmbReportType.Text == "Common Diagnoses") await LoadCommonDiagnosesAsync();

                lblRecordCount.Text = dgvReport.Rows.Count + " record(s)";

                if (dgvReport.Rows.Count == 0)
                {
                    MessageBox.Show("No records found for company \"" + _companyName + "\" from "
                        + dtpFrom.Value.ToString("MMM dd, yyyy") + " to " + dtpTo.Value.ToString("MMM dd, yyyy") + ".",
                        "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not generate the report:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerate.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private async Task LoadDailyAppointmentsAsync()
        {
            var f = Builders<BsonDocument>.Filter;
            var filter = f.And(
                f.Eq("company", _companyName),
                f.Gte("appointmentDate", FromUtc()),
                f.Lt("appointmentDate", ToUtc()));

            List<BsonDocument> docs = await Appointments
                .Find(filter, CaseInsensitive)
                .Sort(Builders<BsonDocument>.Sort.Ascending("appointmentDate"))
                .ToListAsync();

            SetColumns("Date & Time", "Patient", "Doctor", "Status");

            foreach (BsonDocument doc in docs)
            {
                dgvReport.Rows.Add(
                    LocalDate(doc, "appointmentDate").ToString("MMM dd, yyyy hh:mm tt"),
                    Str(doc, "patientName"),
                    Str(doc, "doctorName"),
                    Str(doc, "status"));
            }
        }

        private async Task LoadPatientVisitsAsync()
        {
            string period = cmbPeriod.Text;
            List<BsonDocument> docs = await LoadConsultationsAsync();
            SortedDictionary<DateTime, int> visitCount = new SortedDictionary<DateTime, int>();
            Dictionary<DateTime, HashSet<string>> patientsInPeriod = new Dictionary<DateTime, HashSet<string>>();

            foreach (BsonDocument doc in docs)
            {
                DateTime start = GetPeriodStart(LocalDate(doc, "createdAt"), period);
                string patientId = doc.GetValue("patientId", "").ToString();

                if (!visitCount.ContainsKey(start))
                {
                    visitCount[start] = 0;
                    patientsInPeriod[start] = new HashSet<string>();
                }
                visitCount[start]++;
                patientsInPeriod[start].Add(patientId);
            }

            SetColumns("Period", "Visits", "Unique Patients");

            foreach (KeyValuePair<DateTime, int> item in visitCount)
            {
                dgvReport.Rows.Add(GetPeriodLabel(item.Key, period), item.Value, patientsInPeriod[item.Key].Count);
            }
        }

        private async Task LoadCommonDiagnosesAsync()
        {
            List<BsonDocument> docs = await LoadConsultationsAsync();

            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int total = 0;

            foreach (BsonDocument doc in docs)
            {
                string diagnosis = Str(doc, "diagnosis").Trim();
                if (diagnosis == "") continue;

                if (counts.ContainsKey(diagnosis)) counts[diagnosis]++;
                else counts[diagnosis] = 1;
                total++;
            }

            List<KeyValuePair<string, int>> sorted = new List<KeyValuePair<string, int>>(counts);
            sorted.Sort(CompareByCases);

            SetColumns("Rank", "Diagnosis", "Cases", "% of Total");

            int rank = 1;
            foreach (KeyValuePair<string, int> item in sorted)
            {
                double percent = item.Value * 100.0 / total;
                dgvReport.Rows.Add(rank, item.Key, item.Value, percent.ToString("0.#") + "%");
                rank++;
            }
        }

        private static int CompareByCases(KeyValuePair<string, int> a, KeyValuePair<string, int> b)
        {
            if (a.Value != b.Value) return b.Value.CompareTo(a.Value);
            return string.Compare(a.Key, b.Key, StringComparison.OrdinalIgnoreCase);
        }

        private async Task<List<BsonDocument>> LoadConsultationsAsync()
        {
            var f = Builders<BsonDocument>.Filter;

            List<BsonDocument> patientDocs = await Patients
                .Find(f.Eq("company", _companyName), CaseInsensitive)
                .Project(Builders<BsonDocument>.Projection.Include("_id"))
                .ToListAsync();

            List<BsonValue> patientIds = new List<BsonValue>();
            foreach (BsonDocument p in patientDocs) patientIds.Add(p["_id"]);

            if (patientIds.Count == 0) return new List<BsonDocument>();

            var filter = f.And(
                f.In("patientId", patientIds),
                f.Gte("createdAt", FromUtc()),
                f.Lt("createdAt", ToUtc()));

            return await Consultations
                .Find(filter)
                .Project(Builders<BsonDocument>.Projection.Include("createdAt").Include("patientId").Include("diagnosis"))
                .ToListAsync();
        }

        private DateTime FromUtc()
        {
            return dtpFrom.Value.Date.ToUniversalTime();
        }
        private DateTime ToUtc()
        {
            return dtpTo.Value.Date.AddDays(1).ToUniversalTime();
        }
        private static DateTime LocalDate(BsonDocument doc, string field)
        {
            return doc[field].ToUniversalTime().ToLocalTime();
        }
        private static DateTime GetPeriodStart(DateTime date, string period)
        {
            if (period == "Weekly")
            {
                int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
                return date.Date.AddDays(-daysSinceMonday);
            }
            if (period == "Monthly") return new DateTime(date.Year, date.Month, 1);
            return date.Date;
        }
        private static string GetPeriodLabel(DateTime start, string period)
        {
            if (period == "Weekly") return "Week of " + start.ToString("MMM dd, yyyy");
            if (period == "Monthly") return start.ToString("MMMM yyyy");
            return start.ToString("MMM dd, yyyy");
        }
        private void SetColumns(params string[] headers)
        {
            dgvReport.Rows.Clear();
            dgvReport.Columns.Clear();

            foreach (string header in headers)
            {
                int index = dgvReport.Columns.Add(header, header);
                dgvReport.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private static string Str(BsonDocument doc, string key)
        {
            if (doc.Contains(key) && doc[key].IsString) return doc[key].AsString;
            return "";
        }
    }
}