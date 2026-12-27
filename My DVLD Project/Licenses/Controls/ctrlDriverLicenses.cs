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
using My_DVLD_Project.Licenses.LocalLicenses;

namespace My_DVLD_Project.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private int _DriverID;
        private clsDriver _Driver;

        private DataTable _dtLocalLicenses;

        private DataTable _dtInternationalLicenses;
        
        public ctrlDriverLicenses()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void _LoadLocalLicenses()
        {
            _dtLocalLicenses = clsLicense.GetDriverLicenses(_DriverID);
            dgvLocalLicensesHistory.DataSource = _dtLocalLicenses;
            lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.Rows.Count.ToString();

            if (dgvLocalLicensesHistory.Rows.Count > 0)
            {
                dgvLocalLicensesHistory.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicensesHistory.Columns[0].Width = 110;

                dgvLocalLicensesHistory.Columns[1].HeaderText = "App.ID";
                dgvLocalLicensesHistory.Columns[1].Width = 110;

                dgvLocalLicensesHistory.Columns[2].HeaderText = "Class Name";
                dgvLocalLicensesHistory.Columns[2].Width = 270;

                dgvLocalLicensesHistory.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicensesHistory.Columns[3].Width = 170;

                dgvLocalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicensesHistory.Columns[4].Width = 170;

                dgvLocalLicensesHistory.Columns[5].HeaderText = "Is Active";
                dgvLocalLicensesHistory.Columns[5].Width = 110;

            }


        }

        private void _LoadInternationalLicenses()
        {
            _dtInternationalLicenses = clsInternationalLicense.GetDriverInternationalLicenses(_DriverID);
            dgvInternationalLicensesHistory.DataSource = _dtInternationalLicenses;
            lblInternationalLicensesRecords.Text = dgvInternationalLicensesHistory.Rows.Count.ToString();

        }

        public void LoadLicensesInfoByDriverID(int DriverID)
        {
            if (!clsDriver.IsDriverExistsByDriverID(DriverID))
            {
                MessageBox.Show("something went wrong no driver ID with ID {" + DriverID + "}", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = DriverID;

            _LoadLocalLicenses();
            _LoadInternationalLicenses();
        }

        public void LoadLicensesInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindDriverByPersonID(PersonID);

            if(_Driver == null)
            {
                MessageBox.Show("something went wrong no Driver ID Linked With Person ID with ID {" + PersonID + "}", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadLocalLicenses();
            _LoadInternationalLicenses();

        }

        public void Clear()
        {
            _dtLocalLicenses.Clear();
            _dtInternationalLicenses.Clear();
        }

        private void InternationalLicenseHistorytoolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not implemented yet");

            //int InternationalLicenseID = (int)dgvInternationalLicensesHistory.CurrentRow.Cells[0].Value;
            //frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            //frm.ShowDialog();

        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvLocalLicensesHistory.CurrentRow.Cells[0].Value;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();

        }
    }
}
