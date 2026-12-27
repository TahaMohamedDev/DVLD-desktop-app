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

namespace My_DVLD_Project.Applications.Local_Driving_License
{
    public partial class frmLocalDrivingLicenseApplicationInfo : Form
    {
        private int _LDLAID;

        public frmLocalDrivingLicenseApplicationInfo(int LDLAID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            this._LDLAID = LDLAID;
        }

        private void frmLocalDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {
            ctrlLocalDrivingLicenseApplication1.LoadLocalApplicationInfoByLocalApplicationID(_LDLAID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
