using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public static class TestTypesData
    {
        public static bool GetTestTypeByID(int TestTypeID, ref string TestTypeTitle, ref string TestTypeDescription, ref decimal TestTypeFees)
        {
            bool IsFound = false;
            string query = "SELECT * FROM TestTypes WHERE TestTypeID = @TestTypeID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            IsFound = true;
                            TestTypeTitle = (string)reader["TestTypeTitle"];
                            TestTypeDescription = (string)reader["TestTypeDescription"];
                            TestTypeFees = Convert.ToDecimal(reader["TestTypeFees"]);
                        }
                    }
                }
            }
            catch (Exception ex){ clsEventLogger.LogError(ex); IsFound = false; }
            return IsFound;
        }

        public static bool GetTestTypeByTitle(string TestTypeTitle, ref int TestTypeID, ref string TestTypeDescription, ref decimal TestTypeFees)
        {
            bool IsFound = false;
            string query = "SELECT * FROM TestTypes WHERE TestTypeTitle = @TestTypeTitle";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            IsFound = true;
                            TestTypeID = (int)reader["TestTypeID"];
                            TestTypeDescription = (string)reader["TestTypeDescription"];
                            TestTypeFees = Convert.ToDecimal(reader["TestTypeFees"]);
                        }
                    }
                }
            }
            catch (Exception ex){ clsEventLogger.LogError(ex); IsFound = false; }
            return IsFound;
        }

        public static int AddNewTestType(string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            int TargetID = -1;
            string query = @"INSERT INTO TestTypes ([TestTypeTitle], [TestTypeDescription], [TestTypeFees])
                             VALUES (@TestTypeTitle, @TestTypeDescription, @TestTypeFees);
                             SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
                    command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
                    command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);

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


        public static bool UpdateTestType(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            int RowsAffected = 0;
            string query = @"UPDATE TestTypes
                             SET TestTypeTitle = @TestTypeTitle,
                                 TestTypeDescription = @TestTypeDescription,
                                 TestTypeFees = @TestTypeFees
                             WHERE TestTypeID = @TestTypeID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
                    command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
                    command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);

                    connection.Open();
                    RowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex){ clsEventLogger.LogError(ex); RowsAffected = 0; }
            return RowsAffected > 0;
        }

        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM TestTypes";
            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader()) { dt.Load(reader); }
                }
            }
            catch(Exception ex) { clsEventLogger.LogError(ex); }
            return dt;
        }

        public static bool IsTestTypeExistByID(int TestTypeID)
        {
            bool IsFound = false;
            string query = "SELECT 1 FROM TestTypes WHERE TestTypeID = @TestTypeID";
            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    connection.Open();
                    IsFound = (command.ExecuteScalar() != null);
                }
            }
            catch (Exception ex){ clsEventLogger.LogError(ex); IsFound = false; }
            return IsFound;
        }

        public static bool IsTestTypeExistByTitle(string TestTypeTitle)
        {
            bool IsFound = false;
            string query = "SELECT 1 FROM TestTypes WHERE TestTypeTitle = @TestTypeTitle";
            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
                    connection.Open();
                    IsFound = (command.ExecuteScalar() != null);
                }
            }
            catch (Exception ex){ clsEventLogger.LogError(ex); IsFound = false; }
            return IsFound;
        }
    }
}