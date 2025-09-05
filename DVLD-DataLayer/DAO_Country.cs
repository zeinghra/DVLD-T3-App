using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataLayer
{
    public static class DAO_Country
    {
        public static bool GetCountryById(int CountryId, ref string CountryName)
        {
            bool operation_succesfull = false;
            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);
            string query = "SELECT country_name from Countries WHERE country_id =@CountryId";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryId", CountryId);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result.ToString() != string.Empty)
                {
                    CountryName = (string)result;
                    operation_succesfull = true;
                    connection.Close();
                }
            }
            catch
            {
                connection.Close();
            }
            return operation_succesfull;
        }

        public static bool GetCountryByName(ref int CountryId, string CountryName)
        {
            bool operation_succesfull = false;
            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);
            string query = "SELECT country_id from Countries WHERE country_name =@CountryName";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int returnedId))
                {
                    CountryId = returnedId;
                    operation_succesfull = true;
                    connection.Close();
                }
            }
            catch
            {
                connection.Close();
            }
            return operation_succesfull;
        }

        public static DataTable GetAllCountries()
        {
            DataTable result = new DataTable();
            SqlConnection connection = new SqlConnection(AccessSettings.ConnectionString);
            string query = "SELECT country_id, country_name FROM Countries";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                    result.Load(reader);

                connection.Close();
            }
            catch
            {
                connection.Close();
            }
            return result;

        }
    }
}
