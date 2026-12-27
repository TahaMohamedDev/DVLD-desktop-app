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
using static Business_Layer.clsTestType;

namespace My_DVLD_Project.Tests
{
    public partial class frmListTestAppointments : Form
    {
        private enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };
        private enTestType _Mode;

        private int LDLAID;
        private clsTestType.enTestType TestTypeID;
        private DataTable dtAppointments;

        public frmListTestAppointments(int LDLAID , clsTestType.enTestType TestType)
        {
            InitializeComponent();

            clsThemeManager.ApplyDarkTheme(this);

            this.LDLAID = LDLAID;

            TestTypeID = TestType;

            _Mode = (enTestType)TestType;


        }

        private void _RecordsCount()
        {
            lblRecordsCount.Text = dgvListAppointments.RowCount.ToString();
        }

        private void _LoadDataInfo()
        {
            if(LDLAID != -1)
                ctrlLocalDrivingLicenseApplication1.LoadLocalApplicationInfoByLocalApplicationID(LDLAID);

            switch (_Mode)
            {
                case enTestType.VisionTest:
                    {
                        lblTitle.Text = "Vision Test Appointment";
                        pbTestTypeImage.Image = Resources.Vision_5121;
                        break;
                    }
                case enTestType.WrittenTest:
                    {
                        lblTitle.Text = "Written Test Appointment";
                        pbTestTypeImage.Image = Resources.Written_Test_512;
                        break;
                    }
                case enTestType.StreetTest:
                    {
                        lblTitle.Text = "Street Test Appointment";
                        pbTestTypeImage.Image = Resources.Schedule_Test_512;
                        break;
                    }
                default:
                    break;
            }

        }

        private void _Refresh()
        {
            dtAppointments = clsTestAppointment.GetAllAppointmentsPerLocalAppAndTestType(LDLAID, (int)TestTypeID);
            dgvListAppointments.DataSource = dtAppointments;
            _RecordsCount();
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadDataInfo();
            _Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLDLAID(LDLAID);

            // check if he has an active appointment

            if (localDrivingLicenseApplication.IsThereAnActiveScheduledTest((clsTestType.enTestType)TestTypeID))
            {
                MessageBox.Show("This Application is already has an active Appointment..!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }


            clsTest LastTest = localDrivingLicenseApplication.GetLastTestPerTestType(TestTypeID);

            if (LastTest == null)
            {
                frmscheduleTest frm1 = new frmscheduleTest(LDLAID, TestTypeID);
                frm1.ShowDialog();
                frmListTestAppointments_Load(null, null);
                return;
            }

            //if person already passed the test s/he cannot retake it.
            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before, you can only retake failed test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmscheduleTest frm2 = new frmscheduleTest
                (LastTest.TestAppointmentInfo.LDLAID, TestTypeID);
            frm2.ShowDialog();
            frmListTestAppointments_Load(null, null);
            
            
            //---




        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // if the appointment is not locked

            int TestAppointmentID = (int)dgvListAppointments.CurrentRow.Cells[0].Value;


            frmscheduleTest frm = new frmscheduleTest(LDLAID, TestTypeID , TestAppointmentID);
            frm.ShowDialog();

            _Refresh();

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int testappointment = (int)dgvListAppointments.CurrentRow.Cells[0].Value;
            frmTakeTest frm = new frmTakeTest(TestTypeID, testappointment);

            frm.ShowDialog();

            _Refresh();
        }
    }
}
