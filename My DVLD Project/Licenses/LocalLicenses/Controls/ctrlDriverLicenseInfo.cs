using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Layer;
using My_DVLD_Project.Global;
using My_DVLD_Project.Properties;

namespace My_DVLD_Project.Licenses.LocalLicenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID;
        private clsLicense _License;

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        public int LicenseID
        {
            get
            {
                return _LicenseID;
            }
        }

        public clsLicense SelectedLicenseInfo
        {
            get
            {
                return _License;
            }
        }

        private void _HandlePersonImage()
        {
            if(string.IsNullOrEmpty(_License.DriverInfo.PersonInfo.ImagePath))
            {
                pbPersonImage.Image = _License.DriverInfo.PersonInfo.Gender == 0 ? Resources.Male_512 : Resources.Female_512;
            }
            else
            {
                pbPersonImage.ImageLocation = _License.DriverInfo.PersonInfo.ImagePath;
            }

        }
        
        private void _LoadData()
        {

            lblClass.Text = _License.LicenseClassInfo.ClassName;
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;

            lblIssueDate.Text = _License.IssueDate.ToShortDateString().ToString();
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes ;

            lblIsActive.Text = _License.IsActive ? "Yes" : "No";

            lblGendor.Text = _License.DriverInfo.PersonInfo.Gender == 0 ? "Male" : "Female";
            _HandlePersonImage();

            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString().ToString();
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToShortDateString().ToString();

            // until we rich there
            lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";


        }

        public void LoadDriverLicenseInfo(int LicenseID)
        {
            if(LicenseID == -1 )
            {
                MessageBox.Show("No License With LicenseID {" + LicenseID + "}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LicenseID = LicenseID;
            _License = clsLicense.Find(LicenseID);

            if(_License == null)
            {
                MessageBox.Show("No License With LicenseID {" + LicenseID + "}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _LoadData();
        }


    }
}
