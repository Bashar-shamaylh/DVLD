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
    public partial class frmTakeTest : Form
    {
        private int _TestAppointmentID;
        private clsTestAppointment _TestAppointment;
        private int _LocalDrivingLicenseApplicationID;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        public frmTakeTest()
        {
            InitializeComponent();
        }
        public frmTakeTest(int TestAppointmentID)
        {

            InitializeComponent();

            
            _TestAppointment=clsTestAppointment.Find(TestAppointmentID);
            if(_TestAppointment == null||_TestAppointment.IsLocked )
            {
                return;
            }

            _TestAppointmentID=TestAppointmentID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_TestAppointment.LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication == null)
                return;
            _LocalDrivingLicenseApplicationID =_TestAppointment.LocalDrivingLicenseApplicationID;
            btnSave.Enabled = true;

            _FillInfoIntoTheForm();

        }
        private void _FillInfoIntoTheForm()
        {
            lblApplicationid.Text = _LocalDrivingLicenseApplicationID.ToString();
            lblClassType.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName.ToString();
            lblApplicantName.Text = _LocalDrivingLicenseApplication.PersonInfo.FirstName + _LocalDrivingLicenseApplication.PersonInfo.SecondName +
                _LocalDrivingLicenseApplication.PersonInfo.ThirdName + _LocalDrivingLicenseApplication.PersonInfo.LastName;
            lblTrial.Text = _LocalDrivingLicenseApplication.GetNumberOfTestTrials(clsTestType.enTestType.VisionTest).ToString();
            lblApplicationFees.Text = _TestAppointment.PaidFees.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            clsTest newTest=new clsTest();
            
            newTest.TestAppointmentID= _TestAppointment.TestAppointmentID;
            newTest.TestResult = rdoPass.Checked ? true : false;
            newTest.Notes = txtNotes.Text;
            newTest.CreatedByUserID = clsGlobalProjectSettings.CurrentUserId;
            if(newTest.Save())
            {
                _TestAppointment.IsLocked = true;
                _TestAppointment.Save();
                MessageBox.Show("Data was saved Succesfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Save Data Was Faild", "Faild", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

            }


        }
    }
}
