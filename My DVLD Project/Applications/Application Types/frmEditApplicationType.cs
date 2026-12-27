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

namespace My_DVLD_Project.Applications.ApplicationTypes
{
    public partial class frmEditApplicationType : Form
    {
        private int _ApplicationTypeID;
        private clsApplicationType _ApplicationType;
        public frmEditApplicationType(int ApplicationTypeID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _ApplicationTypeID = ApplicationTypeID;
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _LoadData()
        {
            _ApplicationType = clsApplicationType.Find(_ApplicationTypeID);

            if(_ApplicationType == null)
            {
                MessageBox.Show("Something Went Wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            lblApplicationTypeID.Text = _ApplicationType.ApplicationTypeID.ToString();
            txtTitle.Text = _ApplicationType.ApplicationTypeTitle;
            txtFees.Text = _ApplicationType.ApplicationFees.ToString();

        }

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(txtFees.Text.Trim() == "" || txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Fill All Fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtTitle.Text.Trim() != _ApplicationType.ApplicationTypeTitle && clsApplicationType.IsExists(txtTitle.Text))
            {
                MessageBox.Show("this name is Used Try Another one", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _ApplicationType.ApplicationTypeTitle = txtTitle.Text.Trim();

            if(decimal.TryParse(txtFees.Text , out decimal Fees))
            {
                _ApplicationType.ApplicationFees = Fees;
            }

            if(_ApplicationType.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ApplicationType = clsApplicationType.Find(_ApplicationTypeID);

                txtTitle.Text = _ApplicationType.ApplicationTypeTitle;
                txtFees.Text = _ApplicationType.ApplicationFees.ToString();
            }
        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }
    }
}
