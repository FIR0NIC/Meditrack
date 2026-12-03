using System;
using System.Windows.Forms;

namespace MediTrack.Admin
{
    // BaseForm (not Form) gives us the custom title bar, session checks and logout handling,
    // the same as ManageUsers and AdminDashboard.
    public partial class Reports : BaseForm
    {
        // readonly = set once in the constructor and never changed afterwards.
        private readonly string _username, _companyName, _companyId, _userId, _sessionToken;

        // The dashboard passes in who is logged in, so this form knows the user and the company.
        public Reports(string username, string companyName, string userId, string sessionToken)
        {
            InitializeComponent();

            // Our form has no Windows border, so this makes the navy bar draggable and makes "x" close it.
            InitializeTitleBar(closeButton, titleBar, titleLabel);

            _username = username;
            _companyName = companyName;
            _userId = userId;
            _sessionToken = sessionToken;

            // Every report must only show THIS company's data, so we look up its ID once here.
            _companyId = CompanyService.GetCompanyId(companyName);

            // Same two lines as ManageUsers: BaseForm keeps checking the session is still valid,
            // and uses the company ID later for audit logging.
            SetUserContext(_username, _userId, _sessionToken);
            SetUserContext(_username, _companyId);

            lblAdminName.Text = $"{_username} | Admin";
            titleLabel.Text = $"{_companyName} ";

            // Wiring the Back button here means no extra designer step.
            btnBack.Click += (s, e) => GoBack();
        }

        private void GoBack()
        {
            // Tells BaseForm "we are only switching screens", so it doesn't treat the
            // hidden form as the app closing. Same order as ManageUsers.
            SetNavigating(true);
            new AdminDashboard(_username, _companyName, _userId, _sessionToken).Show();
            Hide();
        }
    }
}