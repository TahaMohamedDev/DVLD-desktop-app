using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
    public class clsTestAppointment
    {
        enum enMode { AddNew = 0 , Update}
        enMode Mode;

        public int TestAppointmentID { get; set; }
        public clsTestType.enTestType TestTypeID { get; set; }
        public int LDLAID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public clsApplication RetakeTestApplicationInfo { get; set; }
        public int TestID
        {
            get { return _GetTestID(); }

        }


        public clsTestAppointment()
        {
            this.TestAppointmentID = -1;
            this.TestTypeID = clsTestType.enTestType.VisionTest;
            this.LDLAID = -1;
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.IsLocked = false;
            this.RetakeTestApplicationID = -1;

            Mode = enMode.AddNew;
        }

        private clsTestAppointment(int TestAppointmentID, clsTestType.enTestType TestTypeID , int LDLAID , DateTime AppointmentDate , decimal PaidFees , int CreatedByUserID , bool IsLocked , int RetakeTestApplicationID)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LDLAID = LDLAID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID ;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;

            RetakeTestApplicationInfo = clsApplication.FindBaseApplication(RetakeTestApplicationID);

            Mode = enMode.Update;

        }

        public static clsTestAppointment Find(int TestAppointmentID)
        {
            int TestTypeID = -1, LDLAID = -1, CreatedByUserID = -1, RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            bool IsLocked = false;


            if (TestAppointmentsData.GetTestAppointmentByID(TestAppointmentID, ref TestTypeID, ref LDLAID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointment(TestAppointmentID, (clsTestType.enTestType)TestTypeID, LDLAID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }
            else
                return null;

        }

        public static clsTestAppointment GetLastTestAppointment(int LDLAID, clsTestType.enTestType TestTypeID)
        {
            int TestAppointmentID = -1, CreatedByUserID = -1, RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            bool IsLocked = false;

            if(TestAppointmentsData.GetLastTestAppointment(LDLAID,(int)TestTypeID,ref TestAppointmentID,ref AppointmentDate,ref PaidFees,ref CreatedByUserID,ref IsLocked,ref RetakeTestApplicationID))
            {
                return new clsTestAppointment(TestAppointmentID, TestTypeID, LDLAID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }
            else
                return null;


        }

        private bool _AddNewAppointment()
        {
            this.TestAppointmentID = TestAppointmentsData.AddNewTestAppointment((int)this.TestTypeID, this.LDLAID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);

            return this.TestAppointmentID != -1;
        }

        private bool _UpdateAppointment()
        {
            return TestAppointmentsData.UpdateTestAppointment(this.TestAppointmentID ,(int)this.TestTypeID, this.LDLAID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewAppointment())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                case enMode.Update:
                    return _UpdateAppointment();
                default:
                    break;
            }

            return false;
        }

        public static bool Delete(int TestAppointmentID)
        {
            return TestAppointmentsData.DeleteTestAppointment(TestAppointmentID);
        }

        public static DataTable GetAllAppointmentsPerLocalAppAndTestType(int LDLAID , int TestTypeID)
        {
            return TestAppointmentsData.GetApplicationTestAppointmentsPerTestType(LDLAID,TestTypeID);
        }

        public static DataTable GetAllAppointments()
        {
            return TestAppointmentsData.GetAllTestAppointments();
        }

        private int _GetTestID()
        {
            return TestAppointmentsData.GetTestID(TestAppointmentID);
        }

        public static bool IsThereAnActiveAppointment(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return TestAppointmentsData.IsThereAnActiveAppointment(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

    }
}
