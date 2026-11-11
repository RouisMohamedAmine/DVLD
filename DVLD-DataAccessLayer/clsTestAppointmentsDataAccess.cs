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
    public class clsTestAppointmentsDataAccess
    {
        public static bool FindAppointmentByID(int TestAppointmentID, ref int TestTypeID, ref int LocalDrivingLicenseApplicationID,ref DateTime AppointmentDate,
                                               ref double PaidFees,ref int CreatedByUserID,ref bool IsLocked,ref int? TestAppointmentsAppID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM TestAppointments WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestTypeID = (int)reader["TestTypeID"];
                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    AppointmentDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = Convert.ToDouble(reader["PaidFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];

                    if (reader["TestAppointmentsAppID"] != DBNull.Value)
                        TestAppointmentsAppID = Convert.ToInt32(reader["TestAppointmentsAppID"]);
                    else
                        TestAppointmentsAppID = null;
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
        public static DataTable GetAppointmentsByLocalDrivingLicenseIDAndTestTypeID( int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                            SELECT TestAppointmentID,
                                   AppointmentDate,
                                   PaidFees,
                                   IsLocked
                            FROM TestAppointments
                            WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                              AND TestTypeID = @TestTypeID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@LocalDrivingLicenseApplicationID",
                LocalDrivingLicenseApplicationID);

            command.Parameters.AddWithValue(
                "@TestTypeID",
                TestTypeID);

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
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static bool IsThereActiveAppointment( int LocalDrivingLicenseApplicationID,int TestTypeID)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                               SELECT COUNT(*)
                               FROM TestAppointments
                               WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                                 AND TestTypeID = @TestTypeID
                                 AND IsLocked = 0";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@LocalDrivingLicenseApplicationID",
                        LocalDrivingLicenseApplicationID);

                    command.Parameters.AddWithValue(
                        "@TestTypeID",
                        TestTypeID);

                    try
                    {
                        connection.Open();

                        IsFound = Convert.ToInt32(command.ExecuteScalar()) > 0;
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }
                }
            }

            return IsFound;
        }

        public static int AddNew(int TestTypeID, int LocalDrivingLicenseApplicationID,DateTime AppointmentDate,double PaidFees,int CreatedByUserID,bool IsLocked,int? TestAppointmentsAppID)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO TestAppointments(
                  TestTypeID,
                  LocalDrivingLicenseApplicationID,
                  AppointmentDate,
                  PaidFees,
                  CreatedByUserID,
                  IsLocked,
                  TestAppointmentsAppID
                   )
                   VALUES
                   (
                       @TestTypeID,
                       @LocalDrivingLicenseApplicationID,
                       @AppointmentDate,
                       @PaidFees,
                       @CreatedByUserID,
                       @IsLocked,
                       @TestAppointmentsAppID
                   );
                  
                   SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                command.Parameters.AddWithValue("@PaidFees", PaidFees);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                command.Parameters.AddWithValue("@IsLocked", IsLocked);
                command.Parameters.AddWithValue("@TestAppointmentsAppID",TestAppointmentsAppID.HasValue    ? (object)TestAppointmentsAppID.Value    : DBNull.Value);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        ID = id;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return ID;
        }

        public static bool Update(int TestAppointmentID, DateTime AppointmentDate)
        {
            using (SqlConnection connection =
                   new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                               UPDATE TestAppointments
                               SET AppointmentDate = @AppointmentDate
                               WHERE TestAppointmentID = @TestAppointmentID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@TestAppointmentID",
                    TestAppointmentID);

                command.Parameters.AddWithValue(
                    "@AppointmentDate",
                    AppointmentDate);

                try
                {
                    connection.Open();

                    int RowsUpdated = command.ExecuteNonQuery();

                    return RowsUpdated > 0;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);     
                    return false;
                }
            }


        }

        public static bool UpdateIsLocked(int TestAppointmentID, bool IsLocked)
        {
            int RowsAffected = 0;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                               UPDATE TestAppointments
                               SET IsLocked = @IsLocked
                               WHERE TestAppointmentID = @TestAppointmentID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@TestAppointmentID", TestAppointmentID);

                    command.Parameters.AddWithValue(
                        "@IsLocked", IsLocked);

                    try
                    {
                        connection.Open();

                        RowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }
                }
            }

            return RowsAffected > 0;
        }

    }
}
