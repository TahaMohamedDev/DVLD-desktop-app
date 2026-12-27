using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;
using static System.Net.Mime.MediaTypeNames;

namespace Business_Layer
{
    public class clsApplication
    {
        // saving mode
        public enum enMode { AddNew = 0 , Update};
        public enMode Mode;


        // application types mode
        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };


        // application status mode
        public enum enAppStatus { New = 1 , Canceled = 2 , Completed = 3};


        // fields in database and fields i will use

        public int AppID { get; set; }
        public int ApplicantPersonID { get; set; }
        public clsPerson PersonInfo { get; set; }
        public string ApplicantFullName
        {
            get
            {
                return PersonInfo.FullName;
            }
        }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public clsApplicationType ApplicationTypeInfo { get; set; }
        public enAppStatus ApplicationStatus { get; set; }
        public string StatusText
        {
            get
            {

                switch (ApplicationStatus)
                {
                    case enAppStatus.New:
                        return "New";
                    case enAppStatus.Canceled:
                        return "Cancelled";
                    case enAppStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }

        }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUser UserInfo { get; set; }



        // public constructor for adding mode
        public clsApplication()
        {
            this.AppID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enAppStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }


        // private constructor for Finding 
        private clsApplication(int AppID , int ApplicantPersonID , DateTime ApplicationDate , int ApplicationTypeID , enAppStatus ApplicationStatus ,
            DateTime LastStatusDate , decimal PaidFees , int CreatedByUserID)
        {
            this.AppID = AppID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;

            this.ApplicationTypeInfo = clsApplicationType.Find(ApplicationTypeID);
            this.UserInfo = clsUser.Find(CreatedByUserID);
            this.PersonInfo = clsPerson.Find(ApplicantPersonID);

            Mode = enMode.Update;

        }


        // FindBaseApplication
        public static clsApplication FindBaseApplication(int AppID)
        {
            int ApplicantPersonID = -1, CreatedByUserID = -1, ApplicationTypeID = -1; byte ApplicationStatus = 0;
            DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;
            decimal PaidFees = 0;

            if (ApplicationsData.GetApplicationByApplicationID(AppID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus
                , ref LastStatusDate, ref PaidFees,
                ref CreatedByUserID))
            {
                return new clsApplication(AppID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, (enAppStatus)ApplicationStatus,
                    LastStatusDate, PaidFees, CreatedByUserID);
            }
            else
                return null;

        }


        // AddNew
        private bool _AddNewApplication()
        {
            byte Status = (byte)this.ApplicationStatus;
            this.AppID = ApplicationsData.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, Status, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);


            return this.AppID != -1;
        }


        // Update
        private bool _UpdateApplication()
        {
            byte Status = (byte)this.ApplicationStatus;
            return ApplicationsData.UpdateApplication(this.AppID, this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, Status, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }


        // Save
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewApplication())
                        {
                            Mode = enMode.Update;
                            return true;
                        }

                        return false;
                    }
                case enMode.Update:
                    {
                        return _UpdateApplication();
                    }
                default:
                    break;
            }

            return false;
        }


        // Delete
        public bool Delete()
        {
            return ApplicationsData.DeleteApplication(this.AppID);
        }


        // Is Exist
        public static bool IsExists(int AppID)
        {
            return ApplicationsData.IsExistsByApplicationID(AppID);
        }



        // update status to cancel
        public bool Cancel()
        {
            return ApplicationsData.UpdateStatus(AppID, 2);
        }



        // update status to complete
        public bool SetComplete()
        {
            return ApplicationsData.UpdateStatus(AppID, 3);
        }





        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            return ApplicationsData.DoesPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }

        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return DoesPersonHaveActiveApplication(this.ApplicantPersonID, ApplicationTypeID);
        }

        public static int GetActiveApplicationID(int PersonID, clsApplication.enApplicationType ApplicationTypeID)
        {
            return ApplicationsData.GetActiveApplicationID(PersonID, (int)ApplicationTypeID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplication.enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return ApplicationsData.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }

        public int GetActiveApplicationID(clsApplication.enApplicationType ApplicationTypeID)
        {
            return GetActiveApplicationID(this.ApplicantPersonID, ApplicationTypeID);
        }

    }
}
