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
using DVLD_Buisness;
using My_DVLD_Project.Global;
using My_DVLD_Project.Properties;

namespace My_DVLD_Project.Tests.Controls
{
    public partial class ctrlSechduledTest : UserControl
    {
        private int _TestAppointmentID;
        private int _LocalAppID;
        private clsLocalDrivingLicenseApplication _LocalApp;
        private clsTestAppointment _TestAppointment  ;
        private clsTestType.enTestType _TestTypeID;
        private int _TestID;

        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {

                    case clsTestType.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestTypeImage.Image = Resources.Vision_512;
                            break;
                        }

                    case clsTestType.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pbTestTypeImage.Image = Resources.Written_Test_512;
                            break;
                        }
                    case clsTestType.enTestType.StreetTest:
                        {
                            gbTestType.Text = "Street Test";
                            pbTestTypeImage.Image = Resources.driving_test_512;
                            break;


                        }
                }
            }
        }

        public int TestAppointmentID
        {
            get
            {
                return _TestAppointmentID;
            }
        }

        public int TestID
        {
            get
            {
                return _TestID;
            }
        }

        public ctrlSechduledTest()
        {
            InitializeComponent();
            clsThemeManager.ApplyDarkTheme(this);
        }

        public void LoadData(clsTestType.enTestType TestTypeID , int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;

            if (_TestAppointmentID != -1)
                _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);
            else
                {
                    MessageBox.Show("Something went wrong please try again", "stop", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }

            _LocalAppID = _TestAppointment.LDLAID;
            _LocalApp = clsLocalDrivingLicenseApplication.FindByLDLAID(_LocalAppID);
            

            if (_LocalApp == null)
            {
                MessageBox.Show("Something went wrong please try again", "stop", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }

            _TestID = _TestAppointment.TestID;

            lblLocalDrivingLicenseAppID.Text = _LocalAppID.ToString();

            clsLicenseClass licenseClass = clsLicenseClass.Find((clsLicenseClass.enLicenseClass)_LocalApp.LicenseClassID);
            lblDrivingClass.Text = licenseClass.ClassName;

            lblFullName.Text = _LocalApp.PersonFullName;
            lblTrial.Text = _LocalApp.TotalTrialsPerTest(_TestTypeID).ToString();

            lblDate.Text = _TestAppointment.AppointmentDate.ToString();
            lblFees.Text = _TestAppointment.PaidFees.ToString();

            lblTestID.Text = _TestAppointment.TestID != -1 ? _TestAppointment.TestID.ToString() : "Not Taken Yet";

        }

        private void ctrlSechduledTest_Load(object sender, EventArgs e)
        {

        }


    }
}
