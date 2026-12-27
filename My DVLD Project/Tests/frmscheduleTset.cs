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

namespace My_DVLD_Project.Tests
{
    public partial class frmscheduleTest : Form
    {
        private int _LDLAID;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private int _TestAppointment;


        public frmscheduleTest(int LocalDrivingLicenseID , clsTestType.enTestType TestTypeID, int TestAppointment = -1)
        {
            InitializeComponent();

            _LDLAID = LocalDrivingLicenseID;
            _TestAppointment = TestAppointment;
            _TestTypeID = TestTypeID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlSeheduleTest1_Load(object sender, EventArgs e)
        {
            ctrlSeheduleTest1.TestTypeID = _TestTypeID;
            ctrlSeheduleTest1.LoadInfo(_LDLAID, _TestAppointment);
        }
    }
}
