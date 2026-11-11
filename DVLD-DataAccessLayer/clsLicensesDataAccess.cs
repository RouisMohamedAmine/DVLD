using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD.DataAccessLayer;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DataAccessLayer
{
    public class clsLicensesDataAccess
    {

        public static DataTable GetAllLocalLicenses(int DriverID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT *
                                FROM LocalLicensesManagement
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
        public static bool FindByID(int LicenseID,ref int AppID,ref int DriverID,ref int LicenseClassID,ref DateTime IssueDate,ref DateTime ExpirationDate,
                                        ref string Notes,ref double PaidFees,ref bool IsActive,ref int IssueReason,ref int CreatedByUserID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT
                                    ApplicationID,
                                    DriverID,
                                    LicenseClass,
                                    IssueDate,
                                    ExpirationDate,
                                    Notes,
                                    PaidFees,
                                    IsActive,
                                    IssueReason,
                                    CreatedByUserID
                                FROM Licenses
                                WHERE LicenseID = @LicenseID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        IsFound = true;

                        AppID = (int)reader["ApplicationID"];
                        DriverID = (int)reader["DriverID"];
                        LicenseClassID = (int)reader["LicenseClass"];

                        IssueDate = (DateTime)reader["IssueDate"];
                        ExpirationDate = (DateTime)reader["ExpirationDate"];

                        Notes = reader["Notes"] == DBNull.Value
                            ? ""
                            : (string)reader["Notes"];

                        PaidFees = Convert.ToDouble(reader["PaidFees"]);
                        IsActive = (bool)reader["IsActive"];
                        IssueReason = Convert.ToInt32(reader["IssueReason"]);
                        CreatedByUserID = (int)reader["CreatedByUserID"];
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
    ref int LicenseID,
    ref int DriverID,
    ref int LicenseClassID,
    ref DateTime IssueDate,
    ref DateTime ExpirationDate,
    ref string Notes,
    ref double PaidFees,
    ref bool IsActive,
    ref int IssueReason,
    ref int CreatedByUserID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT
                LicenseID,
                DriverID,
                LicenseClass,
                IssueDate,
                ExpirationDate,
                Notes,
                PaidFees,
                IsActive,
                IssueReason,
                CreatedByUserID
            FROM Licenses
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

                        LicenseID = Convert.ToInt32(reader["LicenseID"]);
                        DriverID = Convert.ToInt32(reader["DriverID"]);
                        LicenseClassID = Convert.ToInt32(reader["LicenseClass"]);

                        IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                        ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);

                        Notes = reader["Notes"] == DBNull.Value
                            ? ""
                            : Convert.ToString(reader["Notes"]);

                        PaidFees = Convert.ToDouble(reader["PaidFees"]);
                        IsActive = Convert.ToBoolean(reader["IsActive"]);
                        IssueReason = Convert.ToInt32(reader["IssueReason"]);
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

        public static int AddNew(int AppID,int DriverID,int LicenseClassID,DateTime IssueDate,DateTime ExpirationDate,
                                  string Notes,double PaidFees,bool IsActive,int IssueReason,int CreatedByUserID)
        {
            int ID = -1;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                 INSERT INTO Licenses
                                 (
                                     ApplicationID,
                                     DriverID,
                                     LicenseClass,
                                     IssueDate,
                                     ExpirationDate,
                                     Notes,
                                     PaidFees,
                                     IsActive,
                                     IssueReason,
                                     CreatedByUserID
                                 )
                                 VALUES
                                 (
                                     @ApplicationID,
                                     @DriverID,
                                     @LicenseClass,
                                     @IssueDate,
                                     @ExpirationDate,
                                     @Notes,
                                     @PaidFees,
                                     @IsActive,
                                     @IssueReason,
                                     @CreatedByUserID
                                 );
                                 
                                 SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ApplicationID", AppID);
                command.Parameters.AddWithValue("@DriverID", DriverID);
                command.Parameters.AddWithValue("@LicenseClass", LicenseClassID);
                command.Parameters.AddWithValue("@IssueDate", IssueDate);
                command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                command.Parameters.AddWithValue("@Notes",string.IsNullOrWhiteSpace(Notes) ? (object)DBNull.Value : Notes);
                command.Parameters.AddWithValue("@PaidFees", PaidFees);
                command.Parameters.AddWithValue("@IsActive", IsActive);
                command.Parameters.AddWithValue("@IssueReason", IssueReason);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null &&
                        int.TryParse(result.ToString(), out int id))
                    {
                        ID = id;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return ID;
        }

        public static bool DeactivateLicense(int LicenseID)
        {
            bool IsUpdated = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                UPDATE Licenses
                                SET IsActive = 0
                                WHERE LicenseID = @LicenseID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);

                try
                {
                    connection.Open();

                    int RowsAffected = command.ExecuteNonQuery();

                    if (RowsAffected > 0)
                        IsUpdated = true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsUpdated;
        }
    }
}
