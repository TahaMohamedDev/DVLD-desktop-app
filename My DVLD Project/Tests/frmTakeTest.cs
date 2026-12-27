using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Layer;
using DVLD_Buisness;
using My_DVLD_Project.Global;
using My_DVLD_Project.Properties;
using static Business_Layer.clsTestType;

namespace My_DVLD_Project.Tests
{
    public partial class frmTakeTest : Form
    {
        
        private clsTest _TestInfo;
        private int _TestID;

        private int _TestAppointmentID;
        private clsTestType.enTestType _TestTypeID;


        public frmTakeTest(clsTestType.enTestType TestTypeID , int TestAppointmentID)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
            _TestTypeID = TestTypeID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // fill the object with results

            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the Pass/Fail results after you save?.",
                        "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            _TestInfo.TestAppointmentID = _TestAppointmentID;
            _TestInfo.TestResult = rbPass.Checked ? true : false;
            _TestInfo.Notes = txtNotes.Text == string.Empty ? "": txtNotes.Text;
            _TestInfo.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;


            if(_TestInfo.Save())
            {
                MessageBox.Show("Data saved successfully", "Note", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _TestID = _TestInfo.TestID;
                btnSave.Enabled = false;
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlSechduledTest1.LoadData( _TestTypeID, _TestAppointmentID);

            if(ctrlSechduledTest1.TestAppointmentID == -1)
            {
                btnSave.Enabled = false;
            }

            _TestID = ctrlSechduledTest1.TestID;


            if (_TestID != -1)
            {
                _TestInfo = clsTest.Find(_TestID);

                if (_TestInfo.TestResult)
                    rbPass.Checked = true;
                else
                    rbFail.Checked = true;

                txtNotes.Text = _TestInfo.Notes;

                lblUserMessage.Visible = true;
                rbFail.Enabled = false;
                rbPass.Enabled = false;

            }
            else
                _TestInfo = new clsTest();


        }




    }
}
