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
            if(_TestAppointment == null )
            {
                return;
            }
            _TestAppointmentID=TestAppointmentID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_TestAppointment.LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication == null)
                return;
            _LocalDrivingLicenseApplicationID =_TestAppointment.LocalDrivingLicenseApplicationID;
            
           






        }
    }
}
