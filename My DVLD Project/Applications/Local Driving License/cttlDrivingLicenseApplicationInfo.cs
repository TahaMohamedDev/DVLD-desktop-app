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
using My_DVLD_Project.Applications.Controls;
using My_DVLD_Project.Global;
using My_DVLD_Project.Licenses.LocalLicenses;

namespace My_DVLD_Project.Applications.Local_Driving_License
{
    public partial class ctrlLocalDrivingLicenseApplication : UserControl
    {
        private int LDLAID = -1;
        private clsLocalDrivingLicenseApplication LocalApp;

        public int LocalAppID
        {
            get
            {
                return LDLAID;
            }
        }

        public bool ShowLicenseInfo { get; set; }

        public ctrlLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            //clsThemeManager.ApplyDarkTheme(this);
            ShowLicenseInfo = false;
        }

        public void ResetControl()
        {

            ctrlApplicationBasicInfo1._ResetControl();
            lblLocalDrivingLicenseApplicationID.Text = "[???]";
            lblAppliedFor.Text = "[???]";
            lblPassedTests.Text = "0";
            llShowLicenceInfo.Enabled = ShowLicenseInfo;

        }

        private void _LoadData()
        {
            ctrlApplicationBasicInfo1.LoadApplicationInfo(LocalApp.AppID);

            lblLocalDrivingLicenseApplicationID.Text = LDLAID.ToString();

            clsLicenseClass licenseClass = clsLicenseClass.Find((clsLicenseClass.enLicenseClass)LocalApp.LicenseClassID);
            if (licenseClass != null)
                lblAppliedFor.Text = licenseClass.ClassName;
            else
            {
                MessageBox.Show("Something went wrong try again!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetControl();
                return;
            }

            lblPassedTests.Text = clsLocalDrivingLicenseApplication.NumberOfPassedTests(LDLAID).ToString();

        }

        public void LoadLocalApplicationInfoByLocalApplicationID(int LDLAID)
        {
            ResetControl();

            this.LDLAID = LDLAID;
            LocalApp = clsLocalDrivingLicenseApplication.FindByLDLAID(LDLAID);

            if (LocalApp == null)
            {
                MessageBox.Show("No Local Application With ID [" + LDLAID + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LoadData();
        }

        public void LoadLocalApplicationInfoByApplicationID(int ApplicationID)
        {
            ResetControl();


            LocalApp = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);

            this.LDLAID = LocalApp.LDLAID;

            if (LocalApp == null)
            {
                MessageBox.Show("No Application With ID [" + ApplicationID + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LoadData();
        }

        private void ctrlLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {


        }

        private void llShowLicenceInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int LicenseID = LocalApp.GetActiveLicenseID();

            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);

            frm.ShowDialog();
        }
    }
}
