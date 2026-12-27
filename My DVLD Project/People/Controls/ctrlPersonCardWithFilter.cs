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

namespace My_DVLD_Project.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        // Define a custom event handler delegate with parameters
        public event Action<int> OnPersonSelected;
        // Create a protected method to raise the event with a parameter
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(PersonID); // Raise the event with the parameter
            }
        }

        private int _PersonID = -1;
        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonCard1.Person; }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;
            }
            set
            {
                _ShowAddPerson = value;
                btnAdd.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnable = true;
        public bool FilterEnable
        {
            get
            {
                return _FilterEnable;
            }
            set
            {
                _FilterEnable = value;
                gbFilters.Enabled = _FilterEnable;
            }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterBy.Text = PersonID.ToString();

            _FindNow();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterBy.Text = NationalNo;

            _FindNow();
        }

        private void _FindNow()
        {
            switch (cbFilterBy.SelectedIndex)
            {
                case 0: // person id
                    {
                        if (int.TryParse(txtFilterBy.Text.Trim(), out int ID))
                        {
                            _PersonID = ID;
                            ctrlPersonCard1.Load(ID);
                        }
                        else
                        {
                            MessageBox.Show("Please Enter a Valid ID ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        break;
                    }
                case 1: // national no
                    {

                        ctrlPersonCard1.Load(txtFilterBy.Text);

                        if(SelectedPersonInfo != null)
                            _PersonID = SelectedPersonInfo.PersonID;

                        break;
                    }
                default:
                    break;



            }

            if (OnPersonSelected != null && FilterEnable)
                // Raise the event with a parameter
                OnPersonSelected(ctrlPersonCard1.PersonID);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //if (!ValidateChildren())
            //{
            //    MessageBox.Show("Some Fields are not valid!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            if(txtFilterBy.Text == "")
            {
                MessageBox.Show("Write a filter to Search about!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFilterBy.Focus();
                errorProvider1.SetError(txtFilterBy, "This Field is Requird");
                return;
            }

            errorProvider1.SetError(txtFilterBy, "");

            _FindNow();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm1 = new frmAddEditPerson();
            frm1.DataBack += DataBackEvent; // Subscribe to the event
            frm1.ShowDialog();

        }




        private void DataBackEvent(object sender, int PersonID)
        {
            _PersonID = PersonID;
            txtFilterBy.Text = PersonID.ToString();
            cbFilterBy.SelectedIndex = 0;

            ctrlPersonCard1.Load(PersonID);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Text = "";
            txtFilterBy.Focus();

        }

        private void txtFilterBy_Validating(object sender, CancelEventArgs e)
        {

            //if (string.IsNullOrEmpty(txtFilterBy.Text.Trim()))
            //{
            //    errorProvider1.SetError(txtFilterBy, "this field is required!");
            //    e.Cancel = true;
            //}
            //else
            //    errorProvider1.SetError(txtFilterBy, "");

        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch.PerformClick();
            }

            if (cbFilterBy.SelectedIndex == 0) // Person ID
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }

        }

        private void ctrlPersonCardWithFilter_Load_1(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;

        }
        public void FilterFocus()
        {
            txtFilterBy.Focus();
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {

        }

        private void gbFilters_Enter(object sender, EventArgs e)
        {

        }
    }
}
