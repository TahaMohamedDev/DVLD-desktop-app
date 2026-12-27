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
using System.Security.Cryptography;

namespace My_DVLD_Project.Users
{
    public partial class frmChangePassword : Form
    {
        private int _UserID;
        private clsUser _User;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _UserID = UserID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some Fields is empty" , "error" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                return;
            }

            _User.Password = txtNewPassword.Text;

            if(_User.Save())
            {
                MessageBox.Show("Data Saved Successfully", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ctrlUserInfo1.LoadUserInfo(_User.UserID);
            }
            else
            {
                MessageBox.Show("Data not saved!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            ctrlUserInfo1.LoadUserInfo(_UserID);
            
            _User = ctrlUserInfo1.SelectedUser;

            if (_User == null)
                this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtOldPassword_Validating(object sender, CancelEventArgs e)
        {
            
            if(txtOldPassword.Text == "")
            {
                errorProvider1.SetError(txtOldPassword, "This Field is Necessary");
                e.Cancel = true;
            }
            else if(clsUser.ComputeHash(txtOldPassword.Text.Trim()) != ctrlUserInfo1.SelectedUser.Password)
            {
                errorProvider1.SetError(txtOldPassword, "Password is not correct");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtOldPassword, "");
                e.Cancel = false;
            }
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtOldPassword.Text == "" && txtNewPassword.Text == "")
            {
                errorProvider1.SetError(txtNewPassword, "");
                e.Cancel = false;
                return;
            }

            if(txtNewPassword.Text == "")
            {
                errorProvider1.SetError(txtNewPassword, "This Field is Necessary");
                e.Cancel = true;

            }
            else
            {
                errorProvider1.SetError(txtNewPassword, "");
                e.Cancel = false;

            }

        }

        private void txtConfirmNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmNewPassword.Text == "" && txtNewPassword.Text == "")
            {
                errorProvider1.SetError(txtConfirmNewPassword, "");
                e.Cancel = false;
                return;
            }

            if (txtConfirmNewPassword.Text == "")
            {
                errorProvider1.SetError(txtConfirmNewPassword, "This Field is Necessary");
                e.Cancel = true;
            }
            else if(txtConfirmNewPassword.Text != txtNewPassword.Text)
            {
                errorProvider1.SetError(txtConfirmNewPassword, "Password is not match");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtConfirmNewPassword, "");

                e.Cancel = false;
            }

        }
    }
}
