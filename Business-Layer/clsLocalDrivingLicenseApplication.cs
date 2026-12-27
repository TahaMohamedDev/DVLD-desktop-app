using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;
using DVLD_Buisness;

namespace Business_Layer
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode;

        public int LDLAID { get; set; }
        public int LicenseClassID { get; set; }

        public clsLicenseClass LicenseClassInfo;

        public string PersonFullName
        {
            get
            {

                clsPerson Person = clsPerson.Find(ApplicantPersonID);

                return Person.FullName;
            }
        }

        public clsLocalDrivingLicenseApplication()
        {

            this.LDLAID = -1;
            this.LicenseClassID = -1;

            Mode = enMode.AddNew;
        }


        private clsLocalDrivingLicenseApplication(int LDLAID, int AppID, int ApplicantPersonID,
            DateTime ApplicationDate, int ApplicationTypeID, enAppStatus ApplicationStatus,
            DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID , int LicenseClassID) 
        {
            this.LDLAID = LDLAID;
            this.LicenseClassID = LicenseClassID;

            this.AppID = AppID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;

            LicenseClassInfo = clsLicenseClass.Find((clsLicenseClass.enLicenseClass) LicenseClassID);

            Mode = enMode.Update;
        }


        public static clsLocalDrivingLicenseApplication FindByLDLAID(int LDLAID)
        {
            int LicenseClassID = -1;
            int AppID = -1;

            bool IsFound = LocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByID(LDLAID, ref AppID, ref LicenseClassID);

            if (IsFound)
            {
                clsApplication Application = clsApplication.FindBaseApplication(AppID);

                return new clsLocalDrivingLicenseApplication(LDLAID, AppID, Application.ApplicantPersonID, Application.ApplicationDate,
                    Application.ApplicationTypeID, Application.ApplicationStatus, Application.LastStatusDate, Application.PaidFees
                    , Application.CreatedByUserID, LicenseClassID);
            }
            else
                return null;


        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID(int AppID)
        {
            int LicenseClassID = -1;
            int LDLAID = -1;

            bool IsFound = LocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByApplicationID(AppID, ref LDLAID, ref LicenseClassID);

            if (IsFound)
            {
                clsApplication Application = clsApplication.FindBaseApplication(AppID);

                return new clsLocalDrivingLicenseApplication(LDLAID, AppID, Application.ApplicantPersonID, Application.ApplicationDate,
                    Application.ApplicationTypeID, Application.ApplicationStatus, Application.LastStatusDate, Application.PaidFees
                    , Application.CreatedByUserID, LicenseClassID);
            }
            else
                return null;


        }

        private bool _AddNewLocalDrivingLicenseApplication()
        {

            this.LDLAID = LocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(this.AppID, this.LicenseClassID);

            return this.LDLAID != -1;

        }

        private bool _UpdateLocalDrivingLicenseApplication()
        {

            return LocalDrivingLicenseApplicationData.UpdateLocalDrivingLicenseApplication(this.LDLAID, this.AppID, this.LicenseClassID);
        }

        public bool Save()
        {
            base.Mode = (clsApplication.enMode) Mode;

            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewLocalDrivingLicenseApplication())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                case enMode.Update:
                    return _UpdateLocalDrivingLicenseApplication();
                default:
                    break;
            }

            return false;
        }

        public bool Delete(int LDLAID)
        {
            //clsLocalDrivingLicenseApplication local = clsLocalDrivingLicenseApplication.FindByLDLAID(LDLAID);

            //if (local == null)
            //    return false;

            if (LocalDrivingLicenseApplicationData.DeleteLocalDrivingLicenseApplication(LDLAID))
            {
                return base.Delete();
            }
            else
                return false;

        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return LocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplications();
        }




        // abo-hadhoud methods

        public bool DoesPassTestType(clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationData.DoesPassTestType(this.LDLAID, (int)TestTypeID);
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool DoesPassPreviousTest(clsTestType.enTestType CurrentTestType)
        {

            switch (CurrentTestType)
            {
                case clsTestType.enTestType.VisionTest:
                    //in this case no required prvious test to pass.
                    return true;

                case clsTestType.enTestType.WrittenTest:
                    //Written Test, you cannot sechdule it before person passes the vision test.
                    //we check if pass visiontest 1.

                    return this.DoesPassTestType(clsTestType.enTestType.VisionTest);


                case clsTestType.enTestType.StreetTest:

                    //Street Test, you cannot sechdule it before person passes the written test.
                    //we check if pass Written 2.
                    return this.DoesPassTestType(clsTestType.enTestType.WrittenTest);

                default:
                    return false;
            }
        }

        public bool DoesAttendTestType(clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationData.DoesAttendTestType(this.LDLAID, (int)TestTypeID);
        }

        public byte TotalTrialsPerTest(clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationData.TotalTrialsPerTest(this.LDLAID, (int)TestTypeID);
        }

        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)

        {
            return LocalDrivingLicenseApplicationData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public static bool AttendedTest(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)

        {
            return LocalDrivingLicenseApplicationData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID) > 0;
        }

        public bool AttendedTest(clsTestType.enTestType TestTypeID)

        {
            return LocalDrivingLicenseApplicationData.TotalTrialsPerTest(this.LDLAID, (int)TestTypeID) > 0;
        }

        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {

            return LocalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool IsThereAnActiveScheduledTest(clsTestType.enTestType TestTypeID)
        {

            return LocalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(this.LDLAID, (int)TestTypeID);
        }

        public clsTest GetLastTestPerTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTest.FindLastTestPerPersonAndLicenseClass(this.ApplicantPersonID, this.LicenseClassID, TestTypeID);
        }

        public byte GetPassedTestCount()
        {
            return clsTest.GetPassedTestCount(this.LDLAID);
        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return clsTest.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public bool PassedAllTests()
        {
            return clsTest.PassedAllTests(this.LDLAID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            //if total passed test less than 3 it will return false otherwise will return true
            return clsTest.PassedAllTests(LocalDrivingLicenseApplicationID);
        }

        public int IssueLicenseForTheFirstTime(string Notes, int CreatedByUserID)
        {
            int DriverID = -1;

            clsDriver Driver = clsDriver.FindDriverByPersonID(this.ApplicantPersonID);

            if (Driver == null)
            {
                //we check if the driver already there for this person.
                Driver = new clsDriver();

                Driver.PersonID = this.ApplicantPersonID;
                Driver.CreatedByUserID = CreatedByUserID;
                if (Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = Driver.DriverID;
            }
            //now we diver is there, so we add new licesnse

            clsLicense License = new clsLicense();
            License.ApplicationID = this.AppID;
            License.DriverID = DriverID;
            License.LicenseClassID = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            License.Notes = Notes;
            License.PaidFees = this.LicenseClassInfo.Fees;
            License.IsActive = true;
            License.IssueReason = clsLicense.enIssueReason.FirstTime;
            License.CreatedByUserID = CreatedByUserID;

            if (License.Save())
            {
                //now we should set the application status to complete.
                this.SetComplete();

                return License.LicenseID;
            }

            else
                return -1;
        }

        public bool IsLicenseIssued()
        {
            return (GetActiveLicenseID() != -1);
            
        }

        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(this.ApplicantPersonID, this.LicenseClassID);
        }





        // will come back later

        public static bool IsPersonHasAnActiveApplicationForThisLicenseClass(int PersonID, int LicenseClassID)
        {
            return LocalDrivingLicenseApplicationData.IsPersonHasAnActiveApplicationForThisLicenseClass(PersonID, LicenseClassID);
        }

        public static int NumberOfPassedTests(int LDLAID)
        {
            return LocalDrivingLicenseApplicationData.GetNumberOfPassedTests(LDLAID);
        }


    }
}
