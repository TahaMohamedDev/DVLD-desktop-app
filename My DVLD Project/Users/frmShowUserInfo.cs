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

namespace My_DVLD_Project.Users
{
    public partial class frmShowUserInfo : Form
    {
        private int _UserID;
        public frmShowUserInfo(int UserID)
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

            _UserID = UserID;
        }

        private void frmShowUserInfo_Load(object sender, EventArgs e)
        {
            ctrlUserInfo1.LoadUserInfo(_UserID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
