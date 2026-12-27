using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;

namespace Business_Layer
{
    public class clsTestType
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enTestType { VisionTest = 1 , WrittenTest = 2 , StreetTest = 3};

        public enTestType ID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }

        public clsTestType()
        {
            this.ID = enTestType.VisionTest ;
            this.TestTypeTitle = "";
            this.TestTypeDescription = "";
            this.TestTypeFees = 0;

            Mode = enMode.AddNew;
        }

        private clsTestType(enTestType ID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            this.ID = ID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestTypeFees = TestTypeFees;

            Mode = enMode.Update;
        }

        public static clsTestType Find(enTestType TestTypeID)
        {
            string TestTypeTitle = ""; string TestTypeDescription = ""; decimal TestTypeFees = 0;

            if (TestTypesData.GetTestTypeByID((int)TestTypeID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))
            {
                return new clsTestType(TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            return null;
        }

        public static clsTestType Find(string TestTypeTitle)
        {
            int ID = -1 ; string TestTypeDescription = ""; decimal TestTypeFees = 0;

            if (TestTypesData.GetTestTypeByTitle(TestTypeTitle, ref ID, ref TestTypeDescription, ref TestTypeFees))
            {
                enTestType enumID = (enTestType)ID;

                return new clsTestType(enumID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            return null;
        }

        private bool _AddNew()
        {
            this.ID = (enTestType)TestTypesData.AddNewTestType(this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);

            return ((int)this.ID != -1);
        }

        private bool _Update()
        {
            return TestTypesData.UpdateTestType((int)this.ID, this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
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
            }

            return false;
        }

        public static bool IsExists(int TestTypeID)
        {
            return TestTypesData.IsTestTypeExistByID(TestTypeID);
        }

        public static bool IsExists(enTestType TestTypeID)
        {
            return TestTypesData.IsTestTypeExistByID((int)TestTypeID);
        }

        public static bool IsExists(string TestTypeTitle)
        {
            return TestTypesData.IsTestTypeExistByTitle(TestTypeTitle);
        }

        public static DataTable GetAllTestTypes()
        {
            return TestTypesData.GetAllTestTypes();
        }
    }
}