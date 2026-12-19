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
        public frmTestAppointments()
        {
            InitializeComponent();
        }
        public frmTestAppointments(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            ctrlLocalDrivingLicenseFullInfo1.LoadApplicationInfo(localDrivingLicenseApplicationID);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddEditTestAppointment frm=new frmAddEditTestAppointment();
            frm.Show();
        }
    }
}
