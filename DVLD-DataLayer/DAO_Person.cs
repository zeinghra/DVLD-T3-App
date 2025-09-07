using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataLayer
{
    public static class DAO_Person
    {
        public static bool GetPersonByNationalId(ref int PersonId, int NationalId
            , ref string FirstName, ref string SecondName, ref string ThirdName
            , ref string LastName, ref DateTime BirthDate, ref string Address
            , ref string Email, ref int CountryId, ref string ImageUrl
            , ref char Gender, ref string Phone)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);
            string query = "SELECT * FROM person WHERE national_id = @NationalId";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalId", NationalId);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    PersonId = (int)reader["person_id"];
                    NationalId = (int)reader["national_id"];
                    FirstName = (string)reader["first_name"];
                    SecondName = (string)reader["second_name"];
                    ThirdName = (string)reader["third_name"];
                    LastName = (string)reader["last_name"];
                    BirthDate = (DateTime)reader["birth_date"];
                    Address = (string)reader["address"];
                    Email = (string)reader["email"];
                    CountryId = (int)reader["country_id"];
                    if (reader["image_url"] != DBNull.Value)
                        ImageUrl = (string)reader["image_url"];
                    if (Char.TryParse((string)reader["gender"], out char gender))
                        Gender = gender;
                    Phone = (string)reader["phone"];
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                IsFound = false;
                connection.Close();
            }
            return IsFound;
        }

        public static int AddPerson(int NationalId, string FirstName
            , string SecondName, string ThirdName
            , string LastName, DateTime BirthDate, string Address
            , string Email, int CountryId, string ImageUrl
            , char Gender, string Phone)
        {
            int personId = -1;

            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);

            string query = @"INSERT INTO person (national_id, first_name, second_name
            , third_name, last_name, birth_date, address, email, country_id, image_url, gender, phone)
            VALUES (@NationalId, @FirstName, @SecondName, @ThirdName, @LastName,
            @BirthDate, @Address, @Email, @CountryId, @ImageUrl, @Gender, @Phone);
            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalId", NationalId);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@BirthDate", BirthDate);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@CountryId", CountryId);
            if (!string.IsNullOrWhiteSpace(ImageUrl))
                command.Parameters.AddWithValue("@ImageUrl", ImageUrl);
            else
                command.Parameters.AddWithValue("@ImageUrl", DBNull.Value);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Phone", Phone);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    personId = insertedId;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                connection.Close();
            }

            return personId;
        }

        public static bool UpdatePerson(int PersonId, int NationalId, string FirstName
            , string SecondName, string ThirdName
            , string LastName, DateTime BirthDate, string Address
            , string Email, int CountryId, string ImageUrl
            , char Gender, string Phone)
        {
            bool isUpdated = false;

            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);

            string query = @"UPDATE person SET first_name = @FirstName
        , second_name = @SecondName, third_name= @ThirdName, last_name= @Last_Name
        , birth_date = @BirthDate, address = @Address, email = @Email
        , country_id = @CountryId, image_url= @ImageUrl, gender= @Gender, phone = @Phone";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThridName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@BirthDate", BirthDate);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@CountryId", CountryId);

            if (!string.IsNullOrWhiteSpace(ImageUrl))
                command.Parameters.AddWithValue("@ImageUrl", ImageUrl);
            else
                command.Parameters.AddWithValue("@ImageUrl", DBNull.Value);

            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Phone", Phone);

            try
            {
                connection.Open();
                int RowsAffected = command.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    isUpdated = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                connection.Close();
            }

            return isUpdated;
        }

        public static bool DeletePerson(int PersonId)
        {
            bool isDeleted = false;
            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);

            string query = "DELETE FROM person WHERE person_id = @PersonId";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonId", PersonId);

            try
            {
                connection.Open();
                int RowsAffected = command.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    isDeleted = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                connection.Close();
            }
            return isDeleted;
        }

        public static DataTable GetPeople()
        {
            DataTable tb = new DataTable();

            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);
            string query = "SELECT * FROM person";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    tb.Load(reader);
                }
            }
            catch
            {
            }
            finally
            {
                connection.Close();
            }
            return tb;
        }
    }
}
