using System.Data;
using DVLD_DataLayer;

namespace DVLD_BuisnessLayer
{
    public class Country
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        private Country() { }
        private Country(int countryId, string countryName)
        {
            CountryId = countryId;
            CountryName = countryName;
        }

        public static Country GetCountryByName(string CountryName)
        {
            int countryId = 0;

            if (DAO_Country.GetCountryByName(ref countryId, CountryName))
            {
                return new Country(countryId, CountryName);
            }
            return null;
        }
        public static Country GetCountryById(int CountryId)
        {
            string countryName = string.Empty;

            if (DAO_Country.GetCountryById(CountryId, ref countryName))
            {
                return new Country(CountryId, countryName);
            }
            return null;
        }

        public static DataTable GetAllCountries()
        {
            return DAO_Country.GetAllCountries();
        }

    }
}
