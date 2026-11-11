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
    public class clsDetainLicensesDataAccess
    {
        public static bool IsLicenseDetained(int LicenseID)
        {
            bool IsDetained = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT TOP 1 1
                                FROM DetainedLicenses
                                WHERE LicenseID = @LicenseID
                                  AND IsReleased = 0";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                        IsDetained = true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsDetained;
        }

        public static bool IsLicenseReleased(int LicenseID)
        {
            bool IsReleased = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT TOP 1 1
                                FROM DetainedLicenses
                                WHERE LicenseID = @LicenseID
                                  AND IsReleased = 1";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                        IsReleased = true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsReleased;
        }

        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT *
            FROM DetainedLicensesView";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }
                }
            }

            return dt;
        }

        public static int AddNew( int LicenseID, DateTime DetainDate, double FineFees, int CreatedByUserID)
        {
            int DetainID = -1;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                INSERT INTO DetainedLicenses
                                (
                                    LicenseID,
                                    DetainDate,
                                    FineFees,
                                    CreatedByUserID,
                                    IsReleased,
                                    ReleaseDate,
                                    ReleasedByUserID,
                                    ReleaseApplicationID
                                )
                                VALUES
                                (
                                    @LicenseID,
                                    @DetainDate,
                                    @FineFees,
                                    @CreatedByUserID,
                                    0,
                                    NULL,
                                    NULL,
                                    NULL
                                );
                               
                                SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    command.Parameters.AddWithValue("@DetainDate", DetainDate);
                    command.Parameters.AddWithValue("@FineFees", FineFees);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    try
                    {
                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null)
                            DetainID = Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }
                }
            }

            return DetainID;
        }

        public static bool FindByLicenseID( int LicenseID, ref int DetainID, ref DateTime DetainDate,  ref double FineFees, ref int CreatedByUserID,
                                            ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT *
                                FROM DetainedLicenses
                                WHERE LicenseID = @LicenseID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                DetainID = (int)reader["DetainID"];
                                DetainDate = (DateTime)reader["DetainDate"];
                                FineFees = Convert.ToDouble(reader["FineFees"]);
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                IsReleased = (bool)reader["IsReleased"];

                                ReleaseDate = reader["ReleaseDate"] == DBNull.Value
                                    ? default(DateTime)
                                    : (DateTime)reader["ReleaseDate"];

                                ReleasedByUserID = reader["ReleasedByUserID"] == DBNull.Value
                                    ? -1
                                    : (int)reader["ReleasedByUserID"];

                                ReleaseApplicationID = reader["ReleaseApplicationID"] == DBNull.Value
                                    ? -1
                                    : (int)reader["ReleaseApplicationID"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }
                }
            }

            return IsFound;
        }

        public static bool FindActiveDetainByLicenseID(
    int LicenseID,
    ref int DetainID,
    ref DateTime DetainDate,
    ref double FineFees,
    ref int CreatedByUserID,
    ref bool IsReleased,
    ref DateTime ReleaseDate,
    ref int ReleasedByUserID,
    ref int ReleaseApplicationID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT *
            FROM DetainedLicenses
            WHERE LicenseID = @LicenseID
              AND IsReleased = 0";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                DetainID = (int)reader["DetainID"];
                                DetainDate = (DateTime)reader["DetainDate"];
                                FineFees = Convert.ToDouble(reader["FineFees"]);
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                IsReleased = (bool)reader["IsReleased"];

                                ReleaseDate = reader["ReleaseDate"] == DBNull.Value
                                    ? default(DateTime)
                                    : (DateTime)reader["ReleaseDate"];

                                ReleasedByUserID = reader["ReleasedByUserID"] == DBNull.Value
                                    ? -1
                                    : (int)reader["ReleasedByUserID"];

                                ReleaseApplicationID = reader["ReleaseApplicationID"] == DBNull.Value
                                    ? -1
                                    : (int)reader["ReleaseApplicationID"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }
                }
            }

            return IsFound;
        }

        public static bool Update(int DetainID, bool IsReleased, DateTime ReleaseDate,int ReleasedByUserID,int ReleaseApplicationID)
        {
            bool IsUpdated = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                UPDATE DetainedLicenses
                                SET
                                    IsReleased = @IsReleased,
                                    ReleaseDate = @ReleaseDate,
                                    ReleasedByUserID = @ReleasedByUserID,
                                    ReleaseApplicationID = @ReleaseApplicationID
                                WHERE DetainID = @DetainID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DetainID", DetainID);
                    command.Parameters.AddWithValue("@IsReleased", IsReleased);
                    command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                    command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                    command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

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
            }

            return IsUpdated;
        }
    }
}
