using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediTrack.Admin
{
    // BaseForm gives us the custom title bar, session checks and logout handling.
    public partial class Reports : BaseForm
    {
        private readonly string _username, _companyName, _companyId, _userId, _sessionToken;

        private static readonly string[] ReportTypes = { "Daily Appointments", "Patient Visits", "Common Diagnoses" };
        private static readonly string[] Periods = { "Daily", "Weekly", "Monthly" };

        // Properties (not fields) because the database connects at runtime, same as ManageUsers.
        private static IMongoDatabase Db => DatabaseService.GetDatabase();
        private static IMongoCollection<BsonDocument> Appointments => Db.GetCollection<BsonDocument>("appointments");
        private static IMongoCollection<BsonDocument> Patients => Db.GetCollection<BsonDocument>("patients");
        private static IMongoCollection<BsonDocument> Consultations => Db.GetCollection<BsonDocument>("consultations");

        // Case-insensitive matching, so "my test clinic" still finds "My Test Clinic".
        private static readonly FindOptions CaseInsensitive = new FindOptions
        {
            Collation = new Collation("en", strength: CollationStrength.Primary)
        };

        public Reports(string username, string companyName, string userId, string sessionToken)
        {
            InitializeComponent();
            InitializeTitleBar(closeButton, titleBar, titleLabel);

            _username = username;
            _companyName = companyName;
            _userId = userId;
            _sessionToken = sessionToken;
            _companyId = CompanyService.GetCompanyId(companyName);

            SetUserContext(_username, _userId, _sessionToken);   // session checks
            SetUserContext(_username, _companyId);               // audit logging

            lblAdminName.Text = $"{_username} | Admin";
            titleLabel.Text = $"{_companyName} ";

            SetupFilters();

            // Wired here so no extra designer step is needed.
            btnGenerate.Click += async (s, e) => await GenerateAsync();
            btnExport.Click += (s, e) => ExportHelper.ExportGridToCsv(dgvReport,
                (cmbReportType.SelectedItem as string ?? "Report").Replace(' ', '_'));
        }

        // ── Navigation (the designer already connects Back to this method) ────

        private void btnBack_Click(object sender, EventArgs e) => GoBack();

        private void GoBack()
        {
            SetNavigating(true);   // tells BaseForm we are only switching screens
            new AdminDashboard(_username, _companyName, _userId, _sessionToken).Show();
            Hide();
        }

        // ── Filters ───────────────────────────────────────────────────────────

        private void SetupFilters()
        {
            // DropDownList = pick only, never type, so we never get an unknown report type.
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Items.AddRange(ReportTypes);
            cmbPeriod.Items.AddRange(Periods);
            cmbReportType.SelectedIndex = 0;
            cmbPeriod.SelectedIndex = 0;

            // Default range: the 1st of this month up to today.
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            // Attached AFTER the first selection so it doesn't fire while we fill the box.
            cmbReportType.SelectedIndexChanged += (s, e) => UpdatePeriodState();
            UpdatePeriodState();
        }

        // "Group by" only matters for Patient Visits, so it is switched off for the others.
        private void UpdatePeriodState() =>
            cmbPeriod.Enabled = cmbReportType.SelectedItem as string == "Patient Visits";

        // ── Generate ──────────────────────────────────────────────────────────

        private async Task GenerateAsync()
        {
            // Check the dates first so a wrong range never reaches the database.
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date can't be later than the 'To' date.", "Invalid Dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnGenerate.Enabled = false;   // stops a double-click from running the query twice
                Cursor = Cursors.WaitCursor;

                switch (cmbReportType.SelectedItem as string)
                {
                    case "Daily Appointments": await LoadDailyAppointmentsAsync(); break;
                    case "Patient Visits": await LoadPatientVisitsAsync(); break;
                    case "Common Diagnoses": await LoadCommonDiagnosesAsync(); break;
                }

                lblRecordCount.Text = $"{dgvReport.Rows.Count} record(s)";

                // If nothing matched, say exactly what was searched, so the cause is obvious.
                if (dgvReport.Rows.Count == 0)
                    MessageBox.Show($"No records found for company \"{_companyName}\" from {dtpFrom.Value:MMM dd, yyyy} to {dtpTo.Value:MMM dd, yyyy}.",
                        "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)   // a database problem shows a message instead of crashing
            {
                MessageBox.Show($"Could not generate the report:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerate.Enabled = true;   // always turned back on, even after an error
                Cursor = Cursors.Default;
            }
        }

        // ── Report 1: Daily Appointments (a list of appointments in the range) ─

        private async Task LoadDailyAppointmentsAsync()
        {
            var (from, to) = DateRange();

            var f = Builders<BsonDocument>.Filter;
            var filter = f.Eq("company", _companyName)           // this company only
                       & f.Gte("appointmentDate", from)
                       & f.Lt("appointmentDate", to);

            var docs = await Appointments
                .Find(filter, CaseInsensitive)
                .Sort(Builders<BsonDocument>.Sort.Ascending("appointmentDate"))
                .ToListAsync();

            SetColumns("Date & Time", "Patient", "Doctor", "Status");

            foreach (var d in docs)
                dgvReport.Rows.Add(
                    LocalDate(d, "appointmentDate").ToString("MMM dd, yyyy hh:mm tt"),
                    Str(d, "patientName"), Str(d, "doctorName"), Str(d, "status"));
        }

        // ── Report 2: Patient Visits per period (a visit = a consultation) ────

        private async Task LoadPatientVisitsAsync()
        {
            string period = cmbPeriod.SelectedItem as string ?? "Daily";
            var visits = await LoadConsultationsAsync();

            SetColumns("Period", "Visits", "Unique Patients");

            // Grouping is done in C#: a clinic's volume is small, and it keeps the code short.
            var groups = visits
                .Select(d => new
                {
                    Start = PeriodStart(LocalDate(d, "createdAt"), period),
                    Patient = d.GetValue("patientId", BsonNull.Value).ToString()
                })
                .GroupBy(x => x.Start)
                .OrderBy(g => g.Key);

            foreach (var g in groups)
                dgvReport.Rows.Add(PeriodLabel(g.Key, period), g.Count(), g.Select(x => x.Patient).Distinct().Count());
        }

        // ── Report 3: Common Diagnoses (most frequent first) ──────────────────

        private async Task LoadCommonDiagnosesAsync()
        {
            var consultations = await LoadConsultationsAsync();

            // Blank diagnoses are skipped; "Cold" and "cold " count as the same diagnosis.
            var diagnoses = consultations
                .Select(d => Str(d, "diagnosis").Trim())
                .Where(x => x.Length > 0)
                .ToList();

            SetColumns("Rank", "Diagnosis", "Cases", "% of Total");

            int rank = 0;
            foreach (var g in diagnoses.GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
                                       .OrderByDescending(g => g.Count()).ThenBy(g => g.Key))
                dgvReport.Rows.Add(++rank, g.Key, g.Count(), $"{g.Count() * 100.0 / diagnoses.Count:0.#}%");
        }

        // ── Shared by Visits and Diagnoses ────────────────────────────────────

        // Consultations don't store a company, so we first collect the IDs of THIS company's
        // patients, then take only the consultations that belong to those patients.
        private async Task<List<BsonDocument>> LoadConsultationsAsync()
        {
            var (from, to) = DateRange();
            var f = Builders<BsonDocument>.Filter;

            var patientIds = (await Patients
                    .Find(f.Eq("company", _companyName), CaseInsensitive)
                    .Project(Builders<BsonDocument>.Projection.Include("_id"))
                    .ToListAsync())
                .Select(p => p["_id"])
                .ToList();

            if (patientIds.Count == 0) return new List<BsonDocument>();

            // Only the three fields we need are fetched, which keeps it fast.
            return await Consultations
                .Find(f.In("patientId", patientIds) & f.Gte("createdAt", from) & f.Lt("createdAt", to))
                .Project(Builders<BsonDocument>.Projection.Include("createdAt").Include("patientId").Include("diagnosis"))
                .ToListAsync();
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        // The database stores UTC but the pickers are local time, so we convert.
        // "to" is the START of the day after the last date (used with Lt), so the whole last day counts.
        private (DateTime from, DateTime to) DateRange() =>
            (dtpFrom.Value.Date.ToUniversalTime(), dtpTo.Value.Date.AddDays(1).ToUniversalTime());

        // The date filters only match real dates, so reading them here is safe.
        private static DateTime LocalDate(BsonDocument d, string field) =>
            d[field].ToUniversalTime().ToLocalTime();

        // Start of the day, week (Monday) or month that a date falls in.
        private static DateTime PeriodStart(DateTime d, string period) => period switch
        {
            "Weekly" => d.Date.AddDays(-(((int)d.DayOfWeek + 6) % 7)),
            "Monthly" => new DateTime(d.Year, d.Month, 1),
            _ => d.Date
        };

        private static string PeriodLabel(DateTime start, string period) => period switch
        {
            "Weekly" => $"Week of {start:MMM dd, yyyy}",
            "Monthly" => start.ToString("MMMM yyyy"),
            _ => start.ToString("MMM dd, yyyy")
        };

        // Each report has different columns, so they are rebuilt every time.
        private void SetColumns(params string[] headers)
        {
            dgvReport.Rows.Clear();
            dgvReport.Columns.Clear();
            foreach (var h in headers)
            {
                int i = dgvReport.Columns.Add(h, h);   // (name, header text)
                // Keeps the order we built (by date, or most common first).
                dgvReport.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        // Returns "" when a field is missing, so one incomplete document never crashes a report.
        private static string Str(BsonDocument d, string key) =>
            d.TryGetValue(key, out var v) && v.IsString ? v.AsString : "";
    }
}