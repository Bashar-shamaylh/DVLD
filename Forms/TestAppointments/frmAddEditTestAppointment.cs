using DVLDBussnissLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Forms.TestAppointments
{
    public partial class frmAddEditTestAppointment : Form
    {
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApp;
        private int _LocalDrivingLicenseAppID = -1;
        public int LocalDrivingLicenseAppID { get { return _LocalDrivingLicenseAppID; } }
        private clsTestType _TestTypeInfo;
        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID=-1;

        public frmAddEditTestAppointment(int localDrivingLicenseApplicationID,clsTestType.enTestType testtypeid)
        {
            InitializeComponent();
            
            _TestTypeInfo = clsTestType.FindTestTypeByID((int)testtypeid);
            if(_TestTypeInfo==null)
            {
                return;
            }
            lblScheduleTestTitle.Text = _TestTypeInfo.TestTypeName;
            _LocalDrivingLicenseApp = clsLocalDrivingLicenseApplication.Find(localDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApp == null)
            {
                ResetFormInfo();
                MessageBox.Show("Error", "No Local Driving License Application With This ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LocalDrivingLicenseAppID = localDrivingLicenseApplicationID;
            _FillInfoIntoTheForm();
            if(Convert.ToInt32( lblTrial.Text)== 0)
            {
                grbRetakeTestInfo.Enabled = false;
            }
            
        }
        public frmAddEditTestAppointment(int localDrivingLicenseApplicationID, clsTestType.enTestType testtypeid,int TestID)
        {
            InitializeComponent();
           
            _TestTypeInfo = clsTestType.FindTestTypeByID((int)testtypeid);
            if (_TestTypeInfo == null)
            {
                return;
            }
            lblScheduleTestTitle.Text = _TestTypeInfo.TestTypeName;
            _LocalDrivingLicenseApp = clsLocalDrivingLicenseApplication.Find(localDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApp == null)
            {
                ResetFormInfo();
                MessageBox.Show("Error", "No Local Driving License Application With This ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LocalDrivingLicenseAppID = localDrivingLicenseApplicationID;
            _FillInfoIntoTheForm();
            if (Convert.ToInt32(lblTrial.Text) == 0)
            {
                grbRetakeTestInfo.Enabled = false;
            }
            _TestAppointmentID = TestID;
            _TestAppointment = clsTestAppointment.Find(TestID);
            if (_TestAppointment==null)
            {
                return;
            }
            if(_TestAppointment.IsLocked)
            {
                btnSave.Enabled = false;
                dtpAppointmentDate.Enabled = false;
            }
            

        }

        public void LoadApplicationInfo(int localDrivingApplicationID)
        {
            
        }
        private void _FillInfoIntoTheForm()
        {
            lblApplicationid.Text=_LocalDrivingLicenseApp.LocalDrivingLicenseApplicationID.ToString();
            lblClassType.Text=_LocalDrivingLicenseApp.LicenseClassInfo.ClassName.ToString();
            lblApplicantName.Text = _LocalDrivingLicenseApp.PersonInfo.FirstName + _LocalDrivingLicenseApp.PersonInfo.SecondName +
                _LocalDrivingLicenseApp.PersonInfo.ThirdName + _LocalDrivingLicenseApp.PersonInfo.LastName;
            lblTrial.Text = _LocalDrivingLicenseApp.GetNumberOfTestTrials(clsTestType.enTestType.VisionTest).ToString();
            lblApplicationFees.Text=_TestTypeInfo.TestTypeFees.ToString();
        }

        public void ResetFormInfo()
        {
            lblApplicationid.Text = "?????";
            lblClassType.Text = "?????";
            lblApplicantName.Text= "?????";
            lblTrial.Text = "?????";
            lblApplicationFees.Text= "?????";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(clsTestAppointment.DoesApplicationHaveAnActiveAppointment(_LocalDrivingLicenseAppID))
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;am
            }
            if(_TestAppointmentID==-1)
            {
                 _TestAppointment = new clsTestAppointment();
                _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseAppID;
                _TestAppointment.TestTypeID = (int)_TestTypeInfo.TestTypeID;
                _TestAppointment.CreatedByUserID = clsGlobalProjectSettings.CurrentUserId;
                _TestAppointment.PaidFees = _TestTypeInfo.TestTypeFees;
            }
            _TestAppointment.AppointmentDate = dtpAppointmentDate.Value;


            if (_TestAppointment.Save())
            {
                MessageBox.Show("Data was saved Succesfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Save Data Was Faild", "Faild", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

            }
        }
    }
}
