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
        private TabPage tabPatients, tabConsult, tabDoctors, tabAppts;
        private TextBox txtSearch, txtSymptoms, txtDiagnosis, txtNotes, txtRx, txtLab;
        private Button btnSearch, btnSaveConsult, btnCancelEdit;
        private Label lblPatient;
        private ComboBox cboConsultDoctor, cboConsultStatus, cboDoctor, cboStatus;
        private DateTimePicker dtFrom, dtTo;
        private DataGridView dgvHistory, dgvDoctors, dgvAppts;
        private BsonDocument _selectedPatient;
        private BsonValue _editingConsultId;   // null = creating a new record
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
        private static IMongoCollection<BsonDocument> Consultations => Col("consultations");
        private static FilterDefinition<BsonDocument> Eq(string field, BsonValue value) => F.Eq(field, value);
        private Task UpdateByIdAsync(IMongoCollection<BsonDocument> col, BsonValue id, BsonDocument fields)
        {
            var set = fields.DeepClone().AsBsonDocument; set["updatedAt"] = DateTime.UtcNow;
            set["updatedBy"] = _username; return col.UpdateOneAsync(Eq("_id", id), new BsonDocument("$set", set));
        }
        // fields added to every newly created patient / doctor
        private BsonDocument Created() => new BsonDocument { { "clinicId", ClinicId }, { "createdAt", DateTime.UtcNow }, { "createdBy", _username } };
        // keeps denormalised names on appointments + consultations in sync
        private async Task SyncNameAsync(FilterDefinition<BsonDocument> by, string field, string value)
        {
            var set = new BsonDocument("$set", new BsonDocument(field, value)); await Appointments.UpdateManyAsync(by, set);
            await Consultations.UpdateManyAsync(by, set);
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
        private static bool IsActive(BsonDocument d) => d.GetValue("isActive", true).ToBoolean();
        private static string Fmt(BsonDocument d, string key, string format = "yyyy-MM-dd HH:mm", string fallback = "")
        {
            var v = d.GetValue(key, BsonNull.Value);
            return v.IsBsonDateTime ? v.ToUniversalTime().ToLocalTime().ToString(format) : fallback;
        }
        private static BsonArray Lines(string text) => new BsonArray(text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim()).Where(s => s.Length > 0));
        private static string JoinArray(BsonDocument d, string key, string sep) =>
            d.Contains(key) && d[key].IsBsonArray ? string.Join(sep, d[key].AsBsonArray.Select(x => x.ToString())) : "";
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
        private static TextBox Multi(int height) => new TextBox { Multiline = true, Height = height, ScrollBars = ScrollBars.Vertical };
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
        private static void AddField(FlowLayoutPanel p, string label, Control c)
        {
            c.Width = 380; p.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 8, 3, 2) });
            p.Controls.Add(c);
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
            tabConsult = new TabPage("Consultation / Medical Records"); tabDoctors = new TabPage("Doctors");
            tabAppts = new TabPage("Appointments"); tabs.TabPages.AddRange(new[] { tabPatients, tabConsult, tabDoctors, tabAppts });
            BuildPatientsTab(); BuildConsultTab();
            BuildDoctorsTab(); BuildAppointmentsTab();
        }
        private void BuildPatientsTab()
        {
            MakeGrid(dgvInventStatus, ("patient_code", "Patient ID", 15), ("full_name", "Full Name", 35),
                ("birth_date", "Birth Date", 15), ("last_visit", "Last Consultation", 20));
            dgvInventStatus.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenConsultation(); };
            txtSearch = new TextBox { Width = 200 };
            txtSearch.KeyDown += async (s, e) => { if (e.KeyCode != Keys.Enter) return; e.SuppressKeyPress = true; await LoadPatientsAsync(); };
            btnSearch = Btn("Search", 70, async () => await LoadPatientsAsync()); tabPatients.Controls.Add(dgvInventStatus);
            tabPatients.Controls.Add(Bar(Lbl("Patient name / ID:"), txtSearch, btnSearch,
                Btn("Clear", 60, async () => { txtSearch.Clear(); await LoadPatientsAsync(); }),
                Btn("Add Patient", 90, async () => await EditPatientAsync(null)),
                Btn("Edit Patient", 90, async () => await EditPatientAsync(dgvInventStatus.CurrentRow?.Tag as BsonDocument)),
                Btn("Open Consultation", 130, OpenConsultation)));
        }
        private void BuildConsultTab()
        {
            cboConsultDoctor = Combo(ComboBoxStyle.DropDown); // editable so older names still work
            cboConsultStatus = Combo(ComboBoxStyle.DropDown); // type your own, or pick one used before
            txtSymptoms = Multi(60); txtDiagnosis = Multi(60); txtNotes = Multi(70); txtRx = Multi(70); txtLab = Multi(70);
            var form = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 420,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(8)
            };
            AddField(form, "Doctor", cboConsultDoctor); AddField(form, "Status", cboConsultStatus);
            AddField(form, "Symptoms", txtSymptoms); AddField(form, "Diagnosis", txtDiagnosis);
            AddField(form, "Notes", txtNotes); AddField(form, "Prescriptions (one per line)", txtRx);
            AddField(form, "Lab requests (one per line)", txtLab);
            btnSaveConsult = Btn("Save Consultation", 380, async () => await SaveConsultationAsync()); btnSaveConsult.Height = 34;
            btnCancelEdit = Btn("Cancel Edit", 380, ResetConsultForm); btnCancelEdit.Visible = false;
            form.Controls.AddRange(new Control[] { btnSaveConsult, btnCancelEdit });
            lblPatient = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Padding = new Padding(6, 8, 0, 0),
                Font = new Font(Font, FontStyle.Bold),
                Text = "No patient selected – pick one in the Patients tab."
            };
            dgvHistory = MakeGrid(new DataGridView(), ("date", "Date", 18), ("status", "Status", 14),
                ("diagnosis", "Diagnosis", 34), ("symptoms", "Symptoms", 34));
            dgvHistory.CellDoubleClick += (s, e) => ShowConsultation(e.RowIndex); tabConsult.Controls.Add(dgvHistory);
            tabConsult.Controls.Add(Bar(Btn("Edit Selected", 100, EditSelectedConsultation),
                Btn("Change Status", 110, async () => await ChangeConsultStatusAsync()),
                Btn("View Details", 100, () => { if (dgvHistory.CurrentRow != null) ShowConsultation(dgvHistory.CurrentRow.Index); })));
            tabConsult.Controls.Add(lblPatient); tabConsult.Controls.Add(form);
        }
        private void BuildDoctorsTab()
        {
            dgvDoctors = MakeGrid(new DataGridView(), ("name", "Doctor", 35), ("specialty", "Specialty", 30),
                ("phone", "Phone", 20), ("status", "Status", 15));
            dgvDoctors.CellDoubleClick += async (s, e) => {
                if (e.RowIndex >= 0) await EditDoctorAsync(dgvDoctors.Rows[e.RowIndex].Tag as BsonDocument);
            };
            tabDoctors.Controls.Add(dgvDoctors);
            tabDoctors.Controls.Add(Bar(Btn("Add Doctor", 100, async () => await EditDoctorAsync(null)),
                Btn("Edit Doctor", 100, async () => await EditDoctorAsync(dgvDoctors.CurrentRow?.Tag as BsonDocument)),
                Btn("Activate / Deactivate", 150, async () => await ToggleDoctorAsync())));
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
                    var last = await Consultations.Find(Eq("patientId", p["_id"])).Sort(S.Descending("createdAt")).Limit(1).FirstOrDefaultAsync();
                    int i = dgvInventStatus.Rows.Add(Str(p, "patientCode"), Str(p, "fullName"), Fmt(p, "birthDate", "yyyy-MM-dd"),
                        last == null ? "-" : Fmt(last, "createdAt", fallback: "-"));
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
                var dtp = new DateTimePicker { Format = DateTimePickerFormat.Short, MaxDate = DateTime.Today };
                var born = !isNew && existing.GetValue("birthDate", BsonNull.Value).IsBsonDateTime
                    ? existing["birthDate"].ToUniversalTime().ToLocalTime().Date : DateTime.Today.AddYears(-30);
                dtp.Value = born > dtp.MaxDate ? dtp.MaxDate : (born < dtp.MinDate ? dtp.MinDate : born);
                bool ok = Prompt(isNew ? "Add Patient" : "Edit Patient", () => {
                    if (string.IsNullOrWhiteSpace(txtName.Text)) return "Full name is required.";
                    if (string.IsNullOrWhiteSpace(txtCode.Text)) return "Patient ID is required.";
                    return Exists(Patients, "patientCode", txtCode.Text.Trim(), existing) ? "That Patient ID is already used." : null;
                }, ("Patient ID", txtCode), ("Full name", txtName), ("Birth date", dtp), ("Phone", txtPhone), ("Address", txtAddress));
                if (!ok) return;
                var fields = new BsonDocument {
                    { "patientCode", txtCode.Text.Trim() }, { "fullName", txtName.Text.Trim() }, { "birthDate", dtp.Value.Date.ToUniversalTime() },
                    { "phone", txtPhone.Text.Trim() }, { "address", txtAddress.Text.Trim() }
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
                    if (_selectedPatient != null && _selectedPatient["_id"] == existing["_id"])
                    {
                        _selectedPatient = await Patients.Find(Eq("_id", existing["_id"])).FirstOrDefaultAsync();
                        ShowSelectedPatient();
                    }
                }
                await LoadPatientsAsync();
                await LoadAppointmentsAsync();
            });
        }
        private void ShowSelectedPatient() =>
            lblPatient.Text = $"Patient: {Str(_selectedPatient, "fullName")}  ({Str(_selectedPatient, "patientCode")})";

        // --------- Doctors ----------
        private Task LoadDoctorsAsync() => Run("loading doctors", async () => {
            var docs = await Doctors.Find(F.Empty).Sort(S.Ascending("name")).ToListAsync();
            dgvDoctors.Rows.Clear();
            foreach (var d in docs)
            {
                int i = dgvDoctors.Rows.Add(Str(d, "name"), Str(d, "specialty"), Str(d, "phone"), IsActive(d) ? "Active" : "Inactive");
                dgvDoctors.Rows[i].Tag = d;
            }
            var active = docs.Where(IsActive).Select(d => Str(d, "name")).Where(n => n.Length > 0).OrderBy(n => n).ToList();
            // appointment filter: active doctors + names already used; consultation form: active only
            Fill(cboDoctor, active.Union(await DistinctAsync(Appointments, "doctorName")).OrderBy(n => n), true);
            Fill(cboConsultDoctor, active, false);
        });
        private Task EditDoctorAsync(BsonDocument existing)
        {
            bool isNew = existing == null;
            return Run(isNew ? "adding doctor" : "editing doctor", async () => {
                var txtName = Box(isNew ? "Dr. " : Str(existing, "name"));
                var txtSpec = Box(isNew ? "" : Str(existing, "specialty"));
                var txtPhone = Box(isNew ? "" : Str(existing, "phone"));
                var chkActive = new CheckBox { Text = "Active", Checked = isNew || IsActive(existing) };
                bool ok = Prompt(isNew ? "Add Doctor" : "Edit Doctor", () => {
                    var name = txtName.Text.Trim();
                    if (name.Length == 0) return "Doctor name is required.";
                    return Exists(Doctors, "name", name, existing) ? "A doctor with that name already exists." : null;
                }, ("Name", txtName), ("Specialty", txtSpec), ("Phone", txtPhone), ("Status", chkActive));
                if (!ok) return;
                var fields = new BsonDocument {
                    { "name", txtName.Text.Trim() }, { "specialty", txtSpec.Text.Trim() },
                    { "phone", txtPhone.Text.Trim() }, { "isActive", chkActive.Checked }
                };
                if (isNew)
                {
                    fields.AddRange(Created());
                    await Doctors.InsertOneAsync(fields);
                }
                else
                {
                    await UpdateByIdAsync(Doctors, existing["_id"], fields);
                    // appointments / consultations store the doctor's name, so rename there too
                    var oldName = Str(existing, "name");
                    var newName = fields["name"].AsString;
                    if (oldName != newName) await SyncNameAsync(Eq("doctorName", oldName), "doctorName", newName);
                }
                await LoadDoctorsAsync();
                await LoadAppointmentsAsync();
            });
        }
        private Task ToggleDoctorAsync() => Run("updating doctor", async () => {
            var d = Pick(dgvDoctors, "doctor", "doctor");
            if (d == null) return;
            await UpdateByIdAsync(Doctors, d["_id"], new BsonDocument("isActive", !IsActive(d)));
            await LoadDoctorsAsync();
        });
        // suggestions come from what has actually been entered
        private Task LoadStatusesAsync() => Run("loading statuses", async () => {
            Fill(cboConsultStatus, await DistinctAsync(Consultations, "status"), false);
            Fill(cboStatus, await DistinctAsync(Appointments, "status"), true);
        });

        // --------- Consultations ----------
        private void ResetConsultForm()
        {
            _editingConsultId = null;
            foreach (var t in new[] { txtSymptoms, txtDiagnosis, txtNotes, txtRx, txtLab }) t.Clear();
            cboConsultStatus.Text = "";
            btnSaveConsult.Text = "Save Consultation";
            btnCancelEdit.Visible = false;
        }
        private async void OpenConsultation()
        {
            var p = Pick(dgvInventStatus, "patient", "patient");
            if (p == null) return;
            // don't carry an in-progress edit over to another patient
            if (_selectedPatient == null || _selectedPatient["_id"] != p["_id"]) ResetConsultForm();
            _selectedPatient = p;
            ShowSelectedPatient();
            tabs.SelectedTab = tabConsult;
            await LoadHistoryAsync();
        }
        private void EditSelectedConsultation()
        {
            var h = Pick(dgvHistory, "consultation record", "record");
            if (h == null) return;
            _editingConsultId = h["_id"];
            cboConsultDoctor.Text = Str(h, "doctorName");
            cboConsultStatus.Text = Str(h, "status");
            txtSymptoms.Text = Str(h, "symptoms");
            txtDiagnosis.Text = Str(h, "diagnosis");
            txtNotes.Text = Str(h, "notes");
            txtRx.Text = JoinArray(h, "prescriptions", Environment.NewLine);
            txtLab.Text = JoinArray(h, "labRequests", Environment.NewLine);
            btnSaveConsult.Text = "Update Consultation";
            btnCancelEdit.Visible = true;
        }
        private Task ChangeConsultStatusAsync() => Run("changing status", async () => {
            var h = Pick(dgvHistory, "consultation record", "record");
            if (h == null) return;
            var cbo = Combo(ComboBoxStyle.DropDown);
            cbo.Items.AddRange(cboConsultStatus.Items.Cast<object>().ToArray());
            cbo.Text = Str(h, "status");
            if (!Prompt("Change Consultation Status",
                () => string.IsNullOrWhiteSpace(cbo.Text) ? "Status is required." : null, ("Status", cbo))) return;
            await UpdateByIdAsync(Consultations, h["_id"], new BsonDocument("status", cbo.Text.Trim()));
            await LoadHistoryAsync();
            await LoadStatusesAsync();
        });
        private async Task SaveConsultationAsync()
        {
            if (_selectedPatient == null) { ShowInfo("Select a patient in the Patients tab first.", "No patient"); return; }
            if (string.IsNullOrWhiteSpace(txtSymptoms.Text) && string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                ShowInfo("Enter at least symptoms or a diagnosis.", "Missing data", MessageBoxIcon.Warning);
                return;
            }
            try
            {
                btnSaveConsult.Enabled = false;
                bool isEdit = _editingConsultId != null;
                var fields = new BsonDocument {
                    { "doctorName", cboConsultDoctor.Text.Trim() }, { "status", cboConsultStatus.Text.Trim() },
                    { "symptoms", txtSymptoms.Text.Trim() }, { "diagnosis", txtDiagnosis.Text.Trim() }, { "notes", txtNotes.Text.Trim() },
                    { "prescriptions", Lines(txtRx.Text) }, { "labRequests", Lines(txtLab.Text) }
                };
                if (isEdit)
                    await UpdateByIdAsync(Consultations, _editingConsultId, fields);
                else
                {
                    fields.AddRange(new BsonDocument {
                        { "clinicId", ClinicId }, { "patientId", _selectedPatient["_id"] }, { "patientName", Str(_selectedPatient, "fullName") },
                        { "recordedBy", _username }, { "recordedById", _userId }, { "createdAt", DateTime.UtcNow }
                    });
                    await Consultations.InsertOneAsync(fields);
                }
                ResetConsultForm();
                await LoadHistoryAsync();
                await LoadPatientsAsync(); // refresh "last consultation"
                await LoadStatusesAsync();
                ShowInfo(isEdit ? "Consultation updated." : "Consultation saved.", "Success");
            }
            catch (Exception ex) { ShowError("saving consultation", ex); }
            finally { btnSaveConsult.Enabled = true; }
        }
        private Task LoadHistoryAsync() => _selectedPatient == null ? Task.CompletedTask : Run("loading history", async () => {
            var history = await Consultations.Find(Eq("patientId", _selectedPatient["_id"])).Sort(S.Descending("createdAt")).ToListAsync();
            dgvHistory.Rows.Clear();
            foreach (var h in history)
                dgvHistory.Rows[dgvHistory.Rows.Add(Fmt(h, "createdAt"), Str(h, "status", "-"), Str(h, "diagnosis"), Str(h, "symptoms"))].Tag = h;
        });
        private void ShowConsultation(int rowIndex)
        {
            if (rowIndex < 0 || !(dgvHistory.Rows[rowIndex].Tag is BsonDocument h)) return;
            ShowInfo($"Date: {dgvHistory.Rows[rowIndex].Cells["date"].Value}\nDoctor: {Str(h, "doctorName")}\nStatus: {Str(h, "status", "-")}\n\n" +
                $"Symptoms: {Str(h, "symptoms")}\nDiagnosis: {Str(h, "diagnosis")}\nNotes: {Str(h, "notes")}\n\n" +
                $"Prescriptions:\n  - {JoinArray(h, "prescriptions", "\n  - ")}\n\n" +
                $"Lab requests:\n  - {JoinArray(h, "labRequests", "\n  - ")}\n\n" + $"Recorded by: {Str(h, "recordedBy")}", "Consultation details");
        }

        // --------- Appointments ----------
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
                case Keys.F2: OpenConsultation(); break;
                case Keys.F3: tabs.SelectedTab = tabAppts; break;
                case Keys.F4: tabs.SelectedTab = tabDoctors; break;
                case Keys.F5: btnRefresh_Click(sender, e); break;
                default: return;
            }
            e.Handled = true;
        }
    }
}