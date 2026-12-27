using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Layer;
using System.Security.Cryptography;

namespace Business_Layer
{
    public class clsUser
    {
        enum enMode { AddNew = 0 , Update}
        private enMode _Mode;

        public int UserID { get; private set; }
        public int PersonID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsPerson PersonInfo;

        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.Username = "";
            this.IsActive = false;
            this.Password = "";


            _Mode = enMode.AddNew;
        }

        private clsUser(int UserID , int PersonID , string Username , string Password , bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.Username = Username;
            this.Password = Password;
            this.IsActive = IsActive;
            PersonInfo = clsPerson.Find(PersonID);

            _Mode = enMode.Update;
        }

        public static clsUser Find(int UserID)
        {
            int PersonID = -1;
            string Username = "", Password = "";
            bool IsActive = false;

            if (UserData.GetUserByUserID(UserID, ref PersonID, ref Username, ref Password, ref IsActive))
            {
                return new clsUser(UserID, PersonID, Username, Password, IsActive);
            }
            else
                return null;
        }

        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string Username = "", Password = "";
            bool IsActive = false;

            if (UserData.GetUserByPersonID(PersonID, ref UserID, ref Username, ref Password, ref IsActive))
            {
                return new clsUser(UserID, PersonID, Username, Password, IsActive);
            }
            else
                return null;
        }

        public static clsUser Find(string Username , string Password)
        {
            int UserID = -1, PersonID = -1;
            bool IsActive = false;

            if (UserData.GetUserByUsernameAndPassword(Username, Password, ref UserID, ref PersonID, ref IsActive))
            {
                return new clsUser(UserID, PersonID, Username, Password, IsActive);
            }
            else
                return null;
        }

        public static string ComputeHash(string input)
        {
            //SHA is Secutred Hash Algorithm.
            // Create an instance of the SHA-256 algorithm
            using (SHA256 sha256 = SHA256.Create())
            {
                // Compute the hash value from the UTF-8 encoded input string
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));


                // Convert the byte array to a lowercase hexadecimal string
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private bool _AddNewUser()
        {
            string HashedPassword = ComputeHash(this.Password);

            this.UserID = UserData.AddNewUser(this.PersonID, this.Username, HashedPassword, this.IsActive);

            return UserID != -1;
        }

        private bool _UpdateUser()
        {
            string HashedPassword = ComputeHash(this.Password);

            return UserData.UpdateUser(this.UserID, this.Username, HashedPassword, this.IsActive);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewUser())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                case enMode.Update:
                    {
                        return _UpdateUser();
                    }
            }

            return false;
        }

        public static bool Delete(int UserID)
        {
            return UserData.DeleteUser(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return UserData.GetAllUsers();
        }

        public static bool IsExists(int UserID)
        {
            return UserData.IsUserExistByUserID(UserID);
        }

        public static bool IsExists(string Username)
        {
            return UserData.IsUserExistByUsername(Username);
        }

        public static bool IsExistsByPersonID(int PersonID)
        {
            return UserData.IsUserExistByPersonID(PersonID);
        }

    }
}
