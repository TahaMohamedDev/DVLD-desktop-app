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

    namespace My_DVLD_Project.Licenses.LocalLicenses.Controls
    {
        public partial class ctrlDriverLicenseInfoWithFilter : UserControl
        {
            // Define a custom event handler delegate with parameters
            public event Action<int> OnLicenseSelected;
            // Create a protected method to raise the event with a parameter
            protected virtual void LicenseSelected(int LicenseID)
            {
                Action<int> handler = OnLicenseSelected;
                if (handler != null)
                {
                    handler(LicenseID); // Raise the event with the parameter
                }
            }


            private int _LicenseID;

            private bool _FilterEnabled = true;

            public int LicenseID
            {
                get
                {
                    return ctrlDriverLicenseInfo1.LicenseID;
                }
            }

            public bool FilterEnabled
            {
                get
                {
                    return _FilterEnabled;
                }
                set
                {
                    _FilterEnabled = value;
                    gbFilters.Enabled = _FilterEnabled;
                }
            }

            public clsLicense SelectedLicenseInfo
            {
                get
                {
                    return ctrlDriverLicenseInfo1.SelectedLicenseInfo;
                }
            }
        
            public ctrlDriverLicenseInfoWithFilter()
            {
                InitializeComponent();
                clsThemeManager.ApplyDarkTheme(this);
            }

            public void LoadLicenseInfo(int LicenseID)
            {
                if(LicenseID == -1)
                {
                    MessageBox.Show("No LicenseID Found!", "stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                //gbFilters.Enabled = false;
                txtLicenseID.Text = LicenseID.ToString();
                ctrlDriverLicenseInfo1.LoadDriverLicenseInfo(LicenseID);
                _LicenseID = LicenseID;

                if (OnLicenseSelected != null && FilterEnabled)
                    // Raise the event with a parameter
                    OnLicenseSelected(_LicenseID);

            }

            private void btnFind_Click(object sender, EventArgs e)
            {
                if (!this.ValidateChildren())
                {
                    MessageBox.Show("Some Fields are not Valid!, put the mouse over the red icon(s) to see the error", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLicenseID.Focus();
                    return;
                }


                _LicenseID = int.TryParse(txtLicenseID.Text, out int Num) ? Num : -1;

                LoadLicenseInfo(_LicenseID);

            }

            private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    btnFind.PerformClick();
                }

                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            }

            public void txtLicenseIDFocus()
            {
                txtLicenseID.Focus();
            }

            private void txtLicenseID_Validating(object sender, CancelEventArgs e)
            {
                if(string.IsNullOrEmpty(txtLicenseID.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtLicenseID, "Field is Required!");
                }
                else
                {
                    //e.Cancel = false;
                    errorProvider1.SetError(txtLicenseID, null);
                }

            }
        }
    }
