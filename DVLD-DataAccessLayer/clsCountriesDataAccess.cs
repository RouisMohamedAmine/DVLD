using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD.DataAccessLayer;

namespace DVLD_DataAccessLayer
{
    public class clsCountriesDataAccess
    {
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Countries ";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
                connection.Close();
            }

            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static bool FindbyCountryID(int CountryID, ref string CountryName)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Countries WHERE CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    CountryName = (string)reader["CountryName"];

                }

                else
                {

                    IsFound = false;

                }

                reader.Close();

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

        public static bool FindbyCountryName(string CountryName,ref int CountryID )
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Countries WHERE CountryName = @CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    CountryID = (int)reader["CountryID"];

                }

                else
                {

                    IsFound = false;

                }

                reader.Close();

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

    }
}
