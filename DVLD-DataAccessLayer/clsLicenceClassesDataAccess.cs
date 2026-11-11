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
    public class clsLicenceClassesDataAccess
    {
        public static DataTable GetAllLicenceClasses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM LicenseClasses";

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

        public static bool FindbyID(int ID, ref string name,ref string description,ref short minimumAllowedAge, ref int defaultValidityLength, 
                                    ref double fees)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM LicenseClasses WHERE LicenseClassID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    name = (string)reader["ClassName"];
                    description = (string)reader["ClassDescription"];
                    minimumAllowedAge = Convert.ToInt16( reader["MinimumAllowedAge"]);
                    defaultValidityLength = Convert.ToInt32( reader["DefaultValidityLength"]);
                    fees = Convert.ToDouble(reader["ClassFees"]);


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

        public static bool FindbyName(string name, ref int ID, ref string description, ref short minimumAllowedAge, ref int defaultValidityLength,
                            ref double fees)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM LicenseClasses WHERE ClassName = @name";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@name", name);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    ID = (int)reader["LicenseClassID"];
                    description = (string)reader["ClassDescription"];
                    minimumAllowedAge = (short)reader["MinimumAllowedAge"];
                    defaultValidityLength = (int)reader["DefaultValidityLength"];
                    fees = Convert.ToDouble(reader["ClassFees"]);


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
