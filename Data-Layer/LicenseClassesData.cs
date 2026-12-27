using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public static class LicenseClassesData
    {
        public static bool GetClassByID(int LicenseClassID, ref string ClassName, ref string ClassDescription,
                                        ref byte MinimumAllowedAge, ref byte DefaultValidityLength, ref float ClassFees)
        {
            bool IsFound = false;
            string query = "SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            IsFound = true;
                            ClassName = (string)reader["ClassName"];
                            ClassDescription = (string)reader["ClassDescription"];
                            MinimumAllowedAge = Convert.ToByte(reader["MinimumAllowedAge"]);
                            DefaultValidityLength = Convert.ToByte(reader["DefaultValidityLength"]);
                            ClassFees = Convert.ToSingle(reader["ClassFees"]);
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

        public static bool GetClassByName(string ClassName, ref int LicenseClassID, ref string ClassDescription,
                                          ref byte MinimumAllowedAge, ref byte DefaultValidityLength, ref float ClassFees)
        {
            bool IsFound = false;
            string query = "SELECT * FROM LicenseClasses WHERE ClassName = @ClassName";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ClassName", ClassName);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            IsFound = true;
                            LicenseClassID = (int)reader["LicenseClassID"];
                            ClassDescription = (string)reader["ClassDescription"];
                            MinimumAllowedAge = Convert.ToByte(reader["MinimumAllowedAge"]);
                            DefaultValidityLength = Convert.ToByte(reader["DefaultValidityLength"]);
                            ClassFees = Convert.ToSingle(reader["ClassFees"]);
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

        public static int AddNewLicenseClass(string ClassName, string ClassDescription,
                                     byte MinimumAllowedAge, byte DefaultValidityLength, float ClassFees)
        {
            int TargetID = -1;

            string query = @"INSERT INTO LicenseClasses ([ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees])
                     VALUES (@ClassName, @ClassDescription, @MinimumAllowedAge, @DefaultValidityLength, @ClassFees);
                     SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ClassName", ClassName);
                    command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
                    command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
                    command.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
                    command.Parameters.AddWithValue("@ClassFees", ClassFees);  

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

        public static bool UpdateLicenseClass(int LicenseClassID, string ClassName, string ClassDescription,
                                              byte MinimumAllowedAge, byte DefaultValidityLength, float ClassFees)
        {
            int RowsAffected = 0;
            string query = @"UPDATE LicenseClasses
                             SET ClassName = @ClassName,
                                 ClassDescription = @ClassDescription,
                                 MinimumAllowedAge = @MinimumAllowedAge,
                                 DefaultValidityLength = @DefaultValidityLength,
                                 ClassFees = @ClassFees
                             WHERE LicenseClassID = @LicenseClassID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                    command.Parameters.AddWithValue("@ClassName", ClassName);
                    command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
                    command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
                    command.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
                    command.Parameters.AddWithValue("@ClassFees", ClassFees);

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

        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM LicenseClasses";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader()) { dt.Load(reader); }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }
            return dt;
        }

        public static bool IsLicenseClassExistByID(int LicenseClassID)
        {
            bool IsFound = false;
            string query = "SELECT 1 FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";
            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                    connection.Open();
                    IsFound = (command.ExecuteScalar() != null);
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                IsFound = false; 
            
            }

            return IsFound;
        }

        public static bool IsLicenseClassExistByName(string ClassName)
        {
            bool IsFound = false;
            string query = "SELECT 1 FROM LicenseClasses WHERE ClassName = @ClassName";
            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ClassName", ClassName);
                    connection.Open();
                    IsFound = (command.ExecuteScalar() != null);
                }
            }
            catch (Exception ex){ clsEventLogger.LogError(ex); IsFound = false; }
            return IsFound;
        }
    }
}