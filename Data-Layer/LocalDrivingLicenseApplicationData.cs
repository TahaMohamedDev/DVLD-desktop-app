using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public static class LocalDrivingLicenseApplicationData
    {
        // Get By Local ID
        public static bool GetLocalDrivingLicenseApplicationInfoByID(int LDLAID , ref int ApplicationID , ref int LicenseClassID)
        {
            bool IsFound = false;

            string query = "Select * from LocalDrivingLicenseApplications Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LDLAID);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            IsFound = true;

                            ApplicationID = (int)reader["ApplicationID"];
                            LicenseClassID = (int)reader["LicenseClassID"];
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

        // Get By ApplicationID
        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int ApplicationID , ref int LDLAID , ref int LicenseClassID)
        {
            bool isFound = false;

            

            string query = "SELECT * FROM LocalDrivingLicenseApplications WHERE ApplicationID = @ApplicationID";
            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {

                            // The record was found
                            isFound = true;

                            LDLAID = (int)reader["LocalDrivingLicenseApplicationID"];
                            LicenseClassID = (int)reader["LicenseClassID"];

                        }
                        else
                        {
                            // The record was not found
                            isFound = false;
                        }

                    }

                }

            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                isFound = false;
            }


            return isFound;


        }

        // Add New
        public static int AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {
            int LocalDrivingLicenseApplicationID = -1;

            string query = @"INSERT INTO LocalDrivingLicenseApplications (ApplicationID, LicenseClassID)
                     VALUES (@ApplicationID, @LicenseClassID);
                     SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedId))
                    {
                        LocalDrivingLicenseApplicationID = insertedId;
                    }
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                LocalDrivingLicenseApplicationID = -1;
            }

            return LocalDrivingLicenseApplicationID;
        }

        // Update
        public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
        {
            int RowsAffected = 0;

            string query = @"UPDATE LocalDrivingLicenseApplications
                     SET ApplicationID = @ApplicationID,
                         LicenseClassID = @LicenseClassID
                     WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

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

        // Delete
        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int RowsAffected = 0;
            string query = "DELETE FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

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

        // Get All
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT * FROM LocalDrivingLicenseApplications_View Order By ApplicationDate Desc";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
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




        // abu-hadhoud Methods




        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {


            bool Result = false;

            SqlConnection connection = new SqlConnection(DataSettings.connectionstring);

            string query = @" SELECT top 1 TestResult
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && bool.TryParse(result.ToString(), out bool returnedResult))
                {
                    Result = returnedResult;
                }
            }

            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            finally
            {
                connection.Close();
            }

            return Result;

        }

        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {


            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.connectionstring);

            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    IsFound = true;
                }
            }

            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            finally
            {
                connection.Close();
            }

            return IsFound;

        }

        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {


            byte TotalTrialsPerTest = 0;

            SqlConnection connection = new SqlConnection(DataSettings.connectionstring);

            string query = @" SELECT TotalTrialsPerTest = count(TestID)
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                       ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && byte.TryParse(result.ToString(), out byte Trials))
                {
                    TotalTrialsPerTest = Trials;
                }
            }

            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            finally
            {
                connection.Close();
            }

            return TotalTrialsPerTest;

        }

        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {

            bool Result = false;

            SqlConnection connection = new SqlConnection(DataSettings.connectionstring);

            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)  
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked=0
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    Result = true;
                }

            }

            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            finally
            {
                connection.Close();
            }

            return Result;

        }














        // Check if person has an active application for the same class
        public static bool IsPersonHasAnActiveApplicationForThisLicenseClass(int PersonID, int LicenseClassID)
        {
            bool HasAnActiveApplication = false;

            string query = @"SELECT TOP 1 1 FROM LocalDrivingLicenseApplications 
                     INNER JOIN Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID 
                     WHERE Applications.ApplicantPersonID = @PersonID 
                       AND Applications.ApplicationStatus = 1 
                       AND LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID";

            using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            HasAnActiveApplication = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }

                }
            }

            return HasAnActiveApplication;
        }

        // Get Number of passed tests
        public static int GetNumberOfPassedTests(int LocalDrivingLicenseApplicationID)
        {
            int Count = 0;

            string query = "select PassedTestCount from LocalDrivingLicenseApplications_View Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            try
            {

                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


                    connection.Open();

                    object result = command.ExecuteScalar();

                    if(int.TryParse(result.ToString() , out int PassedTests) && result != null)
                    {
                        Count = PassedTests;
                    }

                }

            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                Count = 0;
            }

            return Count;
        }

        //public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        //{
        //    bool IsPassed = false;

        //    string query = @"SELECT TOP 1 Tests.TestResult
        //                        FROM LocalDrivingLicenseApplications 
        //                        INNER JOIN TestAppointments 
        //                            ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
        //                        INNER JOIN Tests 
        //                            ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
        //                        WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID 
        //                          AND TestAppointments.TestTypeID = @TestTypeID
        //                        ORDER BY Tests.TestID DESC";

        //    try
        //    {
        //        using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
        //        {
        //            using (SqlCommand command = new SqlCommand(query, connection))
        //            {
        //                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
        //                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

        //                connection.Open();

        //                object result = command.ExecuteScalar();

        //                if (result != null && int.TryParse(result.ToString(), out int YesOrNo))
        //                {

        //                    IsPassed = YesOrNo == 1;
        //                }

        //            }
        //        }
        //    }
        //    catch
        //    {

        //    }


        //    return IsPassed;
        //}

    }
}
