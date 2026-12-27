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
            clsTestAppointment testappoinment=new clsTestAppointment();
            testappoinment.AppointmentDate = dtpAppointmentDate.Value;
            testappoinment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseAppID;
            testappoinment.TestTypeID =(int) _TestTypeInfo.TestTypeID;
            testappoinment.CreatedByUserID = clsGlobalProjectSettings.CurrentUserId;
            testappoinment.PaidFees = _TestTypeInfo.TestTypeFees;
            if(testappoinment.Save())
            {
                MessageBox.Show("Data was saved Succesfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else
            {
                MessageBox.Show("Save Data Was Faild", "Faild", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

            }
        }
    }
}
