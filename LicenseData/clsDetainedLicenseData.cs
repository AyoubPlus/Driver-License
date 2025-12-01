using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsDetainedLicenseData
    {
        static public bool Release(int licenseID, int releasedByUserID,
            int releaseApplicationID)
        {
            bool isReleased = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"update DetainedLicenses set IsReleased = 1,
                        ReleaseDate = GetDate(), ReleasedByUserID = @ReleasedByUserID,
                        ReleaseApplicationID = @ReleaseApplicationID
                        where LicenseID = 1;
                        update Licenses set IsActive = 1
                        where LicenseID = 1";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseID", licenseID);
                        Cmd.Parameters.AddWithValue("@ReleasedByUserID", releasedByUserID);
                        Cmd.Parameters.AddWithValue("@ReleaseApplicationID", releaseApplicationID);
                        Con.Open();

                        isReleased = H.Int(Cmd.ExecuteScalar()) == 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Release Detained License");
            }

            return isReleased;
        }
        public static bool ReleaseDetainedLicense(int licenseID)
        {
            bool isOperationSucced = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"update DetainedLicenses set IsReleased = 1
                                    where LicenseId = @licenseId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseId", licenseID);
                        Con.Open();

                        isOperationSucced = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Release or Detain License");
            }

            return isOperationSucced;
        }
        static public DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =  @"select * from DetainedLicenses_View;";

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
                U.ThrowException(ex, "Get All Detained Licenses");
            }

            return dt;
        }
        static public bool Find(int detainID, ref int licenseID, ref DateTime detainDate,
            ref decimal fineFees, ref int createdByUserID, ref bool isReleased,
            ref DateTime releaseDate, ref int releasedByUserID, ref int releaseApplicationID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from DetainedLicenses 
                                    where detainID = @detainID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@detainID", detainID);
                        Con.Open();

                        using (SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                licenseID = H.Int(reader["licenseID"]);
                                detainDate = H.Date(reader["detainDate"]);
                                fineFees = H.Dec(reader["fineFees"]);
                                isReleased = H.Bool(reader["isReleased"]);
                                createdByUserID = H.Int(reader["createdByUserID"]);
                                releaseDate = H.Date(reader["releaseDate"]);
                                releasedByUserID = H.Int(reader["releasedByUserID"]);
                                releaseApplicationID = H.Int(reader["releaseApplicationID"]);

                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Detained License By Detain ID");
            }

            return isFound;
        }
        static public bool Find(ref int detainID, int licenseID, ref DateTime detainDate,
            ref decimal fineFees, ref int createdByUserID, ref bool isReleased,
            ref DateTime releaseDate, ref int releasedByUserID, ref int releaseApplicationID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from DetainedLicenses 
                                    where licenseID = @licenseID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseID", licenseID);
                        Con.Open();

                        using (SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                licenseID = H.Int(reader["detainID"]);
                                detainDate = H.Date(reader["detainDate"]);
                                fineFees = H.Dec(reader["fineFees"]);
                                isReleased = H.Bool(reader["isReleased"]);
                                createdByUserID = H.Int(reader["createdByUserID"]);
                                releaseDate = H.Date(reader["releaseDate"]);
                                releasedByUserID = H.Int(reader["releasedByUserID"]);
                                releaseApplicationID = H.Int(reader["releaseApplicationID"]);

                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Detained License By License ID");
            }

            return isFound;
        }
        static public int Add(int licenseID, decimal fineFees, int createdByUserID)
        {
            int detainID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"insert into DetainedLicenses (LicenseID, FineFees, CreatedByUserID)
                        values(
                        @LicenseID,  @FineFees, @CreatedByUserID, GetDate(), 0,
                        @ReleaseDate, @ReleasedByUserID, @ReleaseApplicationID)
                        select @@Identity;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@LicenseID", licenseID);
                        Cmd.Parameters.AddWithValue("@FineFees", fineFees);
                        Cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
                        
                        Con.Open();

                        detainID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding Detained License");
            }

            return detainID;
        }
    }
}
