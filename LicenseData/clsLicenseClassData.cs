using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsLicenseClassData
    {
        static public int GetDefaultValidityLength(byte licenseClassID)
        {
            int defaultValidityLength = 0;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @" select DefaultValidityLength from LicenseClasses
                                    where licenseClassID = @licenseClassID ";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Cmd.Parameters.AddWithValue("@licenseClassID", licenseClassID);

                        Con.Open();

                        defaultValidityLength = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get License Class Default Validity Length");
            }

            return defaultValidityLength;
        }
        static public bool Find(byte licenseClassId, ref string className, 
            ref string classDescription, ref byte minimumAllowedAge, 
            ref byte DefaultValidityLength, ref decimal classFees)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @" select * from LicenseClasses
                                    where licenseClassId = @licenseClassId ";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseClassId", licenseClassId);
                        Con.Open();

                        using(SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                className = H.Str(reader["className"]);
                                classDescription = H.Str(reader["classDescription"]);
                                minimumAllowedAge = H.Byte(reader["MinimumAllowedAge"]);
                                DefaultValidityLength = H.Byte(reader["DefaultValidityLength"]);
                                classFees = H.Dec(reader["classFees"]);

                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding License Class");
            }

            return isFound;
        }
        static public decimal GetFees(byte licenseClassId)
        {
            decimal fees = 0;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @" select fees from LicenseClasses  
                                    where licenseClassId = @licenseClassId ";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Cmd.Parameters.AddWithValue("@licenseClassId", licenseClassId);

                        Con.Open();

                        fees = H.Dec(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get License Class Fees");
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
                    string Query = @"select licenseClassId as [Class Id ],
                                    className as [Name], classDescription as [Description],
                                    MinimumAllowedAge as [Minimum Allowed Age] ,
                                    DefaultValidityLength as [Default Validity Length], 
                                    Fees from LicenseClasses";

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
                U.ThrowException(ex, "Get All License Classes");
            }

            return dt;
        }
        static public List<string> GetNames()
        {
            List<string> lNames = new List<string>();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "select className from LicenseClasses";
                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();
                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            while (Reader.Read())
                            {
                                lNames.Add(Reader["className"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get All License Classes Names");
            }

            return lNames;
        }
        static public string GetName(byte licenseClassId)
        {
            string Name = "";

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select Name from LicenseClasses
                                    where licenseClassId = @licenseClassId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Cmd.Parameters.AddWithValue("@licenseClassId", licenseClassId);

                        Con.Open();

                        Name = H.Str(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get License Class Name");
            }

            return Name;
        }
    }
}
