using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Layer;
using My_DVLD_Project.Global;
using My_DVLD_Project.Properties;

namespace My_DVLD_Project.Licenses.InternationalLicenses.Controls
{
    public partial class ctrlDriverInternationalLicenseInfo : UserControl
    {
        private int _InternationalLicenseID;
        private clsInternationalLicense _InternationalLicenseInfo;

        public ctrlDriverInternationalLicenseInfo()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void _HandlePhoto()
        {
            if(_InternationalLicenseInfo.DriverInfo.PersonInfo.Gender == 0)
            {
                pbGendor.Image = Resources.Man_32;
            }
            else
            {
                pbGendor.Image = Resources.Woman_32;
            }

            if(!string.IsNullOrEmpty(_InternationalLicenseInfo.DriverInfo.PersonInfo.ImagePath))
            {
                pbPersonImage.ImageLocation = _InternationalLicenseInfo.DriverInfo.PersonInfo.ImagePath;
            }

        }

        private void _LoadData()
        {
            lblFullName.Text = _InternationalLicenseInfo.DriverInfo.PersonInfo.FullName;
            lblInternationalLicenseID.Text = _InternationalLicenseID.ToString();
            lblLocalLicenseID.Text = _InternationalLicenseInfo.LocalLicenseID.ToString();
            lblNationalNo.Text = _InternationalLicenseInfo.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _InternationalLicenseInfo.DriverInfo.PersonInfo.Gender == 0 ? "Male" : "Female";
            lblIssueDate.Text = _InternationalLicenseInfo.IssueDate.ToShortDateString();
            lblApplicationID.Text = _InternationalLicenseInfo.AppID.ToString();
            lblIsActive.Text = _InternationalLicenseInfo.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = _InternationalLicenseInfo.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
            lblDriverID.Text = _InternationalLicenseInfo.DriverID.ToString();
            lblExpirationDate.Text = _InternationalLicenseInfo.ExpirationDate.ToShortDateString();

            _HandlePhoto();
        }

        public void LoadInternationalLicenseInfo(int InternationalLicenseID)
        {
            if(InternationalLicenseID == -1)
            {
                MessageBox.Show("There is no International License With ID = " + InternationalLicenseID.ToString(), "Error"
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _InternationalLicenseID = InternationalLicenseID;

            _InternationalLicenseInfo = clsInternationalLicense.FindInternationalLicenseByID(_InternationalLicenseID);

            if(_InternationalLicenseInfo == null)
            {
                MessageBox.Show("There is no International License With ID = " + InternationalLicenseID.ToString(), "Error"
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _LoadData();

        }

    }
}
