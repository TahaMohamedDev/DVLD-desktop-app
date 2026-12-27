using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Deployment.Internal;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public static class UserData
    {
        public static bool GetUserByUserID(int UserID , ref int PersonID , ref string Username , ref string Password , ref bool IsActive)
        {
            bool IsFound = false;

            string query = "SELECT * FROM Users WHERE UserID = @UserID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@UserID", UserID);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            IsFound = true;

                            PersonID = (int)reader["PersonID"];
                            Username = (string)reader["Username"];
                            Password = (string)reader["Password"];
                            IsActive = (bool)reader["IsActive"];
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                IsFound = false;
            }

            return IsFound;
        }


        public static bool GetUserByPersonID(int PersonID , ref int UserID , ref string Username , ref string Password , ref bool IsActive)
        {
            bool IsFound = false;

            string query = "SELECT * FROM Users WHERE PersonID = @PersonID";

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
                            IsFound = true;

                            UserID = (int)reader["UserID"];
                            Username = (string)reader["Username"];
                            Password = (string)reader["Password"];
                            IsActive = (bool)reader["IsActive"];
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                IsFound = false;
            }

            return IsFound;
        }


        public static bool GetUserByUsernameAndPassword(string Username , string Password , ref int UserID , ref int PersonID , ref bool IsActive)
        {
            bool IsFound = false;

            string query = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Username", Username);
                    command.Parameters.AddWithValue("@Password", Password);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            IsFound = true;

                            UserID = (int)reader["UserID"];
                            PersonID = (int)reader["PersonID"];
                            IsActive = (bool)reader["IsActive"];
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                IsFound = false;
            }

            return IsFound;

        }


        public static int AddNewUser(int PersonID , string Username, string Password , bool IsActive)
        {
            int NewID = -1;

            string query = @"INSERT INTO Users
                                           ([PersonID]
                                           ,[UserName]
                                           ,[Password]
                                           ,[IsActive])
                                     VALUES
                                           (
                                            @PersonID,
                                            @Username,
                                            @Password,
                                            @IsActive
                                           );
                                           SELECT SCOPE_IDENTITY();";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@Username", Username);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@IsActive", IsActive);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if(int.TryParse(result.ToString() , out int ID))
                    {
                        NewID = ID;
                    }

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);

            }

            return NewID;
        }


        public static bool UpdateUser(int UserID , string Username, string Password, bool IsActive)
        {
            int RowAffected = 0;

            string query = @"UPDATE Users
                               SET [Username] = @Username
                                  ,[Password] = @Password
                                  ,[IsActive] = @IsActive

                             WHERE UserID = @UserID";


            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@Username", Username);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@IsActive", IsActive);

                    connection.Open();

                    RowAffected = command.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                RowAffected = 0;
            }

            return RowAffected > 0;
        }


        public static bool DeleteUser(int UserID)
        {
            int RowsAffected = 0;

            string query = "Delete From Users Where UserID = @UserID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@UserID", UserID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                RowsAffected = 0;
            }

            return RowsAffected > 0 ;
        }


        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT Users.UserID, Users.PersonID,
                            People.FirstName + ' ' + People.SecondName + ' ' + ISNULL(People.ThirdName, '') + ' ' + People.LastName AS FullName,
                            Users.UserName, Users.IsActive
                     FROM Users 
                     INNER JOIN People ON Users.PersonID = People.PersonID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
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


        public static bool IsUserExistByUserID(int UserID)
        {
            bool isFound = false;
            string query = "SELECT 1 FROM Users WHERE UserID = @UserID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserID", UserID);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    isFound = (result != null);
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                isFound = false;
            }

            return isFound;
        }


        public static bool IsUserExistByUsername(string Username)
        {
            bool isFound = false;
            string query = "SELECT 1 FROM Users WHERE Username = @Username";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Username", Username);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    isFound = (result != null);
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                isFound = false;
            }

            return isFound;
        }


        public static bool IsUserExistByPersonID(int PersonID)
        {
            bool isFound = false;
            string query = "SELECT 1 FROM Users WHERE PersonID = @PersonID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();
                    object result = command.ExecuteScalar();


                    isFound = (result != null);
                }
            }
            catch(Exception ex )
            {
                clsEventLogger.LogError(ex);
                isFound = false;
            }

            return isFound;
        }



    }
}
