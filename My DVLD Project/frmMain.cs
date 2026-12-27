using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using My_DVLD_Project.Applications.ApplicationTypes;
using My_DVLD_Project.Applications.International_Licenses;
using My_DVLD_Project.Applications.Local_Driving_License;
using My_DVLD_Project.Applications.Release_Detained_License;
using My_DVLD_Project.Applications.Renew_Local_License;
using My_DVLD_Project.Applications.Replace_Lost_Or_Damaged_License;
using My_DVLD_Project.Drivers;
using My_DVLD_Project.Global;
using My_DVLD_Project.Licenses.Detain_License;
using My_DVLD_Project.Login;
using My_DVLD_Project.Tests.TestTypes;
using My_DVLD_Project.Users;

namespace My_DVLD_Project
{
    public partial class frmMain : Form
    {
        private frmLoginScreen _LoginScreen;

        private void ApplayDarkThemeInMain()
        {
            menuStrip1.BackColor = Color.FromArgb(18, 18, 18);
            menuStrip1.ForeColor = Color.White;

            menuStrip1.Font = new Font("Segoe UI Semibold", 12F);

            menuStrip1.Padding = new Padding(20, 10, 0, 10);
            menuStrip1.AutoSize = false;
            menuStrip1.Height = 90;

            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.ImageScaling = ToolStripItemImageScaling.None;

                // النص تحت الأيقونة
                item.TextImageRelation = TextImageRelation.ImageBeforeText;

                // توسيط
                item.TextAlign = ContentAlignment.MiddleCenter;

                // مسافات
                item.Padding = new Padding(15, 5, 15, 5);
                item.Margin = new Padding(10, 0, 10, 0);

                item.ForeColor = Color.White;
            }


        }

        public frmMain(frmLoginScreen loginScreen)
        {
            InitializeComponent();

            _LoginScreen = loginScreen;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPeople frm = new frmListPeople();


            frm.ShowDialog();


        }

        private void accountSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers frm = new frmListUsers();

            frm.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserInfo frm = new frmShowUserInfo(clsCurrentUser.CurrentUser.UserID);

            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsCurrentUser.CurrentUser.UserID);

            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsCurrentUser.CurrentUser = null;

            _LoginScreen.Show();

            this.Close();

        }

        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes frm = new frmListApplicationTypes();

            frm.ShowDialog();
        }

        private void manageTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestTypes frm = new frmListTestTypes();

            frm.ShowDialog();
        }

        private void localDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm = new frmListLocalDrivingLicenseApplications();

            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();

            frm.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm = new frmListDrivers();

            frm.ShowDialog();

            
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicense frm = new frmRenewLocalDrivingLicense();
            frm.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.Show();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm = new frmListLocalDrivingLicenseApplications();

            frm.ShowDialog();

        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();

            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();

            frm.ShowDialog();
        }

        private void manageDetainToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();

            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();

            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();

            frm.ShowDialog();
        }

        private void internationalLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicesnseApplications frm = new frmListInternationalLicesnseApplications();

            frm.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
        }

    }
}
