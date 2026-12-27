using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Data_Layer
{
    public static class ApplicationTypesData
    {
        // ApplicationTypeID , ApplicationTypeTitle , ApplicationFees

        public static bool GetApplicationTypeByID(int ApplicationTypeID, ref string ApplicationTypeTitle , ref decimal ApplicationFees)
        {
            bool IsFound = false;

            string query = "Select * from ApplicationTypes Where ApplicationTypeID = @ApplicationTypeID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring)) 
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);


                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            IsFound = true;

                            ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                            ApplicationFees = (decimal)reader["ApplicationFees"];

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

        public static bool GetApplicationTypeByTitle(string ApplicationTypeTitle,ref int ApplicationTypeID , ref decimal ApplicationFees)
        {
            bool IsFound = false;

            string query = "Select * from ApplicationTypes Where ApplicationTypeTitle = @ApplicationTypeTitle";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring)) 
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);


                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            IsFound = true;

                            ApplicationTypeID = (int)reader["ApplicationTypeID"];
                            ApplicationFees = (decimal)reader["ApplicationFees"];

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

        public static int AddNewApplicationType(string ApplicationTypeTitle, decimal ApplicationFees)
        {
            int TargetID = -1;

            string query = @"INSERT INTO ApplicationTypes ([ApplicationTypeTitle], [ApplicationTypeFees])
                     VALUES (@ApplicationTypeTitle, @ApplicationTypeFees);
                     SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
                    command.Parameters.AddWithValue("@ApplicationTypeFees", ApplicationFees); 

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedId))
                    {
                        TargetID = insertedId;
                    }
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                TargetID = -1;
            }

            return TargetID;
        }

        public static bool UpdateApplicationType(int ApplicationTypeID , string ApplicationTypeTitle , decimal ApplicationFees)
        {
            int RowsAffected = 0;

            string query = @"UPDATE ApplicationTypes
                               SET [ApplicationTypeTitle] = @ApplicationTypeTitle
                                  ,[ApplicationFees] = @ApplicationFees
                             WHERE ApplicationTypeID = @ApplicationTypeID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
                    command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);


                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();

                }

            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                RowsAffected = 0;
            }



            return RowsAffected > 0;
        }


        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();


            string query = "Select * from ApplicationTypes";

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
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            return dt;
        }



        public static bool IsApplicationTypeExistByID(int ApplicationTypeID)
        {
            bool IsFound = false;

            string query = "SELECT 1 FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        IsFound = true;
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


        public static bool IsApplicationTypeExistByTitle(string ApplicationTypeTitle)
        {
            bool IsFound = false;

            string query = "SELECT 1 FROM ApplicationTypes WHERE ApplicationTypeTitle = @ApplicationTypeTitle";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        IsFound = true;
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



    }
}
