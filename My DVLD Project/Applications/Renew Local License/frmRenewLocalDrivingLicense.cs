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

namespace My_DVLD_Project.Applications.Renew_Local_License
{
    public partial class frmRenewLocalDrivingLicense : Form
    {
        private int _NewLicenseID;

        public frmRenewLocalDrivingLicense()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void frmRenewLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            btnRenewLicense.Enabled = false;
            llShowLicenseInfo.Enabled = false;

            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = clsCurrentUser.CurrentUser.Username;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null)
            {
                MessageBox.Show("Choose a License First !", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmShowPerosnLicenseHistory frm = new frmShowPerosnLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonInfo.PersonID);

            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null)
            {
                MessageBox.Show("Choose a License First !", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);

            frm.ShowDialog();
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.RenewLicense(txtNotes.Text.Trim() , clsCurrentUser.CurrentUser.UserID);

            if(NewLicense != null)
            {
                MessageBox.Show("License Renewed successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _NewLicenseID = NewLicense.LicenseID;
                lblRenewedLicenseID.Text = _NewLicenseID.ToString();
                lblApplicationID.Text = NewLicense.ApplicationID.ToString();

                llShowLicenseInfo.Enabled = true;
                btnRenewLicense.Enabled = false;
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;

                return;
            }
            else
            {
                MessageBox.Show("Failed to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;

            }

        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected_1(int obj)
        {
            int OldLicenseID = obj;

            if (OldLicenseID == -1)
            {
                return;
            }

            llShowLicenseHistory.Enabled = (OldLicenseID != -1);


            decimal ApplicationFees = clsApplicationType.Find(2).ApplicationFees;
            lblApplicationFees.Text = ApplicationFees.ToString();

            float LicenseFees = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClassInfo.Fees;
            lblLicenseFees.Text = LicenseFees.ToString();

            txtNotes.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Notes;

            lblOldLicenseID.Text = ctrlDriverLicenseInfoWithFilter1.LicenseID.ToString();

            lblExpirationDate.Text = DateTime.Now.AddYears(ctrlDriverLicenseInfoWithFilter1.
                SelectedLicenseInfo.LicenseClassInfo.DefaultValidityLength).ToShortDateString();


            float TotalFees = (float)ApplicationFees + LicenseFees;
            lblTotalFees.Text = TotalFees.ToString();


            if (!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("the license will expire in {" + ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.ExpirationDate + "}", "Stop",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                btnRenewLicense.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                return;
            }

            if(!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("the license is not Active!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                return;

            }

            btnRenewLicense.Enabled = true;


        }

        private void frmRenewLocalDrivingLicense_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtLicenseIDFocus();

        }
    }
}
