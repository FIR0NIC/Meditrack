using MongoDB.Bson;
using MongoDB.Driver;
using MediTrack.Admin;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace MediTrack.Receptionist
{
    public partial class ReceptionistDashboard : BaseForm
    {
        private const string ClinicId = "meditrack";   // MediTrack has no companies collection (matches LoginService)
        private readonly string _username, _companyName, _userId, _sessionToken;
        private readonly LoginService _loginService = new LoginService();
        private TabControl tabs;
        private TabPage tabPatients, tabDoctors, tabAppts;
        private TextBox txtSearch;
        private Button btnSearch;
        private ComboBox cboDoctor, cboStatus;
        private DateTimePicker dtFrom, dtTo;
        private DataGridView dgvDoctors, dgvAppts;
        public ReceptionistDashboard(string username, string companyName, string userId, string sessionToken)
        {
            InitializeComponent(); InitializeTitleBar(closeButton, titleBar, titleLabel);
            _username = username; _companyName = companyName; _userId = userId; _sessionToken = sessionToken;
            SetUserContext(_username, _userId, _sessionToken);
            SetUserContext(_username, ClinicId); // for audit logging
            lblInventoryName.Text = $"{_username} | Receptionist";
            titleLabel.Text = $"{_companyName} "; BuildUi();
            Load += async (s, e) => await LoadAllAsync(); KeyPreview = true;
            KeyDown += Dashboard_KeyDown;
        }

        // --------- Helpers ----------
        private static readonly FilterDefinitionBuilder<BsonDocument> F = Builders<BsonDocument>.Filter;
        private static readonly SortDefinitionBuilder<BsonDocument> S = Builders<BsonDocument>.Sort;
        private static IMongoCollection<BsonDocument> Col(string name) => DatabaseService.GetDatabase().GetCollection<BsonDocument>(name);
        private static IMongoCollection<BsonDocument> Patients => Col("patients");
        private static IMongoCollection<BsonDocument> Doctors => Col("doctors");
        private static IMongoCollection<BsonDocument> Appointments => Col("appointments");
        private static FilterDefinition<BsonDocument> Eq(string field, BsonValue value) => F.Eq(field, value);
        private Task UpdateByIdAsync(IMongoCollection<BsonDocument> col, BsonValue id, BsonDocument fields)
        {
            var set = fields.DeepClone().AsBsonDocument; set["updatedAt"] = DateTime.UtcNow;
            set["updatedBy"] = _username; return col.UpdateOneAsync(Eq("_id", id), new BsonDocument("$set", set));
        }
        // fields added to every newly created patient
        private BsonDocument Created() => new BsonDocument { { "clinicId", ClinicId }, { "createdAt", DateTime.UtcNow }, { "createdBy", _username } };
        // keeps the denormalised patient name on appointments in sync
        private async Task SyncNameAsync(FilterDefinition<BsonDocument> by, string field, string value)
        {
            var set = new BsonDocument("$set", new BsonDocument(field, value));
            await Appointments.UpdateManyAsync(by, set);
        }
        private static bool Exists(IMongoCollection<BsonDocument> col, string field, string value, BsonDocument existing) =>
            col.CountDocuments(existing == null ? Eq(field, value) : F.And(Eq(field, value), F.Ne("_id", existing["_id"]))) > 0;
        private static async Task<List<string>> DistinctAsync(IMongoCollection<BsonDocument> col, string field) =>
            (await col.Distinct<string>(field, FilterDefinition<BsonDocument>.Empty).ToListAsync())
                .Where(s => !string.IsNullOrWhiteSpace(s)).OrderBy(s => s).ToList();
        private async Task Run(string what, Func<Task> action)
        {
            try { await action(); }
            catch (Exception ex) { ShowError(what, ex); }
        }
        private static void ShowError(string what, Exception ex) =>
            MessageBox.Show($"Error {what}:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        private static void ShowInfo(string text, string title, MessageBoxIcon icon = MessageBoxIcon.Information) =>
            MessageBox.Show(text, title, MessageBoxButtons.OK, icon);
        // returns the BsonDocument tagged on the grid's current row, or warns and returns null
        private static BsonDocument Pick(DataGridView g, string what, string shortName)
        {
            if (g.CurrentRow?.Tag is BsonDocument d) return d;
            ShowInfo($"Select a {what} first.", $"No {shortName} selected"); return null;
        }
        private static string Str(BsonDocument d, string key, string fallback = "") => d.GetValue(key, fallback).ToString();
        private static string Fmt(BsonDocument d, string key, string format = "yyyy-MM-dd HH:mm", string fallback = "")
        {
            var v = d.GetValue(key, BsonNull.Value);
            return v.IsBsonDateTime ? v.ToUniversalTime().ToLocalTime().ToString(format) : fallback;
        }
        // refills a combo but keeps what was selected/typed; 'filter' combos get an "All" first item
        private static void Fill(ComboBox c, IEnumerable<string> items, bool filter)
        {
            var prev = c.Text; c.Items.Clear();
            if (filter) c.Items.Add("All");
            c.Items.AddRange(items.ToArray());
            if (filter) c.SelectedIndex = Math.Max(c.Items.IndexOf(prev), 0);
            else c.Text = prev;
        }
        private async Task LoadAllAsync()
        {
            await LoadPatientsAsync(); await LoadDoctorsAsync();
            await LoadStatusesAsync(); await LoadAppointmentsAsync();
        }

        // --------- UI factories ----------
        private static DataGridView MakeGrid(DataGridView g, params (string name, string header, float weight)[] cols)
        {
            g.Dock = DockStyle.Fill; g.AutoGenerateColumns = g.MultiSelect = g.RowHeadersVisible = g.AllowUserToAddRows = false;
            g.ReadOnly = true; g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.BackgroundColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250); g.Columns.Clear();
            foreach (var c in cols)
                g.Columns.Add(new DataGridViewTextBoxColumn { Name = c.name, HeaderText = c.header, FillWeight = c.weight });
            return g;
        }
        private static Label Lbl(string text) => new Label { Text = text, AutoSize = true, Margin = new Padding(3, 6, 3, 0) };
        private static TextBox Box(string text) => new TextBox { Text = text };
        private static ComboBox Combo(ComboBoxStyle style, int width = 121) => new ComboBox { DropDownStyle = style, Width = width };
        private static Button Btn(string text, int width, Action onClick)
        {
            var b = new Button { Text = text, Width = width }; b.Click += (s, e) => onClick();
            return b;
        }
        private static FlowLayoutPanel Bar(params Control[] items)
        {
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(6, 6, 0, 4)
            };
            bar.Controls.AddRange(items); return bar;
        }
        // Small modal dialog for add/edit. 'validate' returns an error message, or null when the input is OK.
        private bool Prompt(string title, Func<string> validate, params (string label, Control ctl)[] fields)
        {
            using (var dlg = new Form
            {
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                ClientSize = new Size(360, 20 + fields.Length * 52 + 50)
            })
            {
                int y = 12;
                foreach (var (label, ctl) in fields)
                {
                    dlg.Controls.Add(new Label { Text = label, AutoSize = true, Left = 12, Top = y });
                    ctl.SetBounds(12, y + 20, 336, ctl.Height); dlg.Controls.Add(ctl);
                    y += 52;
                }
                var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, Left = 180, Top = y + 4, Width = 80 };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 268, Top = y + 4, Width = 80 };
                dlg.Controls.AddRange(new Control[] { ok, cancel }); dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;
                dlg.FormClosing += (s, e) => {
                    if (dlg.DialogResult != DialogResult.OK) return;
                    var err = validate?.Invoke();
                    if (err == null) return;
                    ShowInfo(err, "Check your input", MessageBoxIcon.Warning); e.Cancel = true;
                };
                return dlg.ShowDialog(this) == DialogResult.OK;
            }
        }

        // --------- Build the tabs ----------
        private void BuildUi()
        {
            var parent = dgvInventStatus.Parent; int idx = parent.Controls.GetChildIndex(dgvInventStatus);
            tabs = new TabControl();
            if (dgvInventStatus.Dock != DockStyle.None) tabs.Dock = dgvInventStatus.Dock;
            else { tabs.Bounds = dgvInventStatus.Bounds; tabs.Anchor = dgvInventStatus.Anchor; }
            parent.Controls.Remove(dgvInventStatus); parent.Controls.Add(tabs);
            parent.Controls.SetChildIndex(tabs, idx); tabPatients = new TabPage("Patients");
            tabDoctors = new TabPage("Doctors"); tabAppts = new TabPage("Appointments");
            tabs.TabPages.AddRange(new[] { tabPatients, tabDoctors, tabAppts });
            BuildPatientsTab(); BuildDoctorsTab(); BuildAppointmentsTab();
        }
        private void BuildPatientsTab()
        {
            MakeGrid(dgvInventStatus, ("patient_code", "Patient ID", 15), ("full_name", "Full Name", 30),
                ("birth_date", "Birth Date", 15), ("gender", "Gender", 12), ("phone", "Phone", 28));
            dgvInventStatus.CellDoubleClick += async (s, e) => { if (e.RowIndex >= 0) await ViewPatientRecordAsync(); };
            txtSearch = new TextBox { Width = 200 };
            txtSearch.KeyDown += async (s, e) => { if (e.KeyCode != Keys.Enter) return; e.SuppressKeyPress = true; await LoadPatientsAsync(); };
            btnSearch = Btn("Search", 70, async () => await LoadPatientsAsync()); tabPatients.Controls.Add(dgvInventStatus);
            tabPatients.Controls.Add(Bar(Lbl("Patient name / ID:"), txtSearch, btnSearch,
                Btn("Clear", 60, async () => { txtSearch.Clear(); await LoadPatientsAsync(); }),
                Btn("Add Patient", 90, async () => await EditPatientAsync(null)),
                Btn("Edit Patient", 90, async () => await EditPatientAsync(dgvInventStatus.CurrentRow?.Tag as BsonDocument)),
                Btn("View Record", 100, async () => await ViewPatientRecordAsync()),
                Btn("Add Appointment", 130, async () => await AddAppointmentAsync())));
        }

        private void BuildDoctorsTab()
        {
            dgvDoctors = MakeGrid(new DataGridView(), ("name", "Doctor", 35), ("specialty", "Specialty", 30),
                ("phone", "Phone", 20), ("availability", "Availability", 15));
            tabDoctors.Controls.Add(dgvDoctors);
            // reload whenever the receptionist opens the Doctors tab
            tabs.SelectedIndexChanged += async (s, e) => { if (tabs.SelectedTab == tabDoctors) await LoadDoctorsAsync(); };
        }

        private void BuildAppointmentsTab()
        {
            DateTimePicker Picker() => new DateTimePicker { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short, Width = 110 };
            dtFrom = Picker(); dtTo = Picker(); cboDoctor = Combo(ComboBoxStyle.DropDownList, 130);
            cboStatus = Combo(ComboBoxStyle.DropDownList, 110); Fill(cboDoctor, new string[0], true);
            Fill(cboStatus, new string[0], true);
            dgvAppts = MakeGrid(new DataGridView(), ("date", "Date / Time", 25), ("patient", "Patient", 30),
                ("doctor", "Doctor", 25), ("status", "Status", 20));
            tabAppts.Controls.Add(dgvAppts);
            tabAppts.Controls.Add(Bar(Lbl("From"), dtFrom, Lbl("To"), dtTo, Lbl("Doctor"), cboDoctor, Lbl("Status"), cboStatus,
                Btn("Apply", 70, async () => await LoadAppointmentsAsync()), Btn("Reset", 70, async () => {
                    dtFrom.Checked = dtTo.Checked = false; cboDoctor.SelectedIndex = cboStatus.SelectedIndex = 0;
                    await LoadAppointmentsAsync();
                })));
        }

        // --------- Patients ----------
        private Task LoadPatientsAsync() => Run("loading patients", async () => {
            try
            {
                SetLoadingState(true);
                var filter = F.Empty;
                var q = txtSearch.Text.Trim();
                if (q.Length > 0)
                {
                    var rx = new BsonRegularExpression(Regex.Escape(q), "i");
                    var parts = new List<FilterDefinition<BsonDocument>> { F.Regex("fullName", rx), F.Regex("patientCode", rx) };
                    if (ObjectId.TryParse(q, out var oid)) parts.Add(Eq("_id", oid));
                    filter = F.Or(parts);
                }
                var patients = await Patients.Find(filter).Sort(S.Ascending("fullName")).Limit(500).ToListAsync();
                dgvInventStatus.Rows.Clear();
                foreach (var p in patients)
                {
                    int i = dgvInventStatus.Rows.Add(Str(p, "patientCode"), Str(p, "fullName"), Fmt(p, "birthDate", "yyyy-MM-dd"),
                        Str(p, "gender"), Str(p, "phone"));
                    dgvInventStatus.Rows[i].Tag = p;
                }
            }
            finally { SetLoadingState(false); }
        });
        private async Task<string> NextPatientCodeAsync()
        {
            var last = await Patients.Find(F.Regex("patientCode", new BsonRegularExpression("^PT-\\d+$")))
                .Sort(S.Descending("patientCode")).Limit(1).FirstOrDefaultAsync();
            int n = 0;
            if (last != null) int.TryParse(Str(last, "patientCode").Substring(3), out n);
            return $"PT-{n + 1:0000}";
        }
        // existing == null  -> add a new patient; otherwise edit that patient
        private Task EditPatientAsync(BsonDocument existing)
        {
            bool isNew = existing == null;
            return Run(isNew ? "adding patient" : "editing patient", async () => {
                var txtCode = Box(isNew ? await NextPatientCodeAsync() : Str(existing, "patientCode"));
                var txtName = Box(isNew ? "" : Str(existing, "fullName"));
                var txtPhone = Box(isNew ? "" : Str(existing, "phone"));
                var txtAddress = Box(isNew ? "" : Str(existing, "address"));
                var txtEmail = Box(isNew ? "" : Str(existing, "email"));
                var txtEmergency = Box(isNew ? "" : Str(existing, "emergencyContact"));
                var txtAllergies = Box(isNew ? "" : Str(existing, "allergies"));
                var txtHistory = Box(isNew ? "" : Str(existing, "medicalHistory"));

                var cboGender = Combo(ComboBoxStyle.DropDownList);
                cboGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
                cboGender.SelectedIndex = Math.Max(cboGender.Items.IndexOf(isNew ? "" : Str(existing, "gender")), 0);

                var cboBlood = Combo(ComboBoxStyle.DropDownList);
                cboBlood.Items.AddRange(new object[] { "Unknown", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
                cboBlood.SelectedIndex = Math.Max(cboBlood.Items.IndexOf(isNew ? "" : Str(existing, "bloodType")), 0);

                var dtp = new DateTimePicker { Format = DateTimePickerFormat.Short, MaxDate = DateTime.Today };
                var born = !isNew && existing.GetValue("birthDate", BsonNull.Value).IsBsonDateTime
                    ? existing["birthDate"].ToUniversalTime().ToLocalTime().Date : DateTime.Today.AddYears(-30);
                dtp.Value = born > dtp.MaxDate ? dtp.MaxDate : (born < dtp.MinDate ? dtp.MinDate : born);

                bool ok = Prompt(isNew ? "Add Patient" : "Edit Patient", () => {
                    if (string.IsNullOrWhiteSpace(txtName.Text)) return "Full name is required.";
                    if (string.IsNullOrWhiteSpace(txtCode.Text)) return "Patient ID is required.";
                    if (txtEmail.Text.Trim().Length > 0 && !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                        return "Email address is not valid.";
                    return Exists(Patients, "patientCode", txtCode.Text.Trim(), existing) ? "That Patient ID is already used." : null;
                }, ("Patient ID", txtCode), ("Full name", txtName), ("Birth date", dtp), ("Gender", cboGender),
                   ("Blood type", cboBlood), ("Phone", txtPhone), ("Email", txtEmail), ("Address", txtAddress),
                   ("Emergency contact (name / phone)", txtEmergency), ("Allergies", txtAllergies), ("Medical history", txtHistory));
                if (!ok) return;

                var fields = new BsonDocument {
                    { "patientCode", txtCode.Text.Trim() }, { "fullName", txtName.Text.Trim() },
                    { "birthDate", dtp.Value.Date.ToUniversalTime() }, { "gender", cboGender.Text }, { "bloodType", cboBlood.Text },
                    { "phone", txtPhone.Text.Trim() }, { "email", txtEmail.Text.Trim() }, { "address", txtAddress.Text.Trim() },
                    { "emergencyContact", txtEmergency.Text.Trim() }, { "allergies", txtAllergies.Text.Trim() },
                    { "medicalHistory", txtHistory.Text.Trim() }
                };
                if (isNew)
                {
                    fields.AddRange(Created());
                    await Patients.InsertOneAsync(fields);
                }
                else
                {
                    await UpdateByIdAsync(Patients, existing["_id"], fields);
                    var newName = fields["fullName"].AsString;
                    if (newName != Str(existing, "fullName"))
                        await SyncNameAsync(Eq("patientId", existing["_id"]), "patientName", newName);
                }
                await LoadPatientsAsync();
                await LoadAppointmentsAsync();
            });
        }

        // shows the full patient profile
        private Task ViewPatientRecordAsync() => Run("viewing patient record", async () => {
            var p = Pick(dgvInventStatus, "patient", "patient");
            if (p == null) return;

            string age = "-";
            if (p.GetValue("birthDate", BsonNull.Value).IsBsonDateTime)
            {
                var b = p["birthDate"].ToUniversalTime().ToLocalTime().Date;
                int a = DateTime.Today.Year - b.Year;
                if (b > DateTime.Today.AddYears(-a)) a--;
                age = a.ToString();
            }

            string Or(string v) => string.IsNullOrWhiteSpace(v) ? "-" : v;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Patient ID: {Str(p, "patientCode")}");
            sb.AppendLine($"Name: {Str(p, "fullName")}");
            sb.AppendLine($"Birth date: {Fmt(p, "birthDate", "yyyy-MM-dd", "-")}   Age: {age}");
            sb.AppendLine($"Gender: {Or(Str(p, "gender"))}   Blood type: {Or(Str(p, "bloodType"))}");
            sb.AppendLine($"Phone: {Or(Str(p, "phone"))}");
            sb.AppendLine($"Email: {Or(Str(p, "email"))}");
            sb.AppendLine($"Address: {Or(Str(p, "address"))}");
            sb.AppendLine($"Emergency contact: {Or(Str(p, "emergencyContact"))}");
            sb.AppendLine();
            sb.AppendLine($"Allergies: {Or(Str(p, "allergies"))}");
            sb.AppendLine($"Medical history: {Or(Str(p, "medicalHistory"))}");

            ShowInfo(sb.ToString(), "Patient record");
            await Task.CompletedTask;
        });

        // --------- Doctors ----------
        private Task LoadDoctorsAsync() => Run("loading doctors", async () => {
            var docs = await Col("users").Find(ActiveDoctors).Sort(S.Ascending("fullName")).ToListAsync();
            dgvDoctors.Rows.Clear();
            foreach (var d in docs)
            {
                int i = dgvDoctors.Rows.Add(Str(d, "fullName"), Str(d, "specialty"), Str(d, "phone"), Availability(d));
                dgvDoctors.Rows[i].Tag = d;
                dgvDoctors.Rows[i].Cells["availability"].Style.ForeColor = IsAvailable(d) ? Color.Green : Color.Red;
            }
            var names = docs.Select(d => Str(d, "fullName")).Where(n => n.Length > 0).ToList();
            // appointment filter: all doctors + names already used
            Fill(cboDoctor, names.Union(await DistinctAsync(Appointments, "doctorName")).OrderBy(n => n), true);
        });
        // suggestions come from what has actually been entered
        private Task LoadStatusesAsync() => Run("loading statuses", async () =>
        {
            Fill(cboStatus, await DistinctAsync(Appointments, "status"), true);
        });
        private static FilterDefinition<BsonDocument> ActiveDoctors =>
           F.And(Eq("role", "Doctor"), F.Ne("isActive", false));

        // a missing "availability" field counts as Available
        private static bool IsAvailable(BsonDocument d) =>
            !string.Equals(Str(d, "availability").Trim(), "Unavailable", StringComparison.OrdinalIgnoreCase);

        private static string Availability(BsonDocument d) => IsAvailable(d) ? "Available" : "Unavailable";

        // --------- Appointments ----------
        private Task AddAppointmentAsync() => Run("adding appointment", async () => {
            var patient = Pick(dgvInventStatus, "patient", "patient");
            if (patient == null) return;

            // show ALL active doctors, with their availability
            var doctors = await Col("users").Find(ActiveDoctors).Sort(S.Ascending("fullName")).ToListAsync();
            int firstAvailable = doctors.FindIndex(IsAvailable);
            if (firstAvailable < 0) { ShowInfo("No doctors are available right now.", "No doctor"); return; }

            var cbo = Combo(ComboBoxStyle.DropDownList);
            foreach (var d in doctors)
                cbo.Items.Add($"{Str(d, "fullName")} ({Str(d, "username")}) - {Availability(d)}");
            cbo.SelectedIndex = firstAvailable;

            var dtp = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            BsonDocument doctor = null;
            bool ok = Prompt("Add Appointment", () => {
                try
                {
                    // re-read, in case the status changed while the dialog was open
                    var id = doctors[cbo.SelectedIndex]["_id"];
                    doctor = Col("users").Find(F.And(ActiveDoctors, Eq("_id", id))).FirstOrDefault();
                    if (doctor == null) return "This doctor account is no longer active.";
                    return IsAvailable(doctor) ? null
                        : "This doctor is unavailable. Please choose another doctor.";
                }
                catch (Exception ex) { return $"Could not check availability:\n{ex.Message}"; }
            }, ("Doctor", cbo), ("Date / Time", dtp));
            if (!ok) return;

            await Appointments.InsertOneAsync(new BsonDocument {
                { "clinicId", ClinicId },
                { "patientId", patient["_id"] },
                { "patientName", Str(patient, "fullName") },
                { "doctorId", doctor["_id"] },
                { "doctorName", Str(doctor, "fullName") },
                { "appointmentDate", dtp.Value.ToUniversalTime() },
                { "status", "Scheduled" },
                { "createdAt", DateTime.UtcNow },
                { "createdBy", _username }
            });

            await LoadDoctorsAsync();
            await LoadStatusesAsync();
            await LoadAppointmentsAsync();
            ShowInfo("Appointment added.", "Success");
        });

        private Task LoadAppointmentsAsync() => Run("loading appointments", async () => {
            var filters = new List<FilterDefinition<BsonDocument>>();
            if (dtFrom.Checked) filters.Add(F.Gte("appointmentDate", dtFrom.Value.Date.ToUniversalTime()));
            if (dtTo.Checked) filters.Add(F.Lt("appointmentDate", dtTo.Value.Date.AddDays(1).ToUniversalTime()));
            if (cboDoctor.SelectedIndex > 0) filters.Add(Eq("doctorName", cboDoctor.Text));
            if (cboStatus.SelectedIndex > 0) filters.Add(Eq("status", cboStatus.Text));
            var rows = await Appointments.Find(filters.Count > 0 ? F.And(filters) : F.Empty)
                .Sort(S.Ascending("appointmentDate")).Limit(1000).ToListAsync();
            dgvAppts.Rows.Clear();
            foreach (var a in rows)
                dgvAppts.Rows.Add(Fmt(a, "appointmentDate"), Str(a, "patientName"), Str(a, "doctorName"), Str(a, "status"));
        });

        // --------- Plumbing ----------
        private void SetLoadingState(bool loading)
        {
            Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
            dgvInventStatus.Enabled = btnRefresh.Enabled = btnSearch.Enabled = !loading;
        }
        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadAllAsync();
        private async void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            BaseForm.SetAppExiting(true); // CRITICAL: set static flag first
            StopSessionMonitoring();
            try
            {
                await _loginService.LogoutSessionAsync(_userId, _sessionToken);
                await LogLogoutAsync();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}"); }
            new LogInForm().Show();
            Close();
        }
        // Records the logout in the loginAudit collection
        private async Task LogLogoutAsync()
        {
            try
            {
                await Col("loginAudit").InsertOneAsync(new BsonDocument {
                    { "userId", ObjectId.TryParse(_userId, out var oid) ? (BsonValue)oid : BsonNull.Value },
                    { "username", _username }, { "success", true }, { "reason", "logout" },
                    { "machine", Environment.MachineName }, { "timestamp", DateTime.UtcNow }
                });
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Logout audit failed: {ex.Message}"); }
        }
        private void Dashboard_KeyDown(object sender, KeyEventArgs e)
        {
            // don't hijack Esc while typing in a text box or combo (would log you out mid-note)
            if ((ActiveControl is TextBox || ActiveControl is ComboBox) && e.KeyCode == Keys.Escape) return;
            switch (e.KeyCode)
            {
                case Keys.Escape: btnLogOut_Click(sender, e); break;
                case Keys.F1: tabs.SelectedTab = tabPatients; break;
                case Keys.F2: tabs.SelectedTab = tabAppts; break;
                case Keys.F3: tabs.SelectedTab = tabDoctors; break;
                case Keys.F5: btnRefresh_Click(sender, e); break;
                default: return;
            }
            e.Handled = true;
        }
    }
}