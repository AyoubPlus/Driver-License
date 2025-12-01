using System;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsLDLAppData
    {
        static public int GetLicenseId(int lDLAppId)
        {
            int licenseID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select Licenses.LicenseID from Applications 
                        inner join Licenses
                        on Licenses.ApplicationID = Applications.ApplicationID
                        inner join LocalDrivingLicenseApplications
                        on LocalDrivingLicenseApplications.ApplicationID 
                        = Applications.ApplicationID
                        where LocalDrivingLicenseApplicationID = @lDLAppId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Con.Open();

                        licenseID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "LDLApp Data: Get License id by LDLApp ID");
            }

            return licenseID;
        }
        static public bool Find(int lDLAppId, ref int applicationID, ref byte licenseClassId)
        {
            bool isExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from LocalDrivingLicenseApplications 
                                    where LocalDrivingLicenseApplicationId = @lDLAppId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                licenseClassId = H.Byte(Reader["licenseClassId"]);
                                applicationID = H.Int(Reader["applicationID"]);

                                isExist = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Local Driving License Application By Id");
            }

            return isExist;
        }
        static public int Add(int applicationID, byte licenseClassId)
        {
            int lDLAppId = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"insert into LocalDrivingLicenseApplications values(
                                    @applicationID, @licenseClassId) select @@IDENTITY";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationID", applicationID);
                        Cmd.Parameters.AddWithValue("@licenseClassId", licenseClassId);
                        Con.Open();

                        lDLAppId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding Local Driving License Application");
            }

            return lDLAppId;
        }
        static public bool Update(int lDLAppId, int applicationID, byte licenseClassId)
        {
            bool isUpdated = false;
            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"update LocalDrivingLicenseApplications 
                                    set applicationID = @applicationID,
                                    licenseClassId = @licenseClassId
                                    where LocalDrivingLicenseApplicationId = @lDLAppId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Cmd.Parameters.AddWithValue("@applicationID", applicationID);
                        Cmd.Parameters.AddWithValue("@licenseClassId", licenseClassId);
                        Con.Open();

                        isUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Updating Local Driving License Application");
            }

            return isUpdated;
        }
        static public int GetApplicationId(int lDLAppId)
        {
            int appliactionId = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select applicationId from LocalDrivingLicenseApplications 
                                    where LocalDrivingLicenseApplicationId = @lDLAppId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Con.Open();

                        appliactionId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Local Driving License Application");
            }

            return appliactionId;
        }
        static public bool Find(ref int lDLAppId, int applicationID, ref byte licenseClassId)
        {
            bool isExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from LocalDrivingLicenseApplications 
                                    where applicationID = @applicationID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                licenseClassId = H.Byte(Reader["licenseClassId"]);
                                lDLAppId = H.Int(Reader["LocalDrivingLicenseApplicationId"]);

                                isExist = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Local Driving License Application By Appiaction Id");
            }

            return isExist;
        }
        public static bool Delete(int lDLAppId)
        {
            bool IsDeleted = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"delete from LocalDrivingLicenseApplications 
                        where LocalDrivingLicenseApplicationId = @applicationId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationId", lDLAppId);
                        Con.Open();
                        IsDeleted = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Deleting Local Driving License Application");
            }

            return IsDeleted;
        }
        static public DataTable GetAll()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select * from LocalDrivingLicenseApplications_View";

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
                U.ThrowException(ex, "Get All Local Driving License Applications");
            }

            return dt;
        }
        public static byte GetPassedTests(int lDLAppId)
        {
            byte passedTests = 0;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select COUNT(Tests.TestAppointmentID) from Tests                                    
                        inner join TestAppointments                                    
                        on TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                        where TestResult = 1 and LocalDrivingLicenseApplicationID = @lDLAppId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Con.Open();

                        passedTests = H.Byte(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get Passed Tests");
            }

            return passedTests;
        }
        public static bool IsPaassedTestType(int lDLAppId, byte testType)
        {
            bool IspassedTest = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select Tests.TestResult from Tests inner join TestAppointments                                    
                        on TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                        where LocalDrivingLicenseApplicationID = @lDLAppId
                        and TestAppointments.TestTypeID = @testType
                        order by TestAppointments.TestAppointmentID desc;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Cmd.Parameters.AddWithValue("@testType", testType);
                        Con.Open();

                        IspassedTest = H.Bool(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "checking if Passed Test Type");
            }

            return IspassedTest;
        }
        public static int GetTestTrials(int lDLAppId, byte testType)
        {
            int trials = 0;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select count(Tests.TestResult) from Tests inner join TestAppointments                                    
                        on TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                        where LocalDrivingLicenseApplicationID = @lDLAppId
                        and TestAppointments.TestTypeID = @testType;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Cmd.Parameters.AddWithValue("@testType", testType);
                        Con.Open();

                        trials = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "get number Of Test Trial");
            }

            return trials;
        }
        public static int GetLastTestAppointmentID(int lDLAppId, byte testType)
        {
            int testAppointmentID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select TestAppointmentID from  TestAppointments                                    
                        where LocalDrivingLicenseApplicationID = @lDLAppId
                        and TestAppointments.TestTypeID = @testType
						order by TestAppointmentID desc";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Cmd.Parameters.AddWithValue("@testType", testType);
                        Con.Open();

                        testAppointmentID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get Last Test Appointment ID");
            }

            return testAppointmentID;
        }
        public static bool IsThereAnActiveScheduledTest(int lDLAppId, byte testTypeId)
        {
            bool IsthereActiveAppointment = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select top 1 found = 1 from TestAppointments                                    
                        where testTypeID = @testTypeID
                        and LocalDrivingLicenseApplicationID = @lDLAppId 
                        and isLocked = 0
						order by TestAppointments.AppointmentDate desc;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Cmd.Parameters.AddWithValue("@testTypeID", testTypeId);
                        Con.Open();

                        IsthereActiveAppointment = H.Bool(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "LDLApp Data: checking if there an active test Appointment");
            }

            return IsthereActiveAppointment;
        }
    }
}
