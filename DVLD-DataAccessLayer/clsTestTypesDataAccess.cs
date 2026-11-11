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
    public class clsTestTypesDataAccess
    {
        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT TestTypeID AS 'ID',TestTypeTitle AS 'Title',TestTypeDescription AS 'Description',TestTypeFees AS 'Fees' FROM TestTypes";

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

        public static bool FindbyID(int ID, ref string Title,ref string Description, ref double Fees)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM TestTypes WHERE TestTypeID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    ID = (int)reader["TestTypeID"];
                    Title = (string)reader["TestTypeTitle"];
                    Description = (string)reader["TestTypeDescription"];
                    Fees = Convert.ToDouble(reader["TestTypeFees"]);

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

        public static bool FindByTitle(string Title, ref int ID , ref string Description,ref Double Fees )
        {
            bool IsFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query =
                "SELECT TestTypeID FROM TestTypes WHERE TestTypeTitle = @Title";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", Title);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ID = (int)reader["ID"];
                    Description = (string)reader["TestTypeDescription"];
                    Fees = Convert.ToDouble(reader["TestTypeFees"]);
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
        public static bool Update(int ID, string Title,string Description, double Fees)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update TestTypes  
                            set TestTypeTitle = @Title,
                                TestTypeDescription = @Description,
                                TestTypeFees = @Fees
                                where TestTypeID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Description", Description);
            command.Parameters.AddWithValue("@Fees", Fees);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);

        }

    }
}
