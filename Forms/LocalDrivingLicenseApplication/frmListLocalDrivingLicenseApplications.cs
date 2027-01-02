using DVLD.Forms.Application_Types;
using DVLD.Forms.TestAppointments;
using DVLDBussnissLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DVLD.Forms.LocalDrivingLicenseApplication
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private static DataTable _dtLocalDrivingLicenseApplicationsAll= clsLocalDrivingLicenseApplication.GetApplicationInfo();
        private static DataTable _dtLocalDrivingLicenseApplications = _dtLocalDrivingLicenseApplicationsAll.DefaultView.ToTable(false, "LocalDrivingLicenseApplicationID", "ClassName", "NationalNumber", "FullName", "ApplicationDate", "PassedTests", "ApplicationState");

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            dgvLocalDrivingLicenseApplications.DataSource = _dtLocalDrivingLicenseApplications;
            lblNumberOfRecords.Text = _dtLocalDrivingLicenseApplications.Rows.Count.ToString();
            //cmbxFitlerItems.SelectedIndex = 0;
            if (dgvLocalDrivingLicenseApplications.Rows.Count > 0)
            {
                
                    dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.ApplicationID";
                    dgvLocalDrivingLicenseApplications.Columns[0].Width = 110;

                    dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "License Class";
                    dgvLocalDrivingLicenseApplications.Columns[1].Width = 110;

                    dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National Number";
                    dgvLocalDrivingLicenseApplications.Columns[2].Width = 110;

                    dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                    dgvLocalDrivingLicenseApplications.Columns[3].Width = 120;

                    dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                    dgvLocalDrivingLicenseApplications.Columns[4].Width = 120;

                    dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Tests";
                    dgvLocalDrivingLicenseApplications.Columns[5].Width = 120;

                    dgvLocalDrivingLicenseApplications.Columns[6].HeaderText = "Application State";
                    dgvLocalDrivingLicenseApplications.Columns[6].Width = 120;

                    

                
            }
        }

       
        private void _RefreshApplicatoinsList()
        {
            _dtLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetApplicationInfo();

            dgvLocalDrivingLicenseApplications.DataSource = _dtLocalDrivingLicenseApplications;
            lblNumberOfRecords.Text = _dtLocalDrivingLicenseApplications.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void cbFilterItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            switch (cbFilterItems.SelectedText)
            {
                case "None":
                    txtFilterValue.Visible = false;
                   
                    cbStateValues.Visible = false;
                    break;
                case "State":
                    txtFilterValue.Visible = false;
                   
                    cbStateValues.Visible = true; break;
                
                default:
                    txtFilterValue.Visible = true;
                    cbStateValues.Visible = false;
                    break;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            //None
            //    L.D.L.ApplicationID
            //    National Number
            //    Full Name
            //    Status
            string FilterColumn="";
            switch (cbFilterItems.SelectedText)
            {
                case "L.D.L.ApplicationID":
                    FilterColumn = "L.D.L.ApplicationID"; break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "National Number":
                    FilterColumn = "NationalNumber";
                    break;

                default:
                    _dtLocalDrivingLicenseApplications.DefaultView.RowFilter ="";
                    return;
                    

            }
            if(FilterColumn== "L.D.L.ApplicationID")
                _dtLocalDrivingLicenseApplications.DefaultView.RowFilter=string.Format("[{0}]={1}",FilterColumn,txtFilterValue.Text.Trim());
            else
                _dtLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] Like '{1}%'", FilterColumn, txtFilterValue.Text.Trim());


        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterItems.Text == "L.D.L.ApplicationID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication.Delete(Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value));

        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Localid = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            clsLocalDrivingLicenseApplication clsLocalDrivingLicenseApplication=clsLocalDrivingLicenseApplication.Find(Localid);

            if(clsLocalDrivingLicenseApplication.Cancel())
            {
                MessageBox.Show("Success","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                _RefreshApplicatoinsList();
            }

           

        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Localid = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frmTestAppointments frmTestAppointments = new frmTestAppointments(Localid,clsTestType.enTestType.VisionTest);
            frmTestAppointments.ShowDialog();
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int Localid = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frmTestAppointments frmTestAppointments = new frmTestAppointments(Localid, clsTestType.enTestType.WrittenTest);
            frmTestAppointments.ShowDialog();
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int Localid = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frmTestAppointments frmTestAppointments = new frmTestAppointments(Localid, clsTestType.enTestType.StreetTest);
            frmTestAppointments.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int Localid = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            clsLocalDrivingLicenseApplication clsLocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(Localid);



            string ApplicationState = dgvLocalDrivingLicenseApplications.CurrentRow.Cells["ApplicationState"].Value.ToString();
            int PassedTests=Convert.ToInt32( dgvLocalDrivingLicenseApplications.CurrentRow.Cells["PassedTests"].Value);
            deleteApplicationToolStripMenuItem.Enabled = ApplicationState != "Completed" ? true : false;
            editApplicationToolStripMenuItem.Enabled = ApplicationState != "New" ? false : true;
            cancelApplicationToolStripMenuItem.Enabled = (ApplicationState == "Cancelled"
                || ApplicationState == "Completed") ? false : true ;

            takeTestToolStripMenuItem.Enabled= (ApplicationState == "Cancelled"
                || ApplicationState == "Completed"|| PassedTests==3) ? false : true;

            schedulevisionTestToolStripMenuItem.Enabled = PassedTests == 0 ? true : false;
            scheduleWrittenTestToolStripMenuItem.Enabled = PassedTests == 1 ? true : false;
            scheduleStreetTestToolStripMenuItem.Enabled = PassedTests == 2 ? true : false;
            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled= (PassedTests == 3 && ApplicationState == "New") ? true : false;
            showLicenseToolStripMenuItem.Enabled = ApplicationState == "Completed" ? true : false;
        }
    }
}
