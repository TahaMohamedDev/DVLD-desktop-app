using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{

    public class DriversData
    {

        // Read Driver Information By Driver ID

        public static bool GetDriverInformationByDriverID(int DriverID , ref int PersonID , ref int CreatedByUserID , ref DateTime CreatedDate)
        {
            bool IsFound = false;


            string query = "Select * from Drivers Where DriverID = @DriverID";

            try
            {

                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            IsFound = true;

                            PersonID = (int)reader["PersonID"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
                            CreatedDate = (DateTime)reader["CreatedDate"];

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

        // Read Driver Information By Person ID

        public static bool GetDriverInformationByPersonID(int PersonID , ref int DriverID, ref int CreatedByUserID , ref DateTime CreatedDate)
        {
            bool IsFound = false;


            string query = "Select * from Drivers Where PersonID = @PersonID";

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

                            DriverID = (int)reader["DriverID"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
                            CreatedDate = (DateTime)reader["CreatedDate"];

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
        

        // Create New Driver 

        public static int AddNewDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int DriverID = -1;

            string query = @"INSERT INTO Drivers (PersonID, CreatedByUserID, CreatedDate)
                     VALUES (@PersonID, @CreatedByUserID, @CreatedDate);
                     SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int ID))
                    {
                        DriverID = ID;
                    }
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            return DriverID;
        }


        // Update Driver

        public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int RowsAffected = 0;

            string query = @"UPDATE Drivers
                     SET PersonID = @PersonID,
                         CreatedByUserID = @CreatedByUserID,
                         CreatedDate = @CreatedDate
                     WHERE DriverID = @DriverID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@DriverID", DriverID);
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                return false;
            }

            return RowsAffected > 0;
        }


        // Delete Driver

        public static bool DeleteDriver(int DriverID)
        {
            int RowsAffected = 0;

            string query = "DELETE FROM Drivers WHERE DriverID = @DriverID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                return false;
            }

            return RowsAffected > 0;
        }



        // Check if Driver Exists By DriverID

        public static bool IsDriverExistByDriverID(int DriverID)
        {
            bool IsFound = false;

            string query = "SELECT Found = 1 FROM Drivers WHERE DriverID = @DriverID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@DriverID", DriverID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        IsFound = reader.Read();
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


        // Check if Driver Exists By PersonID

        public static bool IsDriverExistByPersonID(int PersonID)
        {
            bool IsFound = false;

            string query = "SELECT Found = 1 FROM Drivers WHERE PersonID = @PersonID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        IsFound = reader.Read();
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


        // Get All Drivers

        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();

            string query = "Select * from Drivers_View";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            dt.Load(reader);
                    }

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            return dt;
        }


    }


}
