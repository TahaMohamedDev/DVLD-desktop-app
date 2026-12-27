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

namespace My_DVLD_Project.Users.Controls
{
    public partial class ctrlUserInfo : UserControl
    {
        private int _UserID;
        private clsUser _User;

        public clsUser SelectedUser
        {
            get { return _User; }
        }

        public ctrlUserInfo()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void _ResetControl()
        {
            lblUsername.Text = "???";
            lblUserID.Text = "???";
            lblIsActive.Text = "???";
            ctrlPersonCard1.ResetPersonInfo();
        }

        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;

            if(_UserID == -1)
            {
                MessageBox.Show("There Is not any User With This ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetControl();
                return;
            }

            _User = clsUser.Find(_UserID);

            if(_User != null)
            {
                ctrlPersonCard1.Load(_User.PersonID);

                if (_User.IsActive)
                    lblIsActive.Text = "Yes";
                else
                    lblIsActive.Text = "No";

                lblUserID.Text = _User.UserID.ToString();
                lblUsername.Text = _User.Username;
            }
            else
            {
                MessageBox.Show("User is not Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetControl();
            }

        }

    }
}
