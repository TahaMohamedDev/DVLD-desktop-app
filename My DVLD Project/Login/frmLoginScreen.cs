using System;
using Microsoft.Win32;
using System.Windows.Forms;
using Business_Layer;
using My_DVLD_Project.Global;

namespace My_DVLD_Project.Login
{
    public partial class frmLoginScreen : Form
    {
        const string FullKeyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLDUsers";
        const string SubKeyPath = @"SOFTWARE\DVLDUsers";
        const string UsernameValueName = "Username";
        const string PasswordValueName = "Password";

        private clsUser _User;
        public frmLoginScreen()
        {
            InitializeComponent();
            //clsThemeManager.ApplyDarkTheme(this);
        }

        private void frmLoginScreen_Load(object sender, EventArgs e)
        {
            GetLoginInfoFromRegistry();

            this.AcceptButton = btnLogin;
        }

        private void GetLoginInfoFromRegistry()
        {
            try
            {
                string Username = Registry.GetValue(FullKeyPath, UsernameValueName, null) as string;
                string Password = Registry.GetValue(FullKeyPath, PasswordValueName, null) as string;

                if(!string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password))
                {
                    txtUsername.Text = Username;
                    txtPassword.Text = Password;
                    cbRememberMe.Checked = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("there is a problem with Getting data From registry: " + ex.Message);
            }
        }

        private void SaveLoginInfoInRegistry()
        {
            try
            {
                Registry.SetValue(FullKeyPath, UsernameValueName, _User.Username , RegistryValueKind.String);
                Registry.SetValue(FullKeyPath, PasswordValueName , _User.Password , RegistryValueKind.String);
            }
            catch (Exception ex)
            {
                MessageBox.Show("there is a problem with saving data into registry: " + ex.Message);
            }

        }

        private void DeleteKeyFromRegistry()
        {
            try
            {
                Registry.CurrentUser.DeleteSubKey(SubKeyPath , false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete key: " + ex.Message);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtPassword.Text.Trim()) || string.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                MessageBox.Show("Please Fill All Fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //string HashedPassword = clsUser.ComputeHash(txtPassword.Text.Trim());

            _User = clsUser.Find(txtUsername.Text.Trim(), txtPassword.Text.Trim());

            if(_User == null)
            {
                MessageBox.Show("Invalid Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if(_User.IsActive == false)
            {
                MessageBox.Show("the User is not Active Please Call Your Admin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else // Password and Username is Valid
            {
                clsCurrentUser.CurrentUser = _User;

                if (cbRememberMe.Checked)
                    SaveLoginInfoInRegistry();
                else
                {
                    DeleteKeyFromRegistry();
                }

                this.Hide();
                frmMain frm = new frmMain(this);
                frm.ShowDialog();
            }


        }

        private void pbShowPassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '*')
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }

        }


    }
}
