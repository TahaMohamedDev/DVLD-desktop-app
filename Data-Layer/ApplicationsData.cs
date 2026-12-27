using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Data_Layer
{
    public static class ApplicationsData
    {

        // Get Application By ApplicationID 

        public static bool GetApplicationByApplicationID(int ApplicationID, ref int ApplicantPersonID, ref DateTime ApplicationDate, ref int ApplicationTypeID, ref byte ApplicationStatus
            , ref DateTime LastStatusDate , ref decimal PaidFees , ref int CreatedByUserID)
        {
            bool IsFound = false;

            string query = "select * from Applications Where ApplicationID = @ApplicationID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            IsFound = true;


                            ApplicantPersonID = (int)reader["ApplicantPersonID"];
                            ApplicationDate = (DateTime)reader["ApplicationDate"];
                            ApplicationTypeID = (int)reader["ApplicationTypeID"];
                            ApplicationStatus = (byte)reader["ApplicationStatus"];
                            LastStatusDate = (DateTime)reader["LastStatusDate"];
                            PaidFees = (decimal)reader["PaidFees"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];

                        }
                    }


                }


            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }


            return IsFound;
        }

        // Add New Application
        public static int AddNewApplication(int ApplicantPersonID,  DateTime ApplicationDate,  int ApplicationTypeID,  byte ApplicationStatus
            ,  DateTime LastStatusDate,  decimal PaidFees,  int CreatedByUserID)
        {
            int AppID = -1;

            string query = @"INSERT INTO Applications (ApplicantPersonID, ApplicationDate, ApplicationTypeID, 
                                              ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
                     VALUES (@ApplicantPersonID, @ApplicationDate, @ApplicationTypeID, 
                             @ApplicationStatus, @LastStatusDate, @PaidFees, @CreatedByUserID);
                     SELECT SCOPE_IDENTITY();";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
                    command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
                    command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if(result != null && int.TryParse(result.ToString() , out int NewID))
                    {
                        AppID = NewID;
                    }


                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                AppID = -1;
            }



            return AppID;
        }


        // Update Application
        public static bool UpdateApplication(int ApplicationID , int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, byte ApplicationStatus
            , DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            int RowAffected = 0;


            string query = @"UPDATE Applications
                     SET ApplicantPersonID = @ApplicantPersonID,
                         ApplicationDate = @ApplicationDate,
                         ApplicationTypeID = @ApplicationTypeID,
                         ApplicationStatus = @ApplicationStatus,
                         LastStatusDate = @LastStatusDate,
                         PaidFees = @PaidFees,
                         CreatedByUserID = @CreatedByUserID
                     WHERE ApplicationID = @ApplicationID";


            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
                    command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
                    command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
                    command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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


        // Delete Application
        public static bool DeleteApplication(int ApplicationID)
        {
            int RowsAffected = 0;
            string query = "DELETE FROM Applications WHERE ApplicationID = @ApplicationID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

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


        // Get All Applications
        public static DataTable GetAllApplications()
        {
            DataTable dt = new DataTable();


            string query = "select * from Applications";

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


        // IsApplicationExistsByApplicaionID
        public static bool IsExistsByApplicationID(int ApplicationID)
        {
            bool IsFound = false;
            string query = "SELECT 1 FROM Applications WHERE ApplicationID = @ApplicationID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    IsFound = (result != null);
                }
            }
            catch(Exception ex)
            {
                clsEventLogger.LogError(ex);
                IsFound = false;
            }

            return IsFound;
        }




        // my additional methods




        // Get All Application For Specific PersonID
        public static DataTable GetAllApplicationsForSpecificPerson(int ApplicantPersonID)
        {
            DataTable dt = new DataTable();

            string query = "select * from Applications Where ApplicantPersonID = @ApplicantPersonID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);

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


        // Get All Application Created By UserID
        public static DataTable GetAllApplicationsCreatedByUserID(int CreatedByUserID)
        {
            DataTable dt = new DataTable();

            string query = "select * from Applications Where CreatedByUserID = @CreatedByUserID";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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


        // Get Application Status
        public static byte GetApplicationStatusByApplicationID(int ApplicationID)
        {
            byte status = 0;

            string query = "select ApplicationStatus from Applications Where ApplicationID = @ApplicationID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if(result != null && byte.TryParse(result.ToString() , out byte Status))
                    {
                        status = Status;
                    }

                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                status = 0;
            }

            return status;
        }





        // abu-hadhoud methods 


        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {

            //incase the ActiveApplication ID !=-1 return true.
            return (GetActiveApplicationID(PersonID, ApplicationTypeID) != -1);
        }

        public static int GetActiveApplicationID(int PersonID, int ApplicationTypeID)
        {
            int ActiveApplicationID = -1;

            SqlConnection connection = new SqlConnection(DataSettings.connectionstring);

            string query = @"SELECT ActiveApplicationID=ApplicationID FROM Applications WHERE ApplicantPersonID = @ApplicantPersonID 
                                    and ApplicationTypeID=@ApplicationTypeID and ApplicationStatus=1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", PersonID);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int AppID))
                {
                    ActiveApplicationID = AppID;
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                return ActiveApplicationID;
            }
            finally
            {
                connection.Close();
            }

            return ActiveApplicationID;
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, int ApplicationTypeID, int LicenseClassID)
        {
            int ActiveApplicationID = -1;

            SqlConnection connection = new SqlConnection(DataSettings.connectionstring);

            string query = @"SELECT ActiveApplicationID=Applications.ApplicationID  
                            From
                            Applications INNER JOIN
                            LocalDrivingLicenseApplications ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                            WHERE ApplicantPersonID = @ApplicantPersonID 
                            and ApplicationTypeID=@ApplicationTypeID 
							and LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                            and ApplicationStatus=1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", PersonID);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int AppID))
                {
                    ActiveApplicationID = AppID;
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                return ActiveApplicationID;
            }
            finally
            {
                connection.Close();
            }

            return ActiveApplicationID;
        }

        public static bool UpdateStatus(int ApplicationID, short NewStatus)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataSettings.connectionstring);

            string query = @"Update  Applications  
                            set 
                                ApplicationStatus = @NewStatus, 
                                LastStatusDate = @LastStatusDate
                            where ApplicationID=@ApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@NewStatus", NewStatus);
            command.Parameters.AddWithValue("LastStatusDate", DateTime.Now);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }



    }

}
