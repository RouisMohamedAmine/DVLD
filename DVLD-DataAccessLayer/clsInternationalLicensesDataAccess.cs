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
    public class clsInternationalLicensesDataAccess
    {

        public static bool FindByID( int ID, ref int AppID, ref int DriverID, ref int IssuedUsingLocalLicensesID,ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive,  ref int CreatedByUserID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT
                                    ApplicationID,
                                    DriverID,
                                    IssuedUsingLocalLicenseID,
                                    IssueDate,
                                    ExpirationDate,
                                    IsActive,
                                    CreatedByUserID
                                FROM InternationalLicenses
                                WHERE InternationalLicenseID = @ID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ID", ID);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        IsFound = true;

                        AppID = Convert.ToInt32(reader["ApplicationID"]);
                        DriverID = Convert.ToInt32(reader["DriverID"]);
                        IssuedUsingLocalLicensesID =
                            Convert.ToInt32(reader["IssuedUsingLocalLicenseID"]);

                        IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                        ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                        IsActive = Convert.ToBoolean(reader["IsActive"]);
                        CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsFound;
        }

        public static bool FindByAppID(
    int AppID,
    ref int InternationalLicenseID,
    ref int DriverID,
    ref int IssuedUsingLocalLicensesID,
    ref DateTime IssueDate,
    ref DateTime ExpirationDate,
    ref bool IsActive,
    ref int CreatedByUserID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT
                InternationalLicenseID,
                DriverID,
                IssuedUsingLocalLicenseID,
                IssueDate,
                ExpirationDate,
                IsActive,
                CreatedByUserID
            FROM InternationalLicenses
            WHERE ApplicationID = @ApplicationID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ApplicationID", AppID);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        IsFound = true;

                        InternationalLicenseID =
                            Convert.ToInt32(reader["InternationalLicenseID"]);

                        DriverID =
                            Convert.ToInt32(reader["DriverID"]);

                        IssuedUsingLocalLicensesID =
                            Convert.ToInt32(reader["IssuedUsingLocalLicenseID"]);

                        IssueDate =
                            Convert.ToDateTime(reader["IssueDate"]);

                        ExpirationDate =
                            Convert.ToDateTime(reader["ExpirationDate"]);

                        IsActive =
                            Convert.ToBoolean(reader["IsActive"]);

                        CreatedByUserID =
                            Convert.ToInt32(reader["CreatedByUserID"]);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsFound;
        }

        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT * FROM InternationalLicensesManagement";
                                    

                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    dt.Load(reader);

                    reader.Close();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return dt;
        }

        public static DataTable GetAllIntLicensesByDriverID(int DriverID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT *
                                FROM InternationalLicensesManagement
                                WHERE DriverID = @DriverID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DriverID", DriverID);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();
                    dt.Load(reader);
                    reader.Close();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return dt;
        }

        public static int AddNew( int AppID, int DriverID, int IssuedUsingLocalLicensesID, DateTime IssueDate,
                                                      DateTime ExpirationDate,  bool IsActive,  int CreatedByUserID)
        {
            int InternationalLicenseID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            {
                string query = @"
                                INSERT INTO InternationalLicenses
                                (
                                    ApplicationID,
                                    DriverID,
                                    IssuedUsingLocalLicenseID,
                                    IssueDate,
                                    ExpirationDate,
                                    IsActive,
                                    CreatedByUserID
                                )
                                VALUES
                                (
                                    @ApplicationID,
                                    @DriverID,
                                    @IssuedUsingLocalLicenseID,
                                    @IssueDate,
                                    @ExpirationDate,
                                    @IsActive,
                                    @CreatedByUserID
                                );
                               
                                SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ApplicationID", AppID);
                command.Parameters.AddWithValue("@DriverID", DriverID);
                command.Parameters.AddWithValue(
                    "@IssuedUsingLocalLicenseID",
                    IssuedUsingLocalLicensesID);
                command.Parameters.AddWithValue("@IssueDate", IssueDate);
                command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int ID))
                    {
                        InternationalLicenseID = ID;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return InternationalLicenseID;
        }

        public static bool IsDriverHasValidLicense(int DriverID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT TOP 1 1
                                FROM InternationalLicenses
                                WHERE DriverID = @DriverID
                                  AND IsActive = 1";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DriverID", DriverID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                        IsFound = true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsFound;
        }

    }
}
