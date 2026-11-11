using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD.DataAccessLayer;

namespace DVLD_DataAccessLayer
{
    public class clsTestsDataAccess
    {
        public static bool FindByID(int TestID,ref int TestAppointmentID, ref bool TestResult,ref string Notes,ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query =
                "SELECT * FROM Tests WHERE TestID = @TestID";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    TestAppointmentID =
                        (int)reader["TestAppointmentID"];

                    TestResult =
                        (bool)reader["TestResult"];

                    Notes =
                        reader["Notes"] != DBNull.Value
                            ? (string)reader["Notes"]
                            : "";

                    CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static bool GetTestByAppointmentID (int TestAppointmentID, ref int TestID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query =
                "SELECT * FROM Tests WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    TestID =
                        (int)reader["TestID"];

                    TestResult =
                        (bool)reader["TestResult"];

                    Notes =
                        reader["Notes"] != DBNull.Value
                            ? (string)reader["Notes"]
                            : "";

                    CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static int GetPassedTestsByLocalDrivingLicenseID(int LocalDrivingLicenseApplicationID)
        {
            int PassedTests = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT COUNT(*)FROM TestAppointments inner join Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID\r\n" +
                           "WHERE ( LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID AND TestResult = 1);";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                PassedTests = Convert.ToInt32(command.ExecuteScalar());

            }

            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }

            finally
            {
                connection.Close();
            }

            return PassedTests;

        }
        public static int GetFailedTestsByLocalDrivingLicenseID(
            int LocalDrivingLicenseApplicationID,
            int TestTypeID)
        {
            int FailedTests = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query =
                @"SELECT COUNT(*)
                FROM TestAppointments
                INNER JOIN Tests
                    ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                  AND TestTypeID = @TestTypeID
                  AND TestResult = 0;";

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
                FailedTests = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex);
            }
            finally
            {
                connection.Close();
            }

            return FailedTests;
        }

        public static bool IsTestPassed(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsPassed = false;

            string query = @"
                            SELECT TOP 1 TestResult
                            FROM Tests
                            INNER JOIN TestAppointments
                                ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                            WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                              AND TestAppointments.TestTypeID = @TestTypeID
                              AND Tests.TestResult = 1";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                        IsPassed = true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsPassed;
        }

        public static bool IsTestFailed(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsPassed = false;

            string query = @"
                            SELECT TOP 1 TestResult
                            FROM Tests
                            INNER JOIN TestAppointments
                                ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                            WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                              AND TestAppointments.TestTypeID = @TestTypeID
                              AND Tests.TestResult = 0";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                        IsPassed = true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex);
                }
            }

            return IsPassed;
        }
        public static int TakeTest( int TestAppointmentID,bool TestResult,string Notes,int CreatedByUserID)
        {
            int ID = -1;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                INSERT INTO Tests
                                (
                                    TestAppointmentID,
                                    TestResult,
                                    Notes,
                                    CreatedByUserID
                                )
                                VALUES
                                (
                                    @TestAppointmentID,
                                    @TestResult,
                                    @Notes,
                                    @CreatedByUserID
                                );
                               
                                SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@TestAppointmentID", TestAppointmentID);

                    command.Parameters.AddWithValue(
                        "@TestResult", TestResult);

                    command.Parameters.AddWithValue(
                        "@Notes", string.IsNullOrWhiteSpace(Notes) ? (object)DBNull.Value : Notes);

                    command.Parameters.AddWithValue(
                        "@CreatedByUserID", CreatedByUserID);

                    try
                    {
                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null)
                            ID = Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        clsEventLogger.LogError(ex);
                    }
                }
            }

            return ID;
        }
    }
}
