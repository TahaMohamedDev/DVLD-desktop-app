using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Layer;
using My_DVLD_Project.Global;
using My_DVLD_Project.Licenses;
using My_DVLD_Project.Licenses.LocalLicenses;
using My_DVLD_Project.Tests;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace My_DVLD_Project.Applications.Local_Driving_License
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        DataTable dtListLocalApplications;
        DataView vwListApplications;
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void _HandleDGV()
        {
            if (dgvLocalDrivingLicenseApplications.Rows.Count > 0)
            {
                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 110;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Class Name";
                dgvLocalDrivingLicenseApplications.Columns[1].Width = 310;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
                dgvLocalDrivingLicenseApplications.Columns[2].Width = 110;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width = 310;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "App Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Test";
                dgvLocalDrivingLicenseApplications.Columns[5].Width = 110;

                dgvLocalDrivingLicenseApplications.Columns[6].HeaderText = "Status";
                dgvLocalDrivingLicenseApplications.Columns[6].Width = 110;

            }

        }

        private void _Refresh()
        {
            dtListLocalApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            vwListApplications = dtListLocalApplications.DefaultView;


            dgvLocalDrivingLicenseApplications.DataSource = vwListApplications;

            _HandleDGV();
            _RecordsCount();
            cbFilterBy.SelectedIndex = 0;
        }

        private void _RecordsCount()
        {
            lblRecordsCount.Text = dgvLocalDrivingLicenseApplications.RowCount.ToString();
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = cbFilterBy.SelectedIndex != 0;
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text == "")
                vwListApplications.RowFilter = "";

            switch (cbFilterBy.SelectedIndex)
            {
                case 0: // None
                    {
                        vwListApplications.RowFilter = "";
                        break;
                    }
                case 1: // L.D.L.AppID
                    {
                        if (int.TryParse(txtFilterValue.Text, out int ID))
                        {
                            vwListApplications.RowFilter = $"LocalDrivingLicenseApplicationID = {ID}";
                        }
                        break;
                    }
                case 2: // NationalNo
                    {
                        vwListApplications.RowFilter = $"NationalNo LIKE '{txtFilterValue.Text}%'";
                        break;
                    }
                case 3: // Full Name
                    {
                        vwListApplications.RowFilter = $"FullName LIKE '{txtFilterValue.Text}%'";
                        break;
                    }
                case 4: // status
                    {
                        vwListApplications.RowFilter = $"Status LIKE '{txtFilterValue.Text}%'";
                        break;
                    }
                default:
                    break;
            }

            _RecordsCount();

            //_Refresh();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && cbFilterBy.SelectedIndex == 1;
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
            _Refresh();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _Refresh();

        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value , clsTestType.enTestType.VisionTest);
            frm.ShowDialog();
            _Refresh();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _Refresh();
        }

        private void DeleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;


            clsLocalDrivingLicenseApplication LocalApp = 
                clsLocalDrivingLicenseApplication.FindByLDLAID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            if(LocalApp != null)
            {

                if (LocalApp.Delete())
                {
                    MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _Refresh();
                }
                else
                {
                    MessageBox.Show("Could not delete application, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Something went wrong please try again later!.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelApplicaitonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            clsLocalDrivingLicenseApplication LocalApp = 
                clsLocalDrivingLicenseApplication.FindByLDLAID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            if(LocalApp != null)
            {
                if(LocalApp.Cancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _Refresh();
                }
                else
                {
                    MessageBox.Show("Could not cancel application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Something went wrong please try again later!.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.WrittenTest);
            frm.ShowDialog();
            _Refresh();

        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.StreetTest);
            frm.ShowDialog();
            _Refresh();

        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueLocalDrivingLicense frm = new frmIssueLocalDrivingLicense((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _Refresh();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = -1;

            clsLocalDrivingLicenseApplication LocalApp = clsLocalDrivingLicenseApplication.
                FindByLDLAID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);


            if(LocalApp != null)
            {
                LicenseID = LocalApp.GetActiveLicenseID();
            }

            if(LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
                _Refresh();
            }

            else
            {
                MessageBox.Show("something went wrong", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = -1;

            PersonID = clsPerson.Find((string)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[2].Value).PersonID;

            if(PersonID != -1)
            {
                frmShowPerosnLicenseHistory frm = new frmShowPerosnLicenseHistory(PersonID);
                frm.ShowDialog();

                _Refresh();
            }
            else
            {
                MessageBox.Show("something went wrong", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }


        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            if (dgvLocalDrivingLicenseApplications.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication =
                clsLocalDrivingLicenseApplication.FindByLDLAID(localDrivingLicenseApplicationID);

            if (localDrivingLicenseApplication == null)
            {
                e.Cancel = true;
                return;
            }

            int totalPassedTests = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[5].Value;
            bool licenseExists = localDrivingLicenseApplication.IsLicenseIssued();
            bool isAppNew = (localDrivingLicenseApplication.ApplicationStatus == clsApplication.enAppStatus.New);

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (totalPassedTests == 3) && !licenseExists;

            showLicenseToolStripMenuItem.Enabled = licenseExists;

            editToolStripMenuItem.Enabled = isAppNew && !licenseExists;
            CancelApplicaitonToolStripMenuItem.Enabled = isAppNew;
            DeleteApplicationToolStripMenuItem.Enabled = isAppNew;

            bool passedVisionTest = localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest);
            bool passedWrittenTest = localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
            bool passedStreetTest = localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);

            ScheduleTestsMenue.Enabled = isAppNew && !licenseExists && (totalPassedTests < 3);

            if (ScheduleTestsMenue.Enabled)
            {
                scheduleVisionTestToolStripMenuItem.Enabled = !passedVisionTest;

                scheduleWrittenTestToolStripMenuItem.Enabled = passedVisionTest && !passedWrittenTest;

                scheduleStreetTestToolStripMenuItem.Enabled = passedVisionTest && passedWrittenTest && !passedStreetTest;
            }
        }
    }
    
}
