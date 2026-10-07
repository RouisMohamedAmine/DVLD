using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsPeopleDataAccess
    {

        public static int AddNew(string NationalNumber,
            string FirstName, string SecondName, string ThirdName,
            string LastName, DateTime DateOfBirth, bool Gendor,
            string Address, string Phone, string Email,
            int NationalityCountryID, string ImagePath)
        {
            int PersonID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                   INSERT INTO People
                   (
                       NationalNumber,
                       FirstName,
                       SecondName,
                       ThirdName,
                       LastName,
                       DateOfBirth,
                       Gendor,
                       Address,
                       Phone,
                       Email,
                       NationalityCountryID,
                       ImagePath
                   )
                   VALUES
                   (
                       @NationalNumber,
                       @FirstName,
                       @SecondName,
                       @ThirdName,
                       @LastName,
                       @DateOfBirth,
                       @Gendor,
                       @Address,
                       @Phone,
                       @Email,
                       @NationalityCountryID,
                       @ImagePath
                   );
                  
                   SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@NationalNumber", NationalNumber);
                command.Parameters.AddWithValue("@FirstName", FirstName);

                if (!string.IsNullOrWhiteSpace(SecondName))
                    command.Parameters.AddWithValue("@SecondName",SecondName);
                else
                    command.Parameters.AddWithValue("@SecondName", DBNull.Value);

                if (!string.IsNullOrWhiteSpace(ThirdName))
                    command.Parameters.AddWithValue("@ThirdName", ThirdName);
                else
                    command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

                command.Parameters.AddWithValue("@LastName", LastName);
                command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                command.Parameters.AddWithValue("@Gendor", Gendor);
                command.Parameters.AddWithValue("@Address", Address);
                command.Parameters.AddWithValue("@Phone", Phone);

                if (!string.IsNullOrWhiteSpace(Email))
                    command.Parameters.AddWithValue("@Email", Email);
                else
                    command.Parameters.AddWithValue("@Email", DBNull.Value);

                command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

                if (!string.IsNullOrWhiteSpace(ImagePath))
                    command.Parameters.AddWithValue("@ImagePath", ImagePath);
                else
                    command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                        PersonID = id;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return PersonID;
        }

        public static bool Update(int PersonID,string NationalNumber,
          string FirstName, string SecondName, string ThirdName,
          string LastName, DateTime DateOfBirth, bool Gendor,
          string Address, string Phone, string Email, int NationalityCountryID,
          string ImagePath)
        {
            int  rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update  People  
                            set NationalNumber = @NationalNumber,
                                FirstName = @FirstName, 
                                SecondName = @SecondName, 
                                ThirdName = @ThirdName, 
                                LastName = @LastName, 
                                DateOfBirth = @DateOfBirth,
                                Gendor = @Gendor, 
                                Address = @Address, 
                                Phone = @Phone, 
                                Email = @Email, 
                                NationalityCountryID = @nationalityCountryID,
                                ImagePath =@ImagePath
                                where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            command.Parameters.AddWithValue("@NationalNumber", NationalNumber);
            command.Parameters.AddWithValue("@FirstName", FirstName);

            if (!string.IsNullOrWhiteSpace(SecondName))
                command.Parameters.AddWithValue("@SecondName", SecondName);
            else
                command.Parameters.AddWithValue("@SecondName", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(ThirdName))
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);

            if (!string.IsNullOrWhiteSpace(Email))
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (!string.IsNullOrWhiteSpace(ImagePath))
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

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

        public static bool Delete(int PersonID)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete From people WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);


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
        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement ";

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
            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close ();
            }

            return dt;

        }

        public static bool FindbyPersonID(int PersonID,ref string NationalNumber,ref string FirstName,ref string SecondName,ref string ThirdName,
                                           ref string LastName,ref DateTime DateofBirth,ref bool Gender,ref string Address,ref string Phone,
                                           ref string Email,ref int NationalityCountryID,ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM People WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                
                if (reader.Read())
                {
                    IsFound = true;

                    NationalNumber = (string)reader["NationalNumber"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = reader["SecondName"] != DBNull.Value ? (string)reader["SecondName"]: "";
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"]: "";
                    LastName = (string)reader["LastName"];
                    DateofBirth = (DateTime)reader["DateOfBirth"];
                    Gender = Convert.ToInt32(reader["Gendor"]) == 1;
                    
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : "";
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static bool FindbyNationalNumber(string NationalNumber, ref int PersonID,
          ref string FirstName, ref string SecondName, ref string ThirdName,
          ref string LastName, ref DateTime DateofBirth, ref bool Gender,
          ref string Address,ref string Phone,ref string Email, ref int NationalityCountryID,
          ref string ImagePath)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM People WHERE NationalNumber = @NationalNumber";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNumber",NationalNumber );

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = reader["SecondName"] != DBNull.Value ? (string)reader["SecondName"] : "";
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : "";
                    LastName = (string)reader["LastName"];
                    DateofBirth = (DateTime)reader["DateOfBirth"];
                    Gender = (bool)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] != DBNull.Value? (string)reader["Email"]: "";
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";


                }

                else
                {

                    IsFound = false;

                }

                reader.Close();

            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return IsFound;

        }

        public static DataTable GetPersonbyID(int PersonID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE [Person ID] = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbyNationalNumber(string NationalNumber)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE [National No.] Like @NationalNumber + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNumber", NationalNumber);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbyFirstName(string FirstName)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE [First Name] Like @FirstName + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbySecondName(string SecondName)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE [Second Name] Like @SecondName + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SecondName", SecondName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
           
            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbyThirdName(string ThirdName)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE [Third Name] Like @ThirdName + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ThirdName", ThirdName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
             
            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbyLastName(string LastName)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE [Last Name] Like @LastName + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LastName", LastName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
                
            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbyNationality( string Nationality)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE Nationality Like @Nationality + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Nationality", Nationality);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
                
            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static DataTable GetPersonbyGender(string Gender)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE Gender Like @Gender + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Gender", Gender);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
                
            }

            catch (Exception ex)
            {
                //console.Error.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbyPhone(string Phone)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE Phone Like @Phone + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Phone", Phone);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
                
            }

            catch (Exception ex)
            {
               //Console.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonbyEmail(string Email)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM PeopleManagement WHERE Email Like @Email + '%'";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", Email);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
                
            }

            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;

        }


    }
}
