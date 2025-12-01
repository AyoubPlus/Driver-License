using System;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsApplicationTypeData
    {
        static public bool Find(byte applicationTypeID, ref string applicationTypeTitle, 
            ref decimal applicationFees)
        {
            bool IsExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from ApplicationTypes
                                    where applicationTypeID = @applicationTypeID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationTypeID", applicationTypeID);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                applicationTypeTitle = H.Str(Reader["applicationTypeTitle"]);
                                applicationFees = H.Dec(Reader["applicationFees"]);

                                IsExist = true;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Application Type");
            }

            return IsExist;
        }
        static public bool Update(byte applicationTypeId, string applicationTypeTitle,
            decimal applicationFees)
        {
            bool isUpdated = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"update ApplicationTypes 
                        set applicationTypeTitle = @applicationTypeTitle, 
                        applicationFees = @applicationFees 
                        where applicationTypeId = @applicationTypeId ;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Cmd.Parameters.AddWithValue("@applicationTypeId", applicationTypeId);
                        Cmd.Parameters.AddWithValue("@applicationFees", applicationFees);
                        H.Str(Cmd, "@applicationTypeTitle", applicationTypeTitle);

                        Con.Open();

                        isUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Updating Application Type");
            }

            return isUpdated;
        }
        static public string GetName(byte applicationTypeId)
        {
            string title = "";

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select ApplicationTypetitle from ApplicationTypes 
                                    where applicationTypeId = @applicationTypeId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Cmd.Parameters.AddWithValue("@applicationTypeId", applicationTypeId);

                        Con.Open();

                        title = H.Str(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get Application Type Name");
            }

            return title;
        }
        static public decimal GetFees(byte applicationTypeId)
        {
            decimal fees = 0m;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select applicationfees from ApplicationTypes 
                                    where applicationTypeId = @applicationTypeId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Cmd.Parameters.AddWithValue("@applicationTypeId", applicationTypeId);

                        Con.Open();

                        fees = H.Dec(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get Application Type Fees");
            }

            return fees;
        }
        static public DataTable GetAll()
        {
            DataTable dt = new DataTable(); 

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "select * from ApplicationTypes;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();
                        using (SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get All Applications");
            }

            return dt;
        }
    }
}
