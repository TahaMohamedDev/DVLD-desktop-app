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

namespace My_DVLD_Project.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private int _ApplicationID = -1;
        private clsApplication Application;

        public int ApplicationID
        {
            get
            {
                return _ApplicationID;
            }
        }

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
            //clsThemeManager.ApplyDarkTheme(this);
        }

        public void _ResetControl()
        {
            lblApplicationID.Text = "[???]";
            lblStatus.Text = "[???]";
            lblFees.Text = "[$$$]";
            lblType.Text = "[???]";
            lblApplicant.Text = "[????]";
            lblDate.Text = "[??/??/????]";
            lblStatusDate.Text = "[??/??/????]";
            lblCreatedByUser.Text = "[????]";
        }

        private void _LoadData()
        {
            lblApplicationID.Text = Application.AppID.ToString();
            lblStatus.Text = Application.ApplicationStatus.ToString();
            lblFees.Text = Application.PaidFees.ToString();
            lblType.Text = Application.ApplicationTypeInfo.ApplicationTypeTitle;
            lblApplicant.Text = Application.PersonInfo.FullName;
            lblDate.Text = Application.ApplicationDate.ToShortDateString();
            lblStatusDate.Text = Application.LastStatusDate.ToShortDateString();

            clsUser user = clsUser.Find(Application.CreatedByUserID);

            if (user != null)
                lblCreatedByUser.Text = user.Username;
            else
            {
                MessageBox.Show("Something went wrong!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                _ResetControl();
                return;
            }

        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _ResetControl();

            this._ApplicationID = ApplicationID;
            Application = clsApplication.FindBaseApplication(ApplicationID);

            if (Application == null)
            {
                MessageBox.Show("No Application With ID [" + ApplicationID + "]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LoadData();
        }

        private void ctrlApplicationBasicInfo_Load(object sender, EventArgs e)
        {
            _ResetControl();
        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo(Application.ApplicantPersonID);

            frm.ShowDialog();

            LoadApplicationInfo(_ApplicationID);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
