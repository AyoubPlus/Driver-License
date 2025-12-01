using System;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsTestData
    {
        public static int Add(int createdByUserId, string notes, int testAppointmentId,
            bool testResult)
        {
            int lDLAppId = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = 
                        @"insert into Tests values(
                        @testAppointmentId, @testResult, @notes, @createdByUserId)
                        select @@IDENTITY";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@createdByUserId", createdByUserId);
                        Cmd.Parameters.AddWithValue("@testResult", testResult);
                        Cmd.Parameters.AddWithValue("@testAppointmentId", testAppointmentId);
                        Cmd.Parameters.AddWithValue("@notes", notes);

                        Con.Open();

                        lDLAppId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding Test");
            }

            return lDLAppId;
        }
        public static bool Delete(int testId)
        {
            bool IsDeleted = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "delete from Tests where testId = @testId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testId", testId);
                        Con.Open();
                        IsDeleted = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Deleting Test");
            }

            return IsDeleted;
        }
        public static bool Find(int testId, ref int createdByUserId, ref int testAppointmentId,
            ref string notes, ref bool testResult)
        {
            bool isExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from Tests
                                    where testId = @testId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testId", testId);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                createdByUserId = H.Int(Reader["createdByUserId"]);
                                testAppointmentId = H.Int(Reader["testAppointmentId"]);
                                notes = H.Str(Reader["notes"]);
                                testResult = H.Bool(Reader["testResult"]);

                                isExist = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Test By Id");
            }

            return isExist;
        }
        public static bool Update(int testId, int createdByUserId, int testAppointmentId,
            string notes, bool testResult)
        {
            bool isUpdated = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"Update Tests set testAppointmentId = @testAppointmentId,
                        testResult = @testResult, notes = @notes,
                        createdByUserId = @createdByUserId where testId = @testId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testId", testId);
                        Cmd.Parameters.AddWithValue("@createdByUserId", createdByUserId);
                        Cmd.Parameters.AddWithValue("@testResult", testResult);
                        Cmd.Parameters.AddWithValue("@testAppointmentId", testAppointmentId);
                        Cmd.Parameters.AddWithValue("@notes", notes);

                        Con.Open();

                        isUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Updating Test");
            }

            return isUpdated;
        }
    }
}
