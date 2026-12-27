using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using My_DVLD_Project.Global;

namespace My_DVLD_Project.Licenses.LocalLicenses
{
    public partial class frmShowLicenseInfo : Form
    {
        private int _LicenseID;

        public frmShowLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _LicenseID = LicenseID;
        }

        private void frmShowLicenseInfo_Load(object sender, EventArgs e)
        {
            if(_LicenseID == -1)
            {
                MessageBox.Show("there is no License with license ID {" + _LicenseID + "}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
                ctrlDriverLicenseInfo1.LoadDriverLicenseInfo(_LicenseID);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
