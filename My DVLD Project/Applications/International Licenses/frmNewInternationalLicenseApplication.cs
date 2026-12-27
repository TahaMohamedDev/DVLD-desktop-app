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
using My_DVLD_Project.Licenses.InternationalLicenses;

namespace My_DVLD_Project.Applications.International_Licenses
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        private int _InternationalLicenseID;
        private clsInternationalLicense _InternationalLicenseInfo;

        private int _LocalLicenseID;

        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            btnIssueLicense.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private void frmNewInternationalLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LocalLicenseID = obj;

            if (_LocalLicenseID == -1)
                return;

            llShowLicenseHistory.Enabled = _LocalLicenseID != -1;

            if(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClassInfo.ID != clsLicenseClass.enLicenseClass.OrdinaryDriving)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("License is not Active Choose another one", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("this License is Detained , Release it First", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            int ActiveInternaionalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverID);

            if (ActiveInternaionalLicenseID != -1)
            {
                MessageBox.Show("Person already have an active international license with ID = " + ActiveInternaionalLicenseID.ToString(), "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llShowLicenseInfo.Enabled = true;
                _InternationalLicenseID = ActiveInternaionalLicenseID;
                btnIssueLicense.Enabled = false;
                return;
            }


            btnIssueLicense.Enabled = true;

            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees.ToString();
            lblLocalLicenseID.Text = _LocalLicenseID.ToString();
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString();
            lblCreatedByUser.Text = clsCurrentUser.CurrentUser.Username;

        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to Issue the international license" , "Question" , MessageBoxButtons.YesNo , MessageBoxIcon.Question)
                == DialogResult.No)
            {
                return;
            }

            _InternationalLicenseInfo = new clsInternationalLicense();

            // Base Application

            _InternationalLicenseInfo.ApplicantPersonID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            _InternationalLicenseInfo.ApplicationDate = DateTime.Now;
            _InternationalLicenseInfo.ApplicationStatus = clsApplication.enAppStatus.Completed;
            _InternationalLicenseInfo.LastStatusDate = DateTime.Now;
            _InternationalLicenseInfo.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;
            _InternationalLicenseInfo.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;


            _InternationalLicenseInfo.DriverID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverID;
            _InternationalLicenseInfo.LocalLicenseID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseID;
            _InternationalLicenseInfo.IssueDate = DateTime.Now;
            _InternationalLicenseInfo.ExpirationDate = DateTime.Now.AddYears(1);

            _InternationalLicenseInfo.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;


            if (!_InternationalLicenseInfo.Save())
            {
                MessageBox.Show("Failed to save try again later!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _InternationalLicenseID = _InternationalLicenseInfo.InternationalLicenseID;

            MessageBox.Show("License Issued Successfully Your ID = " + _InternationalLicenseID.ToString(), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblApplicationID.Text = _InternationalLicenseInfo.AppID.ToString();
            lblInternationalLicenseID.Text = _InternationalLicenseID.ToString();

            llShowLicenseInfo.Enabled = true;
            btnIssueLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_InternationalLicenseID);

            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPerosnLicenseHistory frm = new frmShowPerosnLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);

            frm.ShowDialog();
        }
    }
}
