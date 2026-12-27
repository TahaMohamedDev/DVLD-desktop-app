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

namespace My_DVLD_Project.Licenses
{
    public partial class frmIssueLocalDrivingLicense : Form
    {
        private int _LocalAppID;
        private clsLocalDrivingLicenseApplication _LocalApp;

        public frmIssueLocalDrivingLicense(int LocalAppID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _LocalAppID = LocalAppID;
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            int LicenseID = _LocalApp.IssueLicenseForTheFirstTime(txtNotes.Text.Trim(), clsCurrentUser.CurrentUser.UserID);


            if (LicenseID != -1)
            {
                MessageBox.Show("License Issued Successfully with License ID = " + LicenseID.ToString(),
                    "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("License Was not Issued ! ",
                 "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void frmIssueLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            if(_LocalAppID == -1)
            {
                MessageBox.Show("there is something wrong with the application", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
            }

            _LocalApp = clsLocalDrivingLicenseApplication.FindByLDLAID(_LocalAppID);

            if(_LocalApp == null)
            {
                MessageBox.Show("there is something wrong with the application", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
            }

            if(!_LocalApp.PassedAllTests())
            {
                MessageBox.Show("person must pass all tests first !...", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
            }

            int LicenseID = _LocalApp.GetActiveLicenseID();

            if(LicenseID != -1)
            {
                MessageBox.Show("Person already has License before with License ID=" + LicenseID.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }


            ctrlLocalDrivingLicenseApplication1.LoadLocalApplicationInfoByLocalApplicationID(_LocalAppID);
        }

    }
}
