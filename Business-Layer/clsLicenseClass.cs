using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
    public class clsLicenseClass
    {
        public enum enMode { AddNew = 0 , Update};
        public enMode Mode;
        public enum enLicenseClass
        {
            SmallMotorcycle = 1,
            HeavyMotorcycle = 2,
            OrdinaryDriving = 3,
            Commercial = 4,
            Agricultural = 5,
            SmallAndMediumBus = 6,
            TruckAndHeavyVehicle = 7
        };

        public enLicenseClass ID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MinimumAllowedAge { get; set; }
        public byte DefaultValidityLength { get; set; }
        public float Fees { get; set; }


        public clsLicenseClass()
        {
            this.ID = enLicenseClass.OrdinaryDriving; 
            this.ClassName = "";
            this.ClassDescription = "";
            this.MinimumAllowedAge = 18;
            this.DefaultValidityLength = 10;
            this.Fees = 0;

            Mode = enMode.AddNew;
        }

        private clsLicenseClass(enLicenseClass ID, string ClassName, string ClassDescription,
                                byte MinimumAllowedAge, byte DefaultValidityLength, float ClassFees)
        {
            this.ID = ID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.Fees = ClassFees;

            Mode = enMode.Update;
        }


        public static clsLicenseClass Find(enLicenseClass ID)
        {
            int id = (int)ID; byte MinimumAllowedAge = 1, DefaultValidityLength = 1;
            string ClassName = "", ClassDescription = "";
            float Fees = 0;

            if (LicenseClassesData.GetClassByID(id, ref ClassName, ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref Fees))
            {
                return new clsLicenseClass((enLicenseClass)id, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, Fees);
            }
            else
                return null;

        }

        public static clsLicenseClass Find(string ClassName)
        {
            int id = -1 ; byte MinimumAllowedAge = 1, DefaultValidityLength = 1;
            string ClassDescription = "";
            float Fees = 0;

            if(LicenseClassesData.GetClassByName(ClassName,ref id , ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength , ref Fees))
            {
                return new clsLicenseClass((enLicenseClass)id, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, Fees);
            }
            else
                return null;
        }


        private bool _AddNew()
        {
            this.ID = (enLicenseClass)LicenseClassesData.AddNewLicenseClass(this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.DefaultValidityLength, this.Fees);

            return (int)this.ID != -1;
        }

        private bool _Update()
        {
            int id = (int)this.ID;
            return LicenseClassesData.UpdateLicenseClass(id ,this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.DefaultValidityLength, this.Fees);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if(_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _Update();
                default:
                    break;
            }

            return false;
        }

        public static DataTable GetAllLicenseClasses()
        {
            return LicenseClassesData.GetAllLicenseClasses();
        }

        public static bool IsExists(enLicenseClass LicenseClassID)
        {
            return LicenseClassesData.IsLicenseClassExistByID((int)LicenseClassID);
        }

        public static bool IsExists(int LicenseClassID)
        {
            return LicenseClassesData.IsLicenseClassExistByID(LicenseClassID);
        }

        public static bool IsExists(string ClassName)
        {
            return LicenseClassesData.IsLicenseClassExistByName(ClassName);
        }


    }
}
