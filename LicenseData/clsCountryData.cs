using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;
using D = LicenseData.clsDataSettings;

namespace LicenseData
{
    public class clsCountryData
    {
        static public List<string> GetAllCountriesNames()
        {
            List<string> lCountries = new List<string>();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "select countryName from Countries";
                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();
                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            while (Reader.Read())
                            {
                                lCountries.Add(Reader["countryName"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex,"Load Countries Names");
            }

            return lCountries;
        }
        static public bool Find(int countryId, ref string countryName)
        {
            bool IsExist = false;
            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select countryName from Countries
                                    where countryId = @countryId";
                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@countryId", countryId);
                        Con.Open();
                        countryName = H.Str(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, $"Find Country With id= {countryId}");
            }

            return IsExist;
        }
    }
}
