using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public static class CountryData
    {
        public static bool GetCountryByID(int CountryID , ref string CountryName)
        {
            bool isfound = false;


            string query = "SELECT * FROM Countries WHERE CountryID = @CountryID";

            try
            {
                using(SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@CountryID", CountryID);

                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            isfound = true;
                            CountryName = (string)reader["CountryName"];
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

        public static bool GetCountryByName(string CountryName , ref int CountryID)
        {
            bool isfound = false;

            string query = "SELECT * FROM Countries WHERE CountryName = @CountryName";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataSettings.connectionstring))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@CountryName", CountryName);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isfound = true;
                            CountryID = (int)reader["CountryID"];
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

        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM Countries";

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


    }
}
