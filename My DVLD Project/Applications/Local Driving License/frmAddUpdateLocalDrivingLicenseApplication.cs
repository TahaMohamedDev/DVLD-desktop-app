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

namespace My_DVLD_Project.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        public enum enMode { AddNew = 0 , Update}
        public enMode Mode;

        private int _LocalAppID;
        private clsLocalDrivingLicenseApplication _LocalApp;

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _LocalAppID = -1;
            Mode = enMode.AddNew;
        }

        public frmAddUpdateLocalDrivingLicenseApplication(int LocalAppID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _LocalAppID = LocalAppID;
            Mode = enMode.Update;
        }

        private void _FillComboBoxWithLicenseClasses()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            foreach(DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }

            cbLicenseClass.SelectedIndex = 2;
        }

        private void _ResetFormData()
        {
            btnSave.Enabled = false;
            tpApplicationInfo.Enabled = false;

            _LocalApp = new clsLocalDrivingLicenseApplication();

            _FillComboBoxWithLicenseClasses();

            lblTitle.Text = "New Local Driving License Application";
            this.Text = "New Local Driving License Application";
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = clsCurrentUser.CurrentUser.Username;
            lblLocalDrivingLicebseApplicationID.Text = "[???]";

            clsApplicationType applicationType =  clsApplicationType.Find(1);

            if (applicationType != null)
                lblFees.Text = applicationType.ApplicationFees.ToString();
        }

        private void _LoadData()
        {
            _LocalApp = clsLocalDrivingLicenseApplication.FindByLDLAID(_LocalAppID);

            if(_LocalApp == null)
            {
                MessageBox.Show("No Local Application With ID [" + _LocalAppID + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                lblTitle.Text = "Add New Local Application";
                return;
            }

            btnSave.Enabled = true;
            tpApplicationInfo.Enabled = true;

            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalApp.ApplicantPersonID);
            ctrlPersonCardWithFilter1.FilterEnable = false;
            lblApplicationDate.Text = _LocalApp.ApplicationDate.ToShortDateString();


            clsUser user = clsUser.Find(_LocalApp.CreatedByUserID);
            lblCreatedByUser.Text = user.Username;

            lblFees.Text = _LocalApp.PaidFees.ToString();
            lblLocalDrivingLicebseApplicationID.Text = _LocalApp.LDLAID.ToString();
            cbLicenseClass.SelectedIndex = _LocalApp.LicenseClassID - 1;
            cbLicenseClass.Enabled = false;
            lblTitle.Text = "Update Local Driving License Application";

        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetFormData();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(ctrlPersonCardWithFilter1.PersonID != -1)
            {
                tcAddNewLocalDrivingLicense.SelectedIndex = 1;
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please Select a Person First!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            //if (Mode == enMode.AddNew && clsLocalDrivingLicenseApplication.IsPersonHasAnActiveApplicationForThisLicenseClass
            //    (ctrlPersonCardWithFilter1.PersonID, cbLicenseClass.SelectedIndex + 1))
            //{
            //    MessageBox.Show("Failed You Have an Active Application! ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return;
            //}

            int ActiveApplication = clsApplication.GetActiveApplicationIDForLicenseClass(ctrlPersonCardWithFilter1.PersonID,
                clsApplication.enApplicationType.NewDrivingLicense, cbLicenseClass.SelectedIndex + 1);

            if (Mode == enMode.AddNew && ActiveApplication != -1 )
            {
                MessageBox.Show("Failed You Have an Active Application! ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //check if user already have issued license of the same driving  class.
            //if (clsLicense.IsLicenseExistByPersonID(ctrlPersonCardWithFilter1.PersonID, LicenseClassID))
            //{

            //    MessageBox.Show("Person already have a license with the same applied driving class, Choose different driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}


            _LocalApp.LicenseClassID = cbLicenseClass.SelectedIndex + 1;
            _LocalApp.ApplicantPersonID = ctrlPersonCardWithFilter1.PersonID;

            if (Mode == enMode.AddNew)
            {
                _LocalApp.ApplicationDate = DateTime.Now;
                _LocalApp.ApplicationTypeID = 1;
                _LocalApp.ApplicationStatus = clsApplication.enAppStatus.New;
                _LocalApp.LastStatusDate = DateTime.Now;
                _LocalApp.PaidFees = Convert.ToDecimal(lblFees.Text);
                _LocalApp.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;
            }
            else
            {
                _LocalApp.LastStatusDate = DateTime.Now;
            }

            if (_LocalApp.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblTitle.Text = "Update Local Application";
                Mode = enMode.Update;
                lblLocalDrivingLicebseApplicationID.Text = _LocalApp.LDLAID.ToString();
            }
            else
            {
                MessageBox.Show("something went wrong please try again!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void frmAddUpdateLocalDrivingLicesnseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }
    }
}
