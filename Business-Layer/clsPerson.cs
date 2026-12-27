using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Data_Layer;

namespace Business_Layer
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0 , Update}
        enMode _Mode;

        public int PersonID { get; private set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }

        }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int CountryID { get; set; }
        public clsCountry CountryInfo;

        public string ImagePath { get; set; }


        private clsPerson(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
             DateTime DateOfBirth, byte Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gender;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.CountryID = CountryID;
            CountryInfo = clsCountry.Find(CountryID);
            this.ImagePath = ImagePath;

            _Mode = enMode.Update;
        }

        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth =DateTime.Now;
            this.Gender = 0;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.CountryID = -1;
            this.ImagePath = "";


            _Mode = enMode.AddNew;
        }

        public static clsPerson Find(int PersonID)
        {
            string NationalNo = "" , FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            byte Gender = 0;
            int CountryID = 0;

            if (PersonData.GetPersonByID(PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName,
                ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, CountryID, ImagePath);
            }
            else
                return null; 

        }
        public static clsPerson Find(string NationalNo)
        {
            int PersonID = -1; 
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            byte Gender = 0;
            int CountryID = 0;

            if (PersonData.GetPersonByNationalNo(NationalNo, ref PersonID, ref FirstName, ref SecondName, ref ThirdName,
                ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, CountryID, ImagePath);
            }
            else
                return null;

        }

        private bool _AddNew()
        {
            this.PersonID = PersonData.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gender, this.Address,
                this.Phone, this.Email, this.CountryID, this.ImagePath);

            return PersonID != -1;
        }
        private bool _Update()
        {
            return PersonData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gender,
                this.Address, this.Phone, this.Email, this.CountryID, this.ImagePath);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNew())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                case enMode.Update:
                    {
                        return _Update();
                    }

            }

            return false;
        }

        public static bool Delete(int PersonID)
        {
            string ImagePath = PersonData.GetPersonImagePath(PersonID);

            if (PersonData.IsPersonExistsByID(PersonID))
            {
                if (PersonData.DeletePerson(PersonID))
                {
                    if (!string.IsNullOrEmpty(ImagePath) && File.Exists(ImagePath))
                    {
                        try
                        {
                            File.Delete(ImagePath);

                        }
                        catch
                        {

                        }
                    }
                    return true;
                }
                else
                    return false;
            }
            else
                return false;

        }

        public static DataTable GetAllPeople()
        {
            return PersonData.GetAllPeople();
        }

        public static bool IsExist(int PersonID)
        {
            return PersonData.IsPersonExistsByID(PersonID);
        }

        public static bool IsExist(string NationalNo)
        {
            return PersonData.IsPersonExistsByNationalNumber(NationalNo);
        }


    }
}
