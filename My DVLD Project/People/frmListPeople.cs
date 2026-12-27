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

namespace My_DVLD_Project
{
    public partial class frmListPeople : Form
    {
        private DataTable dtListPeople ;
        private DataView vwListPeople;        
        public frmListPeople()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void _RefreshPeople()
        {
            dtListPeople = clsPerson.GetAllPeople();
            vwListPeople = dtListPeople.DefaultView;
            dgvListPeople.DataSource = vwListPeople;
        }

        private void _CountRecords()
        {
            int CountOfRows =dgvListPeople.RowCount;
            lblCount.Text = CountOfRows.ToString();
        }

        private void frmListPeople_Load(object sender, EventArgs e)
        {

            txtFilterBy.Visible = false;
            cbFilterBy.SelectedIndex = 0;


            _RefreshPeople();
            _CountRecords();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterBy.Text == "")
            {
                vwListPeople.RowFilter = "";
            }

            switch (cbFilterBy.SelectedIndex)
            {
                case 0:     // None
                    {
                        vwListPeople.RowFilter = "";

                        break;
                    }

                case 1:     // PersonID  
                    {
                        if (!int.TryParse(txtFilterBy.Text, out int ID))
                        {
                            //txtFilterBy.Clear();
                            vwListPeople.RowFilter = "";
                        }
                        else
                        {
                            vwListPeople.RowFilter = $"PersonID = {ID}";
                        }

                        break;
                    }

                case 2:     // NationalNo
                    {
                        vwListPeople.RowFilter = $"NationalNo LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 3:     // FirstName
                    {
                        vwListPeople.RowFilter = $"FirstName LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 4:     // SecondName
                    {
                        vwListPeople.RowFilter = $"SecondName LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 5:     // ThirdName
                    {
                        vwListPeople.RowFilter = $"ThirdName LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 6:     // LastName
                    {
                        vwListPeople.RowFilter = $"LastName LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 7:     // Nationality
                    {
                        vwListPeople.RowFilter = $"CountryName LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 8:     // Gender
                    {
                        vwListPeople.RowFilter = $"Gender LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 9:     // Phone
                    {
                        vwListPeople.RowFilter = $"Phone LIKE '{txtFilterBy.Text}%'";
                        break;
                    }
                case 10:     // Email
                    {
                        vwListPeople.RowFilter = $"Email LIKE '{txtFilterBy.Text}%'";
                        break;
                    }


               
            }


            _CountRecords();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Visible = cbFilterBy.SelectedIndex != 0;

            txtFilterBy.Focus();
        }

        private void tsmSendEmail_Click(object sender, EventArgs e)
        {
            MessageBox.Show("this Future Not Implemented Yet", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tsmPhoneCall_Click(object sender, EventArgs e)
        {
            MessageBox.Show("this Future Not Implemented Yet", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tsmDeletePerson_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvListPeople.CurrentRow.Cells[0].Value;

            if(MessageBox.Show("Are You Sure You Want To Delete Person [" + PersonID + "] ?" , "Question" , MessageBoxButtons.OKCancel , MessageBoxIcon.Question) == DialogResult.OK)
            {
                if(clsPerson.Delete(PersonID))
                {
                    MessageBox.Show("Person Deleted Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed To Delete Because Person Has Data Link To Him", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }

            _RefreshPeople();

        }

        private void tsmEditPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson((int)dgvListPeople.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _RefreshPeople();
        }

        private void tsmAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();

            frm.ShowDialog();

            _RefreshPeople();

        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo((int)dgvListPeople.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();

            frm.ShowDialog();

            _RefreshPeople();

        }

        private void dgvListPeople_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo((int)dgvListPeople.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 1)
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
