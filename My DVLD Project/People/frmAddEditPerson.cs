using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Layer;
using My_DVLD_Project.Global;
using My_DVLD_Project.Properties;

namespace My_DVLD_Project
{
    
    public partial class frmAddEditPerson : Form
    {

        public delegate void DataBackEventHandler(object sender, int PersonID);

        public event DataBackEventHandler DataBack;

        enum enMode { AddNew = 1 , Update}
        private enMode _Mode;

        enum enGender { Male = 0 , Female}
        private enGender _Gender;

        private int _PersonID;
        private clsPerson _Person;

        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
            _Mode = enMode.Update;
            clsThemeManager.ApplyDarkTheme(this);
        }

        public frmAddEditPerson()
        {
            InitializeComponent();
            _PersonID = -1;
            _Mode = enMode.AddNew;
            clsThemeManager.ApplyDarkTheme(this);
        }

        private void _DateTimePickerHandle()
        {
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
        }

        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }

            cbCountry.SelectedIndex = cbCountry.FindString("Egypt");
        }        

        private void _HandleDefaultImage()
        {
            if(string.IsNullOrEmpty(pbPersonImage.ImageLocation))
            {
                if (rbMale.Checked)
                    pbPersonImage.Image = Resources.Male_512;   
                else
                    pbPersonImage.Image = Resources.Female_512;

                llRemove.Visible = false;
                pbPersonImage.ImageLocation = "";
            }

        }

        private void _ResetDefualtValues()
        {
            _FillCountriesInComboBox();

            if(_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Person";
                _Person = new clsPerson();
            }
            else
            {
                lblMode.Text = "Update Person";
            }

            _HandleDefaultImage();
            _DateTimePickerHandle();

            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";

        }

        private void _LoadData()
        {
            _Person = clsPerson.Find(_PersonID);

            if(_Person != null)
            {
                lblMode.Text = "Update Person";
                lblPersonID.Text = _Person.PersonID.ToString();
                txtNationalNo.Text = _Person.NationalNo;
                txtFirstName.Text = _Person.FirstName;
                txtSecondName.Text = _Person.SecondName;
                txtThirdName.Text = _Person.ThirdName;
                txtLastName.Text = _Person.LastName;
                txtEmail.Text = _Person.Email;
                txtPhone.Text = _Person.Phone;
                txtAddress.Text = _Person.Address;
                dtpDateOfBirth.Value = _Person.DateOfBirth;
                cbCountry.Text = _Person.CountryInfo.CountryName;


                if (_Person.Gender == 0)
                {
                    _Gender = enGender.Male;
                    rbMale.Checked = true;
                }
                else
                {
                    _Gender = enGender.Female;
                    rbFemale.Checked = true;
                }

                if (!string.IsNullOrEmpty(_Person.ImagePath))
                {
                    pbPersonImage.ImageLocation = _Person.ImagePath;
                    llRemove.Visible = true;
                }
                else
                    llRemove.Visible = false;


            }
            else
            {
                MessageBox.Show("Sorry Something Went Wrong Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }


        }

        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if(_Mode == enMode.Update)
                _LoadData();
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            _HandleDefaultImage();
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            _HandleDefaultImage();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Your Data is Not Complete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_HandlePersonImage())
            {
                MessageBox.Show("There is a Problem in Your Image!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            if (rbMale.Checked)
                _Person.Gender = 0;
            else
                _Person.Gender = 1;

            _Person.CountryID = clsCountry.Find(cbCountry.Text.Trim()).CountryID;


            if (_Person.Save())
            {
                MessageBox.Show("Your Data Saved Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblMode.Text = "Update Person";
                lblPersonID.Text = _Person.PersonID.ToString();
                _Mode = enMode.Update;
                _PersonID = _Person.PersonID;

                DataBack?.Invoke(sender, _PersonID);
            }
            else
            {
                MessageBox.Show("Your Data is Not Saved!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath == pbPersonImage.ImageLocation)
            {
                return true;
            }
            else
            {
                if (!string.IsNullOrEmpty(_Person.ImagePath))
                {
                    clsUtil.DeletePhoto(_Person.ImagePath);
                }

                if (!string.IsNullOrEmpty(pbPersonImage.ImageLocation))
                {
                    string SourceImageFile = pbPersonImage.ImageLocation;

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        _Person.ImagePath = SourceImageFile;
                        return true;
                    }
                    else
                        return false;
                }
                else
                {
                    pbPersonImage.ImageLocation = "";
                    _Person.ImagePath = "";
                    return true;
                }

            }


        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.ImageLocation = selectedFilePath;

                llRemove.Visible = true;
            }
        }

        private void llRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //pbPersonImage.ImageLocation = "";
            _HandleDefaultImage();
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                errorProvider1.SetError(txtNationalNo, "_NationalNo Is Required!");
                e.Cancel = true;
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, "");
            }

            if(_Mode == enMode.AddNew)
            {
                if (clsPerson.IsExist(txtNationalNo.Text.Trim()))
                {
                    errorProvider1.SetError(txtNationalNo, "This _NationalNo is already Used!");
                    e.Cancel = true;
                    return;
                }
                else
                {
                    errorProvider1.SetError(txtNationalNo, "");
                    e.Cancel = false;
                }

            }
            else
            {
                if(txtNationalNo.Text == _Person.NationalNo)
                {
                    errorProvider1.SetError(txtNationalNo, "");
                    e.Cancel = false;
                }
                else
                {
                    if (clsPerson.IsExist(txtNationalNo.Text.Trim()))
                    {
                        errorProvider1.SetError(txtNationalNo, "This _NationalNo is already Used!");
                        e.Cancel = true;
                        return;
                    }
                    else
                    {
                        errorProvider1.SetError(txtNationalNo, "");
                        e.Cancel = false;
                    }

                }
            }

        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            string EmailInput = txtEmail.Text.Trim();

            if(string.IsNullOrEmpty(EmailInput))
            {
                errorProvider1.SetError(txtEmail, "");
                e.Cancel = false;
                return;
            }

            string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if(!System.Text.RegularExpressions.Regex.IsMatch(EmailInput,EmailPattern))
            {
                errorProvider1.SetError(txtEmail, "this is invalid Email!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
                e.Cancel = false;
            }

        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox temp = (TextBox)sender;
            if (string.IsNullOrEmpty(temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(temp, $"{temp.Tag ?? "This field"} is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(temp, "");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
