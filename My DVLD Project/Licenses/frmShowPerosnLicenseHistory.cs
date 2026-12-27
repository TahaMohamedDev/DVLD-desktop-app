using System;
using System.Windows.Forms;
using Business_Layer;
using My_DVLD_Project.Global;

namespace My_DVLD_Project.Licenses
{
    public partial class frmShowPerosnLicenseHistory : Form
    {
        private int _PersonID;

        public frmShowPerosnLicenseHistory()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _PersonID = -1;
        }
        
        public frmShowPerosnLicenseHistory(int PersonID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _PersonID = PersonID;
        }
       
        private void frmShowPerosnLicenseHistory_Load(object sender, EventArgs e)
        {
            if(_PersonID == -1)
            {
                ctrlPersonCardWithFilter1.FilterEnable = true;
                ctrlPersonCardWithFilter1.FilterFocus();
            }
            else
            {
                ctrlPersonCardWithFilter1.LoadPersonInfo(_PersonID);
                ctrlPersonCardWithFilter1.FilterEnable = false;
                ctrlDriverLicenses1.LoadLicensesInfoByPersonID(_PersonID);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;

            if (_PersonID == -1)
            {
                ctrlDriverLicenses1.Clear();
            }
            else
                ctrlDriverLicenses1.LoadLicensesInfoByPersonID(_PersonID);

        }
    }
}
