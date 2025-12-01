using LicenseData;
using System.Collections.Generic;
using System.Data;

namespace LicenseBusiness
{
    public class clsCountry
    {
        static public List<string> GetAllCountriesNames()
        {
            return clsCountryData.GetAllCountriesNames();
        }
        static public clsCountry Find(int countryId)
        {
            string countryName = "";
            if(clsCountryData.Find(countryId,ref countryName))
            {
                return new clsCountry(countryId, countryName);
            }
            else
            {
                return null;
            }
        }
        public clsCountry()
        {
            CountryId = -1;
            CountryName = "";
        }
        clsCountry(int countryId, string countryName)
        {
            CountryId = countryId;
            CountryName = countryName;
        }
        public int CountryId {  get; set; }
        public string CountryName { get; set; }
    }
}
