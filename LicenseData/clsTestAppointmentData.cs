using System;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsTestAppointmentData
    {
        static public DataTable GetAllTestAppointment(int lDLAppId, byte testType)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select TestAppointments.TestAppointmentID as [Appointment ID],
                        CONVERT(VARCHAR(10), TestAppointments.AppointmentDate, 23)
                        as [Appointment Date],
                        TestAppointments.PaidFees as [Paid Fees],
                        TestAppointments.IsLocked as [Is Locked]
                        from TestAppointments 
                        where TestAppointments.LocalDrivingLicenseApplicationID = @lDLAppId
                        and TestAppointments.TestTypeID = @testType";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testType", testType);
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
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
                U.ThrowException(ex, "Get All Local Driving License Appliaction"
                    + " Test Appointmnets per type");
            }

            return dt;
        }
        public static int Add(byte testTypeId, int lDLAppId, DateTime appointmentDate,
            decimal paidFees, int createdByUserId, bool isLocked, int retakeTestApplicationID)
        {
            int testAppointmentId = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"insert into TestAppointments values(
                        @testTypeId, @lDLAppId, @appointmentDate, @paidFees, @createdByUserId,
                        @isLocked, @RetakeTestApplicationID) select @@IDENTITY";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Con.Open();
                        H.Int(Cmd, "@RetakeTestApplicationID", retakeTestApplicationID);
                        H.Int(Cmd, "@createdByUserId", createdByUserId);
                        Cmd.Parameters.AddWithValue("@testTypeId", testTypeId);
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Cmd.Parameters.AddWithValue("@appointmentDate", appointmentDate);
                        Cmd.Parameters.AddWithValue("@paidFees", paidFees);
                        Cmd.Parameters.AddWithValue("@isLocked", isLocked);

                        testAppointmentId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding TestAppintment");
            }

            return testAppointmentId;
        }
        public static bool Delete(int testAppointmentId)
        {
            bool IsDeleted = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"delete from TestAppointments 
                                    where testAppointmentId = @testAppointmentId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testAppointmentId", testAppointmentId);
                        Con.Open();
                        IsDeleted = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Deleting TestAppointment");
            }

            return IsDeleted;
        }
        public static bool Find(int testAppointmentId, ref byte testTypeId, ref int lDLAppId,
            ref DateTime appointmentDate, ref decimal paidFees, ref int createdByUserId,
            ref bool isLocked, ref int retakeTestApplicationId)
        {
            bool isExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from TestAppointments
                                    where testAppointmentId = @testAppointmentId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testAppointmentId", testAppointmentId);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                createdByUserId = H.Int(Reader["createdByUserId"]);
                                testTypeId = H.Byte(Reader["testTypeId"]);
                                lDLAppId = H.Int(Reader["LocalDrivingLicenseApplicationID"]);
                                retakeTestApplicationId = H.Int(Reader["retakeTestApplicationId"]);
                                appointmentDate = H.Date(Reader["appointmentDate"]);
                                paidFees = H.Dec(Reader["paidFees"]);
                                isLocked = H.Bool(Reader["isLocked"]);

                                isExist = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding TestAppointment By Id");
            }

            return isExist;
        }
        public static bool Update(int testAppointmentId, byte testTypeId, int lDLAppId,
            DateTime appointmentDate, decimal paidFees, int createdByUserId, bool isLocked)
        {
            bool IsUpdated = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"Update TestAppointments set  testTypeId = @testTypeId,
                        LocalDrivingLicenseApplicationID = @lDLAppId, appointmentDate = @appointmentDate,
                        paidFees = @paidFees, createdByUserId = @createdByUserId,
                        isLocked = @isLocked  where testAppointmentId = @testAppointmentId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Con.Open();
                        Cmd.Parameters.AddWithValue("@testAppointmentId", testAppointmentId);
                        Cmd.Parameters.AddWithValue("@createdByUserId", createdByUserId);
                        Cmd.Parameters.AddWithValue("@testTypeId", testTypeId);
                        Cmd.Parameters.AddWithValue("@lDLAppId", lDLAppId);
                        Cmd.Parameters.AddWithValue("@appointmentDate", appointmentDate);
                        Cmd.Parameters.AddWithValue("@paidFees", paidFees);
                        Cmd.Parameters.AddWithValue("@isLocked", isLocked);

                        IsUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Updating TestAppintment");
            }

            return IsUpdated;
        }
        public static bool IsAppointmentLocked(int testAppointmentId)
        {
            bool isLocked = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select isLocked from TestAppointments 
                                    where testAppointmentId = @testAppointmentId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@testAppointmentId", testAppointmentId);
                        Con.Open();
                        isLocked = H.Bool(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Cheking if the Appointment is Locked");
            }

            return isLocked;
        }
    }
}
