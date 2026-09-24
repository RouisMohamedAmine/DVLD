using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsApplicationsDataAccess
    {
        public static bool FindbyAppID( int ApplicationID, ref int ApplicantPesronID,ref int CreatedByUserID,ref int AppTypeID ,ref DateTime AppDate,
                               ref DateTime LastStatusDate, ref int Appstatus,ref double PaidFees)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Applications WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    ApplicantPesronID = (int)reader["ApplicantPersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    AppTypeID = (int)reader["ApplicationTypeID"];
                    AppDate = (DateTime)reader["ApplicationDate"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    Appstatus = Convert.ToInt32(reader["ApplicationStatus"]);
                    PaidFees = Convert.ToDouble(reader["paidFees"]);


                }

                else
                {

                    IsFound = false;

                }

                reader.Close();

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return IsFound;

        }

        public static bool FindbyPersonID(int ApplicantPesronID,ref int ApplicationID, ref int CreatedByUserID, ref int AppTypeID, ref DateTime AppDate,
                       ref DateTime LastStatusDate, ref int Appstatus, ref double PaidFees)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Applications WHERE ApplicantPersonID = @ApplicantPersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPesronID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    ApplicationID = (int)reader["ApplicationID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    AppTypeID = (int)reader["ApplicationTypeID"];
                    AppDate = (DateTime)reader["ApplicationDate"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    Appstatus = (int)reader["AppliacationStatus"];
                    PaidFees = (int)Convert.ToDouble(reader["paidFees"]);


                }

                else
                {

                    IsFound = false;

                }

                reader.Close();

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return IsFound;

        }

        public static int AddNew( int ApplicantPersonID, int CreatedByUserID, int ApplicationTypeID, DateTime ApplicationDate,
                                DateTime LastStatusDate,  int ApplicationStatus, double PaidFees)
        {
            int ApplicationID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                   INSERT INTO Applications
                   (
                       ApplicantPersonID,
                       CreatedByUserID,
                       ApplicationTypeID,
                       ApplicationDate,
                       LastStatusDate,
                       ApplicationStatus,
                       PaidFees

                   )
                   VALUES
                   (
                       @ApplicantPersonID,
                       @CreatedByUserID,
                       @ApplicationTypeID,
                       @ApplicationDate,
                       @LastStatusDate,
                       @ApplicationStatus,
                       @PaidFees
                   );
                  
                   SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                command.Parameters.AddWithValue("ApplicationDate", ApplicationDate);
                command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
                command.Parameters.AddWithValue("@PaidFees", PaidFees);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        ApplicationID = id;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return ApplicationID;
        }

        public static bool Update(int ApplicationID,int ApplicantPersonID,int ApplicationTypeID, DateTime LastStatusDate, int ApplicationStatus,double PaidFees)
        {
            int rowsAffected = 0;

            using (SqlConnection connection =
                   new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                 UPDATE Applications
                                 SET
                                     ApplicantPersonID = @ApplicantPersonID,
                                     ApplicationTypeID = @ApplicationTypeID,
                                     LastStatusDate = @LastStatusDate,
                                     ApplicationStatus = @ApplicationStatus,
                                     PaidFees = @PaidFees
                                 WHERE ApplicationID = @ApplicationID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
                command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
                command.Parameters.AddWithValue("@PaidFees", PaidFees);

                try
                {
                    connection.Open();

                    rowsAffected = command.ExecuteNonQuery();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return (rowsAffected > 0);
        }

        public static bool IsActiveApplicationExists(int PersonID,int LicenseClassID,int ApplicationStatus1,int ApplicationStatus2)
        {
            bool IsFound = false;

            using (SqlConnection connection =
                   new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                                SELECT 1
                                FROM LocalDrivingLicenseApplications L
                                INNER JOIN Applications A
                                    ON L.ApplicationID = A.ApplicationID
                                WHERE A.ApplicantPersonID = @PersonID
                                  AND L.LicenseClassID = @LicenseClassID
                                  AND (A.ApplicationStatus = @ApplicationStatus1 OR A.ApplicationStatus = @ApplicationStatus2) ";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@PersonID", PersonID);
                command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                command.Parameters.AddWithValue("@ApplicationStatus1", ApplicationStatus1);
                command.Parameters.AddWithValue("@ApplicationStatus2", ApplicationStatus2);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    IsFound = result != null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return IsFound;
        }

        public static bool Delete(int ApplicationID)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete From Applications WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


            try
            {
                connection.Open();

                RowEffected = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return RowEffected > 0;

        }

        public static bool UpdateStatus(int ApplicationID, int ApplicationStatus)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE  Applications SET ApplicationStatus = @ApplicationStatus WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);

        }

        public static bool UpdateStatusDate(int ApplicationID, DateTime LastStatusDate)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE  Applications SET LastStatusDate = @LastStatusDate WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);

        }



    }
}
