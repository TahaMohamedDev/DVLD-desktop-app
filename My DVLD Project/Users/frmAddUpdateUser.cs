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
using My_DVLD_Project.People.Controls;

namespace My_DVLD_Project.Users
{
    public partial class frmAddUpdateUser : Form
    {
        public delegate void DataBackEventHandler(object sender, int UserID);

        public event DataBackEventHandler DataBack;


        enum enMode { AddNew = 0 , Update}
        enMode _Mode;

        private int _UserID;
        private clsUser _User;

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _UserID = UserID;
            _Mode = enMode.Update;
        }

        public frmAddUpdateUser()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _UserID = -1;
            _Mode = enMode.AddNew;
        }

        private void _ResetForm()
        {
            btnSave.Enabled = false;
            panel1.Enabled = false;

            _User = new clsUser();
            ctrlPersonCardWithFilter1.FilterFocus();

            txtUsername.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            cbIsActive.Checked = true;

        }

        private void _LoadUserInfo()
        {
            _User = clsUser.Find(_UserID);

            if(_User == null)
            {
                MessageBox.Show("some thing went wrong", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);
            ctrlPersonCardWithFilter1.FilterEnable = false;
            lblMode.Text = "Update User";
            lblUserID.Text = _User.UserID.ToString();
            txtUsername.Text = _User.Username;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            cbIsActive.Checked = _User.IsActive;

        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            if(_Mode == enMode.AddNew)
            {
                _ResetForm();
                return;
            }


            _LoadUserInfo();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please Select a Person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(clsUser.IsExistsByPersonID(ctrlPersonCardWithFilter1.SelectedPersonInfo.PersonID) && _Mode == enMode.AddNew)
            {
                MessageBox.Show("this Person Already User Choose another one", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tcAddUser.SelectedIndex = 1;
            panel1.Enabled = true;
            btnSave.Enabled = true;


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!ValidateChildren())
            {
                MessageBox.Show("Some Fields is required", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.Username = txtUsername.Text;
            _User.Password = txtPassword.Text;
            _User.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _User.IsActive = cbIsActive.Checked;

            if(_User.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Mode = enMode.Update;
                lblMode.Text = "Update User";
                lblUserID.Text = _User.UserID.ToString();
                _UserID = _User.UserID;

                DataBack?.Invoke(sender, _UserID);
            }
            else
            {
                MessageBox.Show("Some thing went wrong try again", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            int PersonID = obj;

        }

        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                errorProvider1.SetError(txtUsername, "Username is required");
                e.Cancel = true;
            }
            else if (clsUser.IsExists(txtUsername.Text) && _Mode == enMode.AddNew)
            {
                errorProvider1.SetError(txtUsername, "this Username is used choose another one");
                e.Cancel = true;
            }
            else if(clsUser.IsExists(txtUsername.Text) && _Mode == enMode.Update && _User.Username != txtUsername.Text)
            {
                errorProvider1.SetError(txtUsername, "this Username is used choose another one");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtUsername, "");
                e.Cancel = false;
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                errorProvider1.SetError(txtPassword, "Password is required");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
                e.Cancel = false;

            }

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text == "" && txtConfirmPassword.Text == "")
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                e.Cancel = false;
                return;
            }

            if (string.IsNullOrEmpty(txtConfirmPassword.Text.Trim()))
            {
                errorProvider1.SetError(txtConfirmPassword, "Confirm Password is required");
                e.Cancel = true;
            }
            else if(txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "the password is not match");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                e.Cancel = false;

            }

        }
    }
}