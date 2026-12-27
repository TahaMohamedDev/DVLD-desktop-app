using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
    public class clsInternationalLicense : clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public int LocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }

        public clsDriver DriverInfo;


        public clsInternationalLicense()

        {
            //here we set the applicaiton type to New International License.
            this.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.LocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;

            this.IsActive = true;


            Mode = enMode.AddNew;

        }

        public clsInternationalLicense(int ApplicationID, int ApplicantPersonID,
            DateTime ApplicationDate,
             enAppStatus ApplicationStatus, DateTime LastStatusDate,
             float PaidFees, int CreatedByUserID,
             int InternationalLicenseID, int DriverID, int IssuedUsingLocalLicenseID,
            DateTime IssueDate, DateTime ExpirationDate, bool IsActive)

        {
            //this is for the base class

            base.AppID = ApplicationID;
            base.ApplicantPersonID = ApplicantPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            base.ApplicationStatus = ApplicationStatus;
            base.LastStatusDate = LastStatusDate;
            base.PaidFees = (decimal)PaidFees;
            base.CreatedByUserID = CreatedByUserID;

            this.InternationalLicenseID = InternationalLicenseID;
            this.AppID = ApplicationID;
            this.DriverID = DriverID;
            this.LocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;

            this.DriverInfo = clsDriver.FindDriverByDriverID(this.DriverID);

            Mode = enMode.Update;
        }


        public static clsInternationalLicense FindInternationalLicenseByID(int InternationalLicenseID)
        {
            int ApplicationID = -1 , DriverID = -1 , LocalLicenseID = -1 , CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            bool IsActive = false;


            if(InternationalLicensesData.GetInternationalLicenseByID(InternationalLicenseID , ref ApplicationID , ref DriverID , ref LocalLicenseID
                , ref IssueDate , ref ExpirationDate , ref IsActive , ref CreatedByUserID))

            {
                clsApplication application = clsApplication.FindBaseApplication(ApplicationID);


                return new clsInternationalLicense(ApplicationID , application.ApplicantPersonID
                    , application.ApplicationDate , application.ApplicationStatus , application.LastStatusDate
                    , (float)application.PaidFees , application.CreatedByUserID , InternationalLicenseID, DriverID, LocalLicenseID, IssueDate, ExpirationDate,
                    IsActive);
            }

            return null;

        }

        private bool _AddNewInternationalLicense()
        {
            //call DataAccess Layer 

            this.InternationalLicenseID =
                InternationalLicensesData.AddNewInternationalLicense(this.AppID, this.DriverID, this.LocalLicenseID,
               this.IssueDate, this.ExpirationDate,
               this.IsActive, this.CreatedByUserID);


            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateInternationalLicense()
        {
            //call DataAccess Layer 

            return InternationalLicensesData.UpdateInternationalLicense(
                this.InternationalLicenseID, this.AppID, this.DriverID, this.LocalLicenseID,
               this.IssueDate, this.ExpirationDate,
               this.IsActive, this.CreatedByUserID);
        }


        public bool Save()
        {

            //Because of inheritance first we call the save method in the base class,
            //it will take care of adding all information to the application table.
            base.Mode = (clsApplication.enMode)Mode;

            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateInternationalLicense();

            }

            return false;
        }

        public bool Delete()
        {
            return InternationalLicensesData.DeleteInternationalLicense(this.InternationalLicenseID);
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return InternationalLicensesData.GetAllInternationalLicenses();
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return InternationalLicensesData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return InternationalLicensesData.GetDriverInternationalLicenses(DriverID);
        }

    }
}

