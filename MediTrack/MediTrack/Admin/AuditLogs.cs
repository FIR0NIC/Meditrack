using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediTrack.Admin   // keep the same namespace as AuditLogs.Designer.cs
{
    public partial class AuditLogs : BaseForm
    {
        private readonly string _username, _companyName, _companyId, _userId, _sessionToken;

        private const int MaxRows = 1000;   // keeps the screen fast even after years of logs
        private static readonly string[] Actions = { "All", "Login", "Failed Login", "Logout" };

        // Properties (not fields) because the database connects at runtime, same as ManageUsers.
        private static IMongoDatabase Db => DatabaseService.GetDatabase();
        private static IMongoCollection<BsonDocument> LoginAudit => Db.GetCollection<BsonDocument>("loginAudit");
        private static IMongoCollection<BsonDocument> Sessions => Db.GetCollection<BsonDocument>("userSessions");
        private static IMongoCollection<BsonDocument> Users => Db.GetCollection<BsonDocument>("users");

        // One grid row. A small record keeps logins and logouts in the same shape.
        private record LogRow(DateTime When, string User, string Action, string Details, string Computer);

        public AuditLogs(string username, string companyName, string userId, string sessionToken)
        {
            InitializeComponent();
            InitializeTitleBar(closeButton, titleBar, titleLabel);   // draggable bar and working "x"

            _username = username;
            _companyName = companyName;
            _userId = userId;
            _sessionToken = sessionToken;
            _companyId = CompanyService.GetCompanyId(companyName);   // logs must only show THIS company

            SetUserContext(_username, _userId, _sessionToken);
            SetUserContext(_username, _companyId);

            lblAdminName.Text = $"{_username} | Admin";
            titleLabel.Text = $"{_companyName} ";

            SetupFilters();

            // Wired here so no extra designer step is needed.
            btnBack.Click += (s, e) => GoBack();
            btnRefresh.Click += async (s, e) => await LoadLogsAsync();
            btnExport.Click += (s, e) => ExportHelper.ExportGridToCsv(dgvLogs, "Audit_Logs");
            Load += async (s, e) => await LoadLogsAsync();   // show the logs as soon as the screen opens
        }

        // ── Navigation ────────────────────────────────────────────────────────

        private void GoBack()
        {
            SetNavigating(true);   // tells BaseForm we are only switching screens
            new AdminDashboard(_username, _companyName, _userId, _sessionToken).Show();
            Hide();
        }

        // ── Filters ───────────────────────────────────────────────────────────

        private void SetupFilters()
        {
            // DropDownList = pick only, never type, so the code never gets an action it doesn't know.
            cmbAction.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAction.Items.AddRange(Actions);
            cmbAction.SelectedIndex = 0;

            // Default range: the 1st of this month up to today.
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            // Usernames can't be longer than 50 characters (the rule in ManageUsers).
            txtSearch.MaxLength = 50;
        }

        // The database stores UTC but the pickers are local time, so we convert.
        // "to" is the START of the day after the last date (used with Lt), so the whole last day counts.
        private (DateTime from, DateTime to) DateRange() =>
            (dtpFrom.Value.Date.ToUniversalTime(), dtpTo.Value.Date.AddDays(1).ToUniversalTime());

        private string SearchTerm() => Regex.Replace(txtSearch.Text.Trim(), @"\s+", " ");

        // ── Loading ───────────────────────────────────────────────────────────

        private async Task LoadLogsAsync()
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
                btnRefresh.Enabled = false;   // stops a double-click from running the query twice
                Cursor = Cursors.WaitCursor;

                // Sign-ins live in loginAudit and logouts in userSessions, so we read both and merge them.
                var rows = new List<LogRow>();
                string action = cmbAction.SelectedItem as string ?? "All";
                if (action != "Logout") rows.AddRange(await GetLoginRowsAsync(action));
                if (action == "All" || action == "Logout") rows.AddRange(await GetLogoutRowsAsync());

                // Newest first, across both sources, still capped at MaxRows.
                rows = rows.OrderByDescending(r => r.When).Take(MaxRows).ToList();

                dgvLogs.Rows.Clear();
                foreach (var r in rows)
                    dgvLogs.Rows.Add(r.When.ToString("MMM dd, yyyy hh:mm:ss tt"), r.User, r.Action, r.Details, r.Computer);

                lblRecordCount.Text = rows.Count >= MaxRows
                    ? $"{MaxRows}+ records (narrow the dates)"
                    : $"{rows.Count} record(s)";
            }
            catch (Exception ex)   // a database problem shows a message instead of crashing
            {
                MessageBox.Show($"Could not load the audit logs:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRefresh.Enabled = true;    // always turned back on, even after an error
                Cursor = Cursors.Default;
            }
        }

        // Sign-ins and failed sign-ins for THIS company.
        private async Task<List<LogRow>> GetLoginRowsAsync(string action)
        {
            if (!ObjectId.TryParse(_companyId, out var companyOid)) return new List<LogRow>();

            var (from, to) = DateRange();
            var f = Builders<BsonDocument>.Filter;
            var filter = f.Eq("companyId", companyOid)   // this company only
                       & f.Gte("timestamp", from)
                       & f.Lt("timestamp", to);

            if (action == "Login") filter &= f.Eq("success", true);
            if (action == "Failed Login") filter &= f.Eq("success", false);

            // Regex.Escape makes characters like "." match literally.
            string term = SearchTerm();
            if (term.Length > 0)
                filter &= f.Regex("username", new BsonRegularExpression(Regex.Escape(term), "i"));

            var docs = await LoginAudit
                .Find(filter)
                .Sort(Builders<BsonDocument>.Sort.Descending("timestamp"))
                .Limit(MaxRows)
                .ToListAsync();

            return docs.Select(d => new LogRow(
                d["timestamp"].ToUniversalTime().ToLocalTime(),   // safe: the date filter only matches real dates
                Str(d, "username"),
                d.GetValue("success", false).ToBoolean() ? "Login" : "Failed Login",
                Describe(Str(d, "reason")),
                Str(d, "machine"))).ToList();
        }

        // Logouts for THIS company, using the same filters.
        private async Task<List<LogRow>> GetLogoutRowsAsync()
        {
            if (!ObjectId.TryParse(_companyId, out var companyOid)) return new List<LogRow>();

            var (from, to) = DateRange();
            var f = Builders<BsonDocument>.Filter;

            // A session only stores the user's ID, not the name, so we load this company's users once.
            var users = (await Users
                    .Find(f.Eq("companyId", companyOid))
                    .Project(Builders<BsonDocument>.Projection.Include("username"))
                    .ToListAsync())
                .ToDictionary(u => u["_id"].AsObjectId, u => Str(u, "username"));

            // A session with no logoutTime is still active, and the date filter skips it automatically.
            var filter = f.Eq("companyId", companyOid)
                       & f.Gte("logoutTime", from)
                       & f.Lt("logoutTime", to);

            // The name isn't in the session, so the search becomes a list of matching user IDs.
            string term = SearchTerm();
            if (term.Length > 0)
            {
                var ids = users.Where(u => u.Value.Contains(term, StringComparison.OrdinalIgnoreCase))
                               .Select(u => u.Key).ToList();
                if (ids.Count == 0) return new List<LogRow>();   // nobody matches, so no rows
                filter &= f.In("userId", ids);
            }

            var docs = await Sessions
                .Find(filter)
                .Sort(Builders<BsonDocument>.Sort.Descending("logoutTime"))
                .Limit(MaxRows)
                .ToListAsync();

            return docs.Select(d =>
            {
                var logout = d["logoutTime"].ToUniversalTime().ToLocalTime();

                // How long the session lasted, when we know the login time.
                string details = "Session ended";
                if (d.TryGetValue("loginTime", out var lt) && lt.IsBsonDateTime)
                {
                    var span = logout - lt.ToUniversalTime().ToLocalTime();
                    details = $"Session ended after {(int)span.TotalHours}h {span.Minutes}m";
                }

                return new LogRow(
                    logout,
                    users.TryGetValue(d["userId"].AsObjectId, out var name) ? name : "(deleted user)",
                    "Logout",
                    details,
                    Str(d, "deviceInfo"));
            }).ToList();
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        // Turns the short codes that LoginService saves into plain English.
        private static string Describe(string reason) => reason switch
        {
            "login_ok" => "Signed in successfully",
            "bad_password" => "Incorrect password",
            "unknown_user" => "Username not found",
            "inactive" => "Account is disabled",
            "locked" => "Tried to sign in while locked out",
            "locked_now" => "Account locked after too many failed attempts",
            "session_active" => "Already signed in on another device",
            _ => reason   // an unknown code is shown as it is, never hidden
        };

        // Returns "" when a field is missing, so one incomplete record never crashes the screen.
        private static string Str(BsonDocument d, string key) =>
            d.TryGetValue(key, out var v) && v.IsString ? v.AsString : "";
    }
}