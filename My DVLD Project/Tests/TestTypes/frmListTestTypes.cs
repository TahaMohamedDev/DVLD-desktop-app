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
    public partial class frmListTestTypes : Form
    {
        private DataTable dtListTestTypes;

        public frmListTestTypes()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _Refresh()
        {
            dtListTestTypes = clsTestType.GetAllTestTypes();

            dgvListTestTypes.DataSource = dtListTestTypes;

            _HandleDGV();

            _RecordsCount();
        }

        private void _HandleDGV()
        {
            if (dgvListTestTypes.Rows.Count > 0)
            {
                dgvListTestTypes.Columns[0].HeaderText = "ID";
                dgvListTestTypes.Columns[0].Width = 80;

                dgvListTestTypes.Columns[1].HeaderText = "Title";
                dgvListTestTypes.Columns[1].Width = 130;

                dgvListTestTypes.Columns[2].HeaderText = "Description";
                dgvListTestTypes.Columns[2].Width = 400;

                dgvListTestTypes.Columns[3].HeaderText = "Fess";
                dgvListTestTypes.Columns[3].Width = 80;


            }
        }

        private void _RecordsCount()
        {
            lblRecordsCount.Text = dgvListTestTypes.Rows.Count.ToString();
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType((clsTestType.enTestType)dgvListTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _Refresh();
        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            _Refresh();
        }
    }
}
