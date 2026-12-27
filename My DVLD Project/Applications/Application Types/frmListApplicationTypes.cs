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
    public partial class frmListApplicationTypes : Form
    {
        DataTable dtAllApplicationTypes;

        public frmListApplicationTypes()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);

        }

        private void _HandleDGV()
        {
            if (dgvListApplicationTypes.Rows.Count > 0)
            {
                dgvListApplicationTypes.Columns[0].HeaderText = "ID";
                dgvListApplicationTypes.Columns[0].Width = 110;

                dgvListApplicationTypes.Columns[1].HeaderText = "Title";
                dgvListApplicationTypes.Columns[1].Width = 400;

                dgvListApplicationTypes.Columns[2].HeaderText = "Fess";
                dgvListApplicationTypes.Columns[2].Width = 110;


            }

        }

        private void _CountRecords()
        {
            lblRecordsCount.Text = dgvListApplicationTypes.RowCount.ToString();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _Refresh()
        {
            dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();

            dgvListApplicationTypes.DataSource = dtAllApplicationTypes;

            _HandleDGV();

            _CountRecords();
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            _Refresh();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frm = new frmEditApplicationType((int)dgvListApplicationTypes.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _Refresh();
        }
    }
}
