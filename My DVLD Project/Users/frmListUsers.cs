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

namespace My_DVLD_Project.Users
{
    public partial class frmListUsers : Form
    {
        DataTable dtUsers;
        DataView vwUsers;

        public frmListUsers()
        {
            InitializeComponent();


            clsThemeManager.ApplyDarkTheme(this);
        }

        private void _HandelDGVListUsers()
        {
            if (dgvListUsers.Rows.Count > 0)
            {
                dgvListUsers.Columns[0].HeaderText = "User ID";
                dgvListUsers.Columns[0].Width = 110;

                dgvListUsers.Columns[1].HeaderText = "Person ID";
                dgvListUsers.Columns[1].Width = 110;

                dgvListUsers.Columns[2].HeaderText = "Full Name";
                dgvListUsers.Columns[2].Width = 310;

                dgvListUsers.Columns[3].HeaderText = "Username";
                dgvListUsers.Columns[3].Width = 130;

                dgvListUsers.Columns[4].HeaderText = "Is Active";
                dgvListUsers.Columns[4].Width = 110;

            }
        }

        private void _Refresh()
        {
            //Get the data from database
            dtUsers = clsUser.GetAllUsers();
            vwUsers = dtUsers.DefaultView;

            dgvListUsers.DataSource = vwUsers;
            _RecordsCount();
        }

        private void _RecordsCount()
        {
            lblRecordsCount.Text = dgvListUsers.RowCount.ToString();
        }

        private void frmListUsers_Load(object sender, EventArgs e)
        {
            // put data in grid and count them
            _Refresh();

            // handle showing data
            _HandelDGVListUsers();


            txtFilterBy.Visible = false;
            cbFilterByIsActive.Visible = false;
            cbFilterBy.SelectedIndex = 0;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {   
            // to reload data if user clear the textBox
            if(txtFilterBy.Text == "")
            {
                vwUsers.RowFilter = "";
            }

            switch (cbFilterBy.SelectedIndex)
            {
                case 0: // None
                    {
                        break;
                    }
                case 1: // UserID
                    {
                        // to insure if he copy any string key Press wont discover it
                        if(int.TryParse(txtFilterBy.Text , out int ID))
                        {
                            vwUsers.RowFilter = $"UserID = {ID}";
                        }
                        break;
                    }
                case 2: // Username
                    {
                        vwUsers.RowFilter = $"Username LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 3: // PersonID
                    {
                        // to insure if he copy any string key Press wont discover it
                        if (int.TryParse(txtFilterBy.Text, out int ID))
                        {
                            vwUsers.RowFilter = $"PersonID = {ID}";
                        }
                        break;
                    }
                case 4: // FullName
                    {
                        vwUsers.RowFilter = $"FullName LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 5: // IsActive
                    {
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            _RecordsCount();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Text = "";
            

            if (cbFilterBy.SelectedIndex != 0 && cbFilterBy.SelectedIndex != 5)
            {
                txtFilterBy.Visible = true;
                txtFilterBy.Focus();
            }
            else
            {
                txtFilterBy.Visible = false;
            }


            cbFilterByIsActive.Visible = cbFilterBy.SelectedIndex == 5;
            cbFilterByIsActive.SelectedIndex = 0;

        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            // to forbid user to enter any chars if he will enter User or Person ID
            if(cbFilterBy.SelectedIndex == 1 || cbFilterBy.SelectedIndex == 3) // UserID || PersonID
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }

        }

        private void cbFilterByIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (vwUsers == null) return;

            switch (cbFilterByIsActive.SelectedIndex)
            {
                case 0: // All
                    {
                        vwUsers.RowFilter = "";
                        break;
                    }
                case 1: // Yes
                    {
                        vwUsers.RowFilter = "IsActive = 1";
                        break;
                    }
                case 2: // No
                    {
                        vwUsers.RowFilter = "IsActive = 0";
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
            _RecordsCount();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            _Refresh();
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Future dose not implemented yet", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Future dose not implemented yet", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword((int)dgvListUsers.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _Refresh();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvListUsers.CurrentRow.Cells[0].Value;


            try
            {
                if(MessageBox.Show("Are you sure you want to delete User [" + UserID + "]" , "Confirm" , MessageBoxButtons.OKCancel , MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsUser.Delete(UserID))
                    {
                        MessageBox.Show("User Deleted Successfully", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("User is not Deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
            catch 
            {
                MessageBox.Show("User is not Deleted Because he has Data Link to him", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _Refresh();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser((int)dgvListUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _Refresh();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            _Refresh();

        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserInfo frm = new frmShowUserInfo((int)dgvListUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void dgvListUsers_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmShowUserInfo frm = new frmShowUserInfo((int)dgvListUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void dgvListUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmShowUserInfo frm = new frmShowUserInfo((int)dgvListUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

        }
    }
}
