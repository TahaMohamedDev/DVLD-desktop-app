using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Data_Layer
{
    public static class PersonData
    {
        public static bool GetPersonByID(int PersonID , ref string NationalNo , ref string FirstName , ref string SecondName, ref string ThirdName, ref string LastName, 
            ref DateTime DateOfBirth ,ref byte Gender ,ref string Address , ref string Phone , ref string Email , ref int CountryID , ref string ImagePath )
        {
            bool isfound = false;

            string query = "SELECT * FROM People WHERE PersonID = @PersonID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            isfound = true;

                            NationalNo = (string)reader["NationalNo"];
                            FirstName = (string)reader["FirstName"];
                            SecondName = (string)reader["SecondName"];

                            if (reader["ThirdName"] != DBNull.Value)
                                ThirdName = (string)reader["ThirdName"];
                            else
                                ThirdName = "";

                            LastName = (string)reader["LastName"];
                            DateOfBirth = (DateTime)reader["DateOfBirth"];

                            //object RGender = reader["Gendor"]
                            Gender = Convert.ToByte(reader["Gendor"]);
                            Address = (string)reader["Address"];
                            Phone = (string)reader["Phone"];

                            if (reader["Email"] != DBNull.Value)
                                Email = (string)reader["Email"];
                            else
                                Email = "";

                            CountryID = (int)reader["NationalityCountryID"];

                            if (reader["ImagePath"] != DBNull.Value)
                                ImagePath = (string)reader["ImagePath"];
                            else
                                ImagePath = "";

                        }


                    }


                    
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                isfound = false;
            }

            return isfound;
        }

        public static bool GetPersonByNationalNo(string NationalNo,ref int PersonID, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
            ref DateTime DateOfBirth, ref byte Gender, ref string Address, ref string Phone, ref string Email, ref int CountryID, ref string ImagePath)
        {
            bool isfound = false;

            string query = "SELECT * FROM People WHERE NationalNo = @NationalNo";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isfound = true;

                            //NationalNo = (string)reader["NationalNo"];
                            PersonID = (int)reader["PersonID"];
                            FirstName = (string)reader["FirstName"];
                            SecondName = (string)reader["SecondName"];

                            if (reader["ThirdName"] != DBNull.Value)
                                ThirdName = (string)reader["ThirdName"];
                            else
                                ThirdName = "";

                            LastName = (string)reader["LastName"];
                            DateOfBirth = (DateTime)reader["DateOfBirth"];
                            Gender = (byte)reader["Gendor"];
                            Address = (string)reader["Address"];
                            Phone = (string)reader["Phone"];

                            if (reader["Email"] != DBNull.Value)
                                Email = (string)reader["Email"];
                            else
                                Email = "";

                            CountryID = (int)reader["NationalityCountryID"];

                            if (reader["ImagePath"] != DBNull.Value)
                                ImagePath = (string)reader["ImagePath"];
                            else
                                ImagePath = "";

                        }


                    }



                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                isfound = false;
            }

            return isfound;

        }

        public static int AddNewPerson(string NationalNo,  string FirstName,  string SecondName,  string ThirdName,  string LastName,
             DateTime DateOfBirth,  byte Gender,  string Address,  string Phone,  string Email,  int CountryID,  string ImagePath)
        {
            int PersonID = -1;

            string query = @"INSERT INTO [dbo].[People]
                                       ([NationalNo]
                                       ,[FirstName]
                                       ,[SecondName]
                                       ,[ThirdName]
                                       ,[LastName]
                                       ,[DateOfBirth]
                                       ,[Gendor]
                                       ,[Address]
                                       ,[Phone]
                                       ,[Email]
                                       ,[NationalityCountryID]
                                       ,[ImagePath])
                                 VALUES
                                       (@NationalNo
                                       ,@FirstName
                                       ,@SecondName
                                       ,@ThirdName
                                       ,@LastName
                                       ,@DateOfBirth
                                       ,@Gender
                                       ,@Address
                                       ,@Phone
                                       ,@Email
                                       ,@NationalityCountryID
                                       ,@ImagePath);
                                 SELECT SCOPE_IDENTITY();";


            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@SecondName", SecondName);

                    if(!string.IsNullOrEmpty(ThirdName))
                        command.Parameters.AddWithValue("@ThirdName", ThirdName);
                    else
                        command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
                        

                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    command.Parameters.AddWithValue("@Gender", Gender);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@Phone", Phone);

                    if(!string.IsNullOrEmpty(Email))
                        command.Parameters.AddWithValue("@Email", Email);
                    else
                        command.Parameters.AddWithValue("@Email", DBNull.Value);

                    command.Parameters.AddWithValue("@NationalityCountryID",CountryID);

                    if(!string.IsNullOrEmpty(ImagePath))
                        command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    else
                        command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    connection.Open();

                    object Result = command.ExecuteScalar();

                    if(int.TryParse(Result.ToString() ,out int RetrivedID))
                    {
                        PersonID = RetrivedID;
                    }

                }

            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                PersonID = -1;
            }

            return PersonID;
        }

        public static bool UpdatePerson(int PersonID ,string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
             DateTime DateOfBirth, byte Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            int RowsAffected = 0;

            string query = @"UPDATE [dbo].[People]
                               SET [NationalNo] = @NationalNo
                                  ,[FirstName] = @FirstName
                                  ,[SecondName] = @SecondName
                                  ,[ThirdName] = @ThirdName
                                  ,[LastName] = @LastName
                                  ,[DateOfBirth] = @DateOfBirth
                                  ,[Gendor] = @Gender
                                  ,[Address] = @Address
                                  ,[Phone] = @Phone
                                  ,[Email] = @Email
                                  ,[NationalityCountryID] = @NationalityCountryID
                                  ,[ImagePath] = @ImagePath
                             WHERE PersonID = @PersonID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@SecondName", SecondName);

                    if (!string.IsNullOrEmpty(ThirdName))
                        command.Parameters.AddWithValue("@ThirdName", ThirdName);
                    else
                        command.Parameters.AddWithValue("@ThirdName", DBNull.Value);


                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    command.Parameters.AddWithValue("@Gender", Gender);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@Phone", Phone);

                    if (!string.IsNullOrEmpty(Email))
                        command.Parameters.AddWithValue("@Email", Email);
                    else
                        command.Parameters.AddWithValue("@Email", DBNull.Value);

                    command.Parameters.AddWithValue("@NationalityCountryID", CountryID);

                    if (!string.IsNullOrEmpty(ImagePath))
                        command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    else
                        command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();


                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                RowsAffected = 0;
            }

            return RowsAffected > 0;
        }

        public static bool DeletePerson(int PersonID)
        {
            int RowsAffected = 0;

            string query = "DELETE FROM People WHERE PersonID = @PersonID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();

                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                RowsAffected = 0;
            }

            return RowsAffected > 0;
        }

        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM vwPeople";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            return dt;
        }

        public static bool IsPersonExistsByID(int PersonID)
        {
            bool isfound = false;

            string query = "SELECT 1 FROM People WHERE PersonID = @PersonID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PersonID", PersonID);


                    connection.Open();

                    object Result = command.ExecuteScalar();

                    if (Result != null)
                    {
                        isfound = true;
                    }
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                isfound = false;
            }

            return isfound;
        }

        public static bool IsPersonExistsByNationalNumber(string NationalNo)
        {
            bool isfound = false;

            string query = "SELECT 1 FROM People WHERE NationalNo = @NationalNo";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);


                    connection.Open();

                    object Result = command.ExecuteScalar();

                    if (Result != null)
                    {
                        isfound = true;
                    }
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                isfound = false;
            }

            return isfound;

        }


        public static string GetPersonImagePath(int PersonID)
        {
            string ImagePath = "";

            string query = "SELECT ImagePath from People Where PersonID = @PersonID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    ImagePath = result.ToString();

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            return ImagePath;
        }

    }
}
