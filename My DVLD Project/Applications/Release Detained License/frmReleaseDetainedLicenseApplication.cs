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

namespace My_DVLD_Project.Applications.Release_Detained_License
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {
        private int _LicenseID;
        private int _ReleaseApplicationID;

        public frmReleaseDetainedLicenseApplication(int LicenseID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _LicenseID = LicenseID;

            ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(_LicenseID);
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
        }

        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _LicenseID = -1;
        }

        private void frmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            //llShowLicenseInfo.Enabled = false;
            //btnRelease.Enabled = false;
        }

        private void frmReleaseDetainedLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;

            if(_LicenseID == -1)
            {
                return;
            }

            llShowLicenseHistory.Enabled = _LicenseID != -1;
            lblLicenseID.Text = _LicenseID.ToString();
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees.ToString();
            lblFineFees.Text = clsDetainedLicense.FindByLicenseID(_LicenseID).FineFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = clsCurrentUser.CurrentUser.Username;

            // check if the license is really detained

            if (!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("The License is not Detained Choose another one!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            lblDetainID.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            btnRelease.Enabled = true;

        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure you want to Release this License" , "Question" , MessageBoxButtons.YesNo , MessageBoxIcon.Question) 
                == DialogResult.No)
            {
                return;
            }

            if(!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(clsCurrentUser.CurrentUser.UserID , ref _ReleaseApplicationID))
            {
                MessageBox.Show("Failed To Release this License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationID.Text = _ReleaseApplicationID.ToString();
            MessageBox.Show("License Released Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            llShowLicenseInfo.Enabled = true;
            btnRelease.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(_LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);

                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("something went wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPerosnLicenseHistory frm = new frmShowPerosnLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
