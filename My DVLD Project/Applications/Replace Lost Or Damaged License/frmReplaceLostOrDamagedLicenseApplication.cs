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

namespace My_DVLD_Project.Applications.Replace_Lost_Or_Damaged_License
{
    public partial class frmReplaceLostOrDamagedLicenseApplication : Form
    {
        private int NewLicenseID;
        private clsLicense.enIssueReason IssueReason;

        public frmReplaceLostOrDamagedLicenseApplication()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void frmReplaceLostOrDamagedLicenseApplication_Load(object sender, EventArgs e)
        {
            btnIssueReplacement.Enabled = false;
            llShowLicenseInfo.Enabled = false;

            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = clsCurrentUser.CurrentUser.Username;

            rbDamagedLicense.Checked = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure You Want to Replace this License" , "Question" , MessageBoxButtons.YesNo , MessageBoxIcon.Question) ==
                DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.
                    SelectedLicenseInfo.Replace(IssueReason ,clsCurrentUser.CurrentUser.UserID);


            if(NewLicense == null)
            {
                MessageBox.Show("Operation Is Failed ! ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();

            NewLicenseID = NewLicense.LicenseID;
            lblRreplacedLicenseID.Text = NewLicenseID.ToString();

            MessageBox.Show("Data Saved successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            llShowLicenseInfo.Enabled = true;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            btnIssueReplacement.Enabled = false;
            gbReplacementFor.Enabled = false;

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPerosnLicenseHistory frm = new frmShowPerosnLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonInfo.PersonID);

            frm.ShowDialog();

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (NewLicenseID == -1)
            {
                MessageBox.Show("choose a license first", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            frmShowLicenseInfo frm = new frmShowLicenseInfo(NewLicenseID);

            frm.ShowDialog();

        }

        private void frmReplaceLostOrDamagedLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int OldLicenseID = obj;

            if(OldLicenseID == -1)
            {
                return;
            }

            // fill

            lblOldLicenseID.Text = OldLicenseID.ToString();
            llShowLicenseHistory.Enabled = OldLicenseID != -1;

            // Check if it still active

            if(!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("The license is not Active !", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            btnIssueReplacement.Enabled = true;

        }

        private int _GetApplicationTypeID()
        {
            if (rbDamagedLicense.Checked)
                return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;
            else
                return (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Damaged License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).ApplicationFees.ToString();
            IssueReason = clsLicense.enIssueReason.ReplacementForDamage;
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Lost License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).ApplicationFees.ToString();
            IssueReason = clsLicense.enIssueReason.ReplacementForLost;
        }
    }
}
