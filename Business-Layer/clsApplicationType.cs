using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
    public class clsApplicationType
    {
        enum enMode { AddNew = 0 , Update}
        private enMode _Mode;
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }

        public clsApplicationType()

        {
            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationFees = 0;
            _Mode = enMode.AddNew;

        }

        private clsApplicationType(int ApplicationTypeID , string ApplicationTypeTitle , decimal ApplicationFees)
        {
            this.ApplicationTypeID = ApplicationTypeID;

            this.ApplicationTypeTitle = ApplicationTypeTitle;

            this.ApplicationFees = ApplicationFees;

            _Mode = enMode.Update;
        }


        public static clsApplicationType Find(int ApplicationTypeID)
        {
            string ApplicationTypeTitle = ""; decimal ApplicationFees = 0;

            if(ApplicationTypesData.GetApplicationTypeByID(ApplicationTypeID , ref ApplicationTypeTitle , ref ApplicationFees))
            {
                return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            }
            else
            {
                return null;
            }    

        }

        public static clsApplicationType Find(string ApplicationTypeTitle)
        {
            int ApplicationTypeID = -1; decimal ApplicationFees = 0;

            if(ApplicationTypesData.GetApplicationTypeByTitle(ApplicationTypeTitle , ref ApplicationTypeID , ref ApplicationFees))
            {
                return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            }
            else
            {
                return null;
            }    

        }

        private bool _AddNew()
        {
            this.ApplicationTypeID = ApplicationTypesData.AddNewApplicationType(this.ApplicationTypeTitle, this.ApplicationFees);

            if (this.ApplicationTypeID != -1)
                return true;
            else
                return false;
        }

        private bool _Update()
        {
            return ApplicationTypesData.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {

                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _Update();

            }

            return false;
        }

        public static bool IsExists(int ApplicationTypeID)
        {
            return ApplicationTypesData.IsApplicationTypeExistByID(ApplicationTypeID);
        }

        public static bool IsExists(string ApplicationTypeTitle)
        {
            return ApplicationTypesData.IsApplicationTypeExistByTitle(ApplicationTypeTitle);
        }

        public static DataTable GetAllApplicationTypes()
        {
            return ApplicationTypesData.GetAllApplicationTypes();
        }

    }
}
