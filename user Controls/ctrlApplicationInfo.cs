using DVLDBussnissLayer;
using System;
using System.Windows.Forms;

namespace DVLD.user_Controls
{
    public partial class ctrlApplicationInfo : UserControl
    {
        private int _ApplicationID = -1;
        private clsApplication _Application;
        public int ApplicationID { get { return _ApplicationID; }  }
        public ctrlApplicationInfo()
        {
            InitializeComponent();
        }
        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplication.FindBaseApplication(ApplicationID);
            if (_Application == null)
            {
                ResetApplicationInfo();
                MessageBox.Show("Error", "No Application With This ID Exists", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _ApplicationID = ApplicationID;
            _FillApplicatoinInfoIntoTheForm();
        }
        public void ResetApplicationInfo()
        {
            lblApplicationID.Text = "?????";
            lblApplicationType.Text = "?????";
            lblCreatedByUserID.Text = "?????";
            lblStatus.Text = "?????";
            lblFees.Text = "?????";
            lblStatusDate.Text = "?????";
            lblDate.Text = "?????";
            

        }
        private void _FillApplicatoinInfoIntoTheForm()
        {

            lblApplicationID.Text = ApplicationID.ToString();
            lblApplicationType.Text = _Application.ApplicationTypeInfo.Title.ToString();
            lblCreatedByUserID.Text = _Application.CreatedByUserID.ToString();
            lblStatus.Text = _Application.ApplicationState.ToString();
            lblFees.Text = _Application.PaidFees.ToString();
            lblStatusDate.Text =_Application.LastStatusDate.ToString();
            lblDate.Text =_Application.ApplicationDate.ToString();
        }
        private void ctrlApplicationInfo_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
