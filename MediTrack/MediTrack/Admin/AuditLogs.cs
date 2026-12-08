using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediTrack.Admin
{
    public partial class AuditLogs : BaseForm
    {
        private readonly string _username, _companyName, _companyId, _userId, _sessionToken;
        private bool _goingBack = false;

        private const int MaxRows = 1000;

        private static IMongoCollection<BsonDocument> LoginAudit =>
            DatabaseService.GetDatabase().GetCollection<BsonDocument>("loginAudit");
        private static IMongoCollection<BsonDocument> Sessions =>
            DatabaseService.GetDatabase().GetCollection<BsonDocument>("userSessions");
        private static IMongoCollection<BsonDocument> Users =>
            DatabaseService.GetDatabase().GetCollection<BsonDocument>("users");

        private class LogRow
        {
            public DateTime When;
            public string User, Action, Details, Computer;
        }

        public AuditLogs(string username, string companyName, string userId, string sessionToken)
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

            Load += AuditLogs_Load;
            btnRefresh.Click += btnRefresh_Click;
            btnExport.Click += btnExport_Click;
            btnBack.Click += btnBack_Click;
        }

        private void SetupFilters()
        {
            cmbAction.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAction.Items.AddRange(new string[] { "All", "Login", "Failed Login", "Logout" });
            cmbAction.SelectedIndex = 0;

            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            txtSearch.MaxLength = 50;
        }

        private async void AuditLogs_Load(object sender, EventArgs e)
        {
            await LoadLogsAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadLogsAsync();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportGridToCsv(dgvLogs, "Audit_Logs");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_goingBack) return;
            _goingBack = true;

            SetNavigating(true);
            new AdminDashboard(_username, _companyName, _userId, _sessionToken).Show();
            Hide();
        }

        private async Task LoadLogsAsync()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date can't be later than the 'To' date.", "Invalid Dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnRefresh.Enabled = false;
                Cursor = Cursors.WaitCursor;

                List<LogRow> rows = new List<LogRow>();
                string action = cmbAction.Text;

                if (action != "Logout") await AddLoginRowsAsync(rows, action);
                if (action == "All" || action == "Logout") await AddLogoutRowsAsync(rows);

                rows.Sort(CompareNewestFirst);
                if (rows.Count > MaxRows) rows.RemoveRange(MaxRows, rows.Count - MaxRows);

                dgvLogs.Rows.Clear();
                foreach (LogRow row in rows)
                {
                    dgvLogs.Rows.Add(row.When.ToString("MMM dd, yyyy hh:mm:ss tt"),
                        row.User, row.Action, row.Details, row.Computer);
                }

                if (rows.Count >= MaxRows) lblRecordCount.Text = MaxRows + "+ records (narrow the dates)";
                else lblRecordCount.Text = rows.Count + " record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the audit logs:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRefresh.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private static int CompareNewestFirst(LogRow a, LogRow b)
        {
            return b.When.CompareTo(a.When);
        }

        private async Task AddLoginRowsAsync(List<LogRow> rows, string action)
        {
            ObjectId companyOid;
            if (!ObjectId.TryParse(_companyId, out companyOid)) return;

            var f = Builders<BsonDocument>.Filter;
            var filter = f.And(
                f.Eq("companyId", companyOid),
                f.Gte("timestamp", FromUtc()),
                f.Lt("timestamp", ToUtc()));

            if (action == "Login") filter = f.And(filter, f.Eq("success", true));
            if (action == "Failed Login") filter = f.And(filter, f.Eq("success", false));

            string term = txtSearch.Text.Trim();
            if (term != "")
                filter = f.And(filter, f.Regex("username", new BsonRegularExpression(Regex.Escape(term), "i")));

            List<BsonDocument> docs = await LoginAudit
                .Find(filter)
                .Sort(Builders<BsonDocument>.Sort.Descending("timestamp"))
                .Limit(MaxRows)
                .ToListAsync();

            foreach (BsonDocument doc in docs)
            {
                LogRow row = new LogRow();
                row.When = doc["timestamp"].ToUniversalTime().ToLocalTime();
                row.User = Str(doc, "username");
                row.Details = Describe(Str(doc, "reason"));
                row.Computer = Str(doc, "machine");

                if (doc.GetValue("success", false).ToBoolean()) row.Action = "Login";
                else row.Action = "Failed Login";

                rows.Add(row);
            }
        }

        private async Task AddLogoutRowsAsync(List<LogRow> rows)
        {
            ObjectId companyOid;
            if (!ObjectId.TryParse(_companyId, out companyOid)) return;

            var f = Builders<BsonDocument>.Filter;

            List<BsonDocument> userDocs = await Users
                .Find(f.Eq("companyId", companyOid))
                .Project(Builders<BsonDocument>.Projection.Include("username"))
                .ToListAsync();

            Dictionary<ObjectId, string> userNames = new Dictionary<ObjectId, string>();
            foreach (BsonDocument u in userDocs) userNames[u["_id"].AsObjectId] = Str(u, "username");

            var filter = f.And(
                f.Eq("companyId", companyOid),
                f.Gte("logoutTime", FromUtc()),
                f.Lt("logoutTime", ToUtc()));

            string term = txtSearch.Text.Trim();
            if (term != "")
            {
                List<ObjectId> matchingIds = new List<ObjectId>();
                foreach (KeyValuePair<ObjectId, string> user in userNames)
                {
                    if (user.Value.ToLower().Contains(term.ToLower())) matchingIds.Add(user.Key);
                }
                if (matchingIds.Count == 0) return;

                filter = f.And(filter, f.In("userId", matchingIds));
            }

            List<BsonDocument> docs = await Sessions
                .Find(filter)
                .Sort(Builders<BsonDocument>.Sort.Descending("logoutTime"))
                .Limit(MaxRows)
                .ToListAsync();

            foreach (BsonDocument doc in docs)
            {
                LogRow row = new LogRow();
                row.When = doc["logoutTime"].ToUniversalTime().ToLocalTime();
                row.Action = "Logout";
                row.Computer = Str(doc, "deviceInfo");

                string name;
                if (userNames.TryGetValue(doc["userId"].AsObjectId, out name)) row.User = name;
                else row.User = "(deleted user)";

                row.Details = "Session ended";
                if (doc.Contains("loginTime") && doc["loginTime"].IsBsonDateTime)
                {
                    DateTime loginTime = doc["loginTime"].ToUniversalTime().ToLocalTime();
                    TimeSpan length = row.When - loginTime;
                    row.Details = "Session ended after " + (int)length.TotalHours + "h " + length.Minutes + "m";
                }

                rows.Add(row);
            }
        }

        private DateTime FromUtc()
        {
            return dtpFrom.Value.Date.ToUniversalTime();
        }

        private DateTime ToUtc()
        {
            return dtpTo.Value.Date.AddDays(1).ToUniversalTime();
        }

        private static string Describe(string reason)
        {
            switch (reason)
            {
                case "login_ok": return "Signed in successfully";
                case "bad_password": return "Incorrect password";
                case "unknown_user": return "Username not found";
                case "inactive": return "Account is disabled";
                case "locked": return "Tried to sign in while locked out";
                case "locked_now": return "Account locked after too many failed attempts";
                case "session_active": return "Already signed in on another device";
                default: return reason;
            }
        }

        private static string Str(BsonDocument doc, string key)
        {
            if (doc.Contains(key) && doc[key].IsString) return doc[key].AsString;
            return "";
        }
    }
}