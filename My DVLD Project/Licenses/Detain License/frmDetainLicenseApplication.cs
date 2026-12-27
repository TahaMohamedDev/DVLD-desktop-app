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
using My_DVLD_Project.Licenses.LocalLicenses;

namespace My_DVLD_Project.Licenses.Detain_License
{
    public partial class frmDetainLicenseApplication : Form
    {
        private int _LicenseID;
        private int _DetainID;
        public frmDetainLicenseApplication()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {
            btnDetain.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;

            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = clsCurrentUser.CurrentUser.Username;
        }

        private void frmDetainLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;

            if (_LicenseID == -1)
                return;

            llShowLicenseHistory.Enabled = _LicenseID != -1;

            // check if the license is already detained 

            if(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("The License is already Detained !", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // check if the license is not active

            if (!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("The License is Not Active choose another one!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }


            btnDetain.Enabled = true;


        }

        private void btnDetain_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are You Sure you want to Detain this License", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.No)
            {
                return;
            }

            float FineFees = -1;

            if(float.TryParse(txtFineFees.Text.Trim() , out float Number))
            {
                FineFees = Number;
            }
            else
            {
                MessageBox.Show("Please set a Fine Value !", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }


            _DetainID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(FineFees, clsCurrentUser.CurrentUser.UserID);

            if(_DetainID == -1)
            {
                MessageBox.Show("Failed to Detain License!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainID.ToString();
            lblLicenseID.Text = _LicenseID.ToString();

            llShowLicenseInfo.Enabled = true;
            btnDetain.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            txtFineFees.Enabled = false;

            MessageBox.Show("License Detained Successfully Detain ID = " + _DetainID + "", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(_LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);

                frm.ShowDialog();
            }
            else
                MessageBox.Show("something went wrong please try again!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPerosnLicenseHistory frm = new frmShowPerosnLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);

            frm.ShowDialog();
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {

        }
    }
}
