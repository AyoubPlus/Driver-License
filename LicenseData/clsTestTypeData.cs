using System;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsTestTypeData
    {
        static public DataTable GetAll()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = 
                        @"select TestTypeID as [ID], TestTypeTitle as [Title],
                        TestTypeDescription as [Description], TestTypeFees as [Fees] 
                        from TestTypes;";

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
        public static byte Add(string testTypeTitle, string testTypeDescription, 
            decimal testTypeFees)
        {
            byte testTypeID = 0;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"insert into TestTypes
                        (testTypeTitle, testTypeDescription, testTypeFees) values(
                        @testTypeTitle, @testTypeDescription, @testTypeFees) 
                        select @@Identity";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testTypeTitle", testTypeTitle);
                        Cmd.Parameters.AddWithValue("@testTypeDescription", testTypeDescription);
                        Cmd.Parameters.AddWithValue("@testTypeFees", testTypeFees);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                testTypeFees = H.Dec(Reader["testTypeFees"]);
                                testTypeTitle = H.Str(Reader["testTypeTitle"]);
                                testTypeDescription = H.Str(Reader["testTypeDescription"]);

                                testTypeID = H.Byte(Cmd.ExecuteScalar());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding TestType");
            }

            return testTypeID;
        }
        public static bool Delete(int testTypeId)
        {
            throw new NotImplementedException();
        }
        public static bool Find(byte testTypeID, ref string testTypeTitle, 
            ref string testTypeDescription, ref decimal testTypeFees)
        {
            bool isExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from TestTypes
                                    where testTypeID = @testTypeID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testTypeID", testTypeID);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                testTypeFees = H.Dec(Reader["testTypeFees"]);
                                testTypeTitle = H.Str(Reader["testTypeTitle"]);
                                testTypeDescription = H.Str(Reader["testTypeDescription"]);

                                isExist = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding TestType By Id");
            }

            return isExist;
        }
        public static decimal GetFees(byte testTypeId)
        {
            decimal fees = 0m;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select TestTypeFees from TestTypes
                                    where testTypeID = @testTypeID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testTypeId", testTypeId);
                        Con.Open();

                        fees = H.Dec(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "clsTestTypeData: Get TestType Fees");
            }

            return fees;
        }
        public static bool Update(byte testTypeID, string testTypeTitle, 
            string testTypeDescription, decimal testTypeFees)
        {
            bool IsUpdated = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"update TestTypes
                        set testTypeTitle = @testTypeTitle,
                        testTypeDescription = @testTypeDescription,
                        testTypeFees = @testTypeFees
                        where testTypeId = @testTypeId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testTypeId", testTypeID);
                        Cmd.Parameters.AddWithValue("@testTypeTitle", testTypeTitle);
                        Cmd.Parameters.AddWithValue("@testTypeDescription", testTypeDescription);
                        Cmd.Parameters.AddWithValue("@testTypeFees", testTypeFees);
                        Con.Open();

                        IsUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Updating TestType");
            }

            return IsUpdated;
        }
    }
}
