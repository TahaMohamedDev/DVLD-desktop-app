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

namespace My_DVLD_Project.Tests.TestTypes
{
    public partial class frmEditTestType : Form
    {
        private clsTestType.enTestType _TestTypeID;
        private clsTestType _TestType;


        public frmEditTestType(clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _TestTypeID = TestTypeID;
        }

        private void _LoadData()
        {
            _TestType = clsTestType.Find((clsTestType.enTestType)_TestTypeID);

            if(_TestType == null)
            {
                MessageBox.Show("Something Went Wrong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            lblTestTypeID.Text = ((int)_TestType.ID).ToString();
            txtDescription.Text = _TestType.TestTypeDescription;
            txtTitle.Text = _TestType.TestTypeTitle;
            txtFees.Text = _TestType.TestTypeFees.ToString();

        }

        private void frmEditTestType_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!ValidateChildren())
            {
                MessageBox.Show("Some Fields are not Correct!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _TestType.TestTypeTitle = txtTitle.Text;
            _TestType.TestTypeDescription = txtDescription.Text;

            if (decimal.TryParse(txtFees.Text.Trim(), out decimal Fees))
            {
                _TestType.TestTypeFees = Fees;
            }
            else
            {
                MessageBox.Show("Invalid Fees Format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                
            if (_TestType.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _TestType = clsTestType.Find((clsTestType.enTestType)_TestTypeID);

                txtTitle.Text = _TestType.TestTypeTitle;
                txtDescription.Text = _TestType.TestTypeDescription;
                txtFees.Text = _TestType.TestTypeFees.ToString();
            }
            else
            {
                MessageBox.Show("Data is not Saved!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtTitle.Text))
            {
                errorProvider1.SetError(txtTitle, "This Field is Required");
                e.Cancel = true;
            }
            else if(txtTitle.Text != _TestType.TestTypeTitle && clsTestType.IsExists(txtTitle.Text))
            {
                errorProvider1.SetError(txtTitle, "This Title is Used try another one");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtTitle, "");
                e.Cancel = false;
            }


        }

        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDescription.Text))
            {
                errorProvider1.SetError(txtDescription, "This Field is Required");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtDescription, "");
                e.Cancel = false;

            }
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text))
            {
                errorProvider1.SetError(txtFees, "This Field is Required");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtFees, "");
                e.Cancel = false;

            }

        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        }
    }
}
