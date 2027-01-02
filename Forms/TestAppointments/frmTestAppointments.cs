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
    public partial class frmTestAppointments : Form
    {
        private int _LocalDrivingLicenseApplicationID;
        private clsTestType _TestTypeInfo;
        private static DataTable _dtAllAppointments;

        public frmTestAppointments()
        {
            InitializeComponent();
        }
        public frmTestAppointments(int localDrivingLicenseApplicationID, clsTestType.enTestType testtypeid)
        {
            InitializeComponent();
            _TestTypeInfo = clsTestType.FindTestTypeByID((int)testtypeid);
            if (_TestTypeInfo == null)
            {
                return;
            }
            lblTitle.Text = _TestTypeInfo.TestTypeName;
            _LocalDrivingLicenseApplicationID =localDrivingLicenseApplicationID;
            
            ctrlLocalDrivingLicenseFullInfo1.LoadApplicationInfo(localDrivingLicenseApplicationID);
            _RefreshAppointmentsList();
        }
        private void _RefreshAppointmentsList()
        {
            int x = (int)_TestTypeInfo.TestTypeID;
            _dtAllAppointments = clsTestAppointment.GetTestAppointmentsInfo(_LocalDrivingLicenseApplicationID,(int)_TestTypeInfo.TestTypeID);
            dgvAppointments.DataSource = _dtAllAppointments;
            lblNumberOfRecordsResult.Text = _dtAllAppointments.Rows.Count.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddEditTestAppointment frm=new frmAddEditTestAppointment(_LocalDrivingLicenseApplicationID,_TestTypeInfo.TestTypeID);
            frm.Show();
            _RefreshAppointmentsList();
        }

        private void EditAppointment_Click(object sender, EventArgs e)
        {
            frmAddEditTestAppointment frm = new frmAddEditTestAppointment(_LocalDrivingLicenseApplicationID, _TestTypeInfo.TestTypeID, (int)dgvAppointments.CurrentRow.Cells[0].Value);
            frm.Show();
            _RefreshAppointmentsList();
        }

        private void TakeTest_Click(object sender, EventArgs e)
        {
            frmTakeTest frm = new frmTakeTest((int)dgvAppointments.CurrentRow.Cells[0].Value);
            frm.Show();
        }
    }
}
