using System;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsApplicationData
    {
        public static int GetActiveAppID(int personId, byte licenseClassID)
        {
            int appID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select Applications.ApplicationID from Applications
                        inner join LocalDrivingLicenseApplications
                        on LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                        where LicenseClassID = @licenseClassID
                        and ApplicantPersonID = @personId
                        and ApplicationStatus = 1;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseClassID", licenseClassID);
                        Cmd.Parameters.AddWithValue("@personId", personId);
                        Con.Open();

                        appID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get Active Application ID by class License ID and " +
                    "Applicant Person ID");
            }

            return appID;
        }
        public static bool IsLicenseIssued(int applicationId)
        {
            bool IsLicenseIssued = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select found = 1 from Applications
                        inner join Licenses
                        on Licenses.ApplicationID =Applications.ApplicationID
                        where Licenses.ApplicationID = @applicationId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationId", applicationId);
                        Con.Open();

                        IsLicenseIssued = H.Bool(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Checking if License Issued");
            }

            return IsLicenseIssued;
        }
        public static bool Delete(int applicationId)
        {
            bool IsDeleted = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"delete from Applications 
                                    where applicationId = @applicationId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationId", applicationId);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            IsDeleted = Cmd.ExecuteNonQuery() > 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Deleting Application");
            }

            return IsDeleted;
        }
        public static bool IsExist(int applicationId)
        {
            bool isExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select Found = 1 from Applications 
                                where applicationId = @applicationId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationId", applicationId);
                        Con.Open();

                        isExist = H.Int(Cmd.ExecuteScalar()) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding is Application Exist");
            }

            return isExist;
        }
        public static bool Find(int applicationId, ref byte applicationStatus,
            ref int applicantPersonID, ref int createdByUserID,ref byte applicationTypeId,
            ref decimal PaidFees, ref DateTime ApplicationDate,  ref DateTime lastStatusDate)
        {
            bool isExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from Applications 
                                    where applicationId = @applicationId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationId", applicationId);
                        Con.Open();

                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if(Reader.Read())
                            {
                                applicantPersonID = H.Int(Reader["applicantPersonID"]);
                                createdByUserID = H.Int(Reader["createdByUserID"]);
                                applicationTypeId = H.Byte(Reader["applicationTypeID"]);
                                applicationStatus = H.Byte(Reader["applicationStatus"]);
                                PaidFees = H.Dec(Reader["paidFees"]);
                                ApplicationDate = H.Date(Reader["applicationDate"]);
                                lastStatusDate = H.Date(Reader["lastStatusDate"]);

                                isExist = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Application");
            }

            return isExist;
        }
        public static int Add(byte applicationIdStatus, int applicantPersonID, int createdByUserID,
            byte applicationtypeId, decimal applicationFees, DateTime applicationDate,
            DateTime lastStatusDate)
        {
            int applicationId = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"insert into Applications values ( 
                                @applicantPersonID, @applicationDate, @applicationTypeID,
                                @applicationStatus, @lastStatusDate, @PaidFees,
                                @createdByUserID)  select @@Identity;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();

                        Cmd.Parameters.AddWithValue("@applicantPersonID", applicantPersonID);
                        Cmd.Parameters.AddWithValue("@applicationDate", applicationDate);
                        Cmd.Parameters.AddWithValue("@applicationTypeID", applicationtypeId);
                        Cmd.Parameters.AddWithValue("@applicationStatus", applicationIdStatus);
                        Cmd.Parameters.AddWithValue("@PaidFees", applicationFees);
                        Cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);
                        Cmd.Parameters.AddWithValue("@lastStatusDate", lastStatusDate);

                        applicationId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding Application");
            }

            return applicationId;
        }
        public static bool ChangeStatus(int applicationId, byte applicationStatus)
        {
            bool isStatusUpdated = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"update Applications 
                                set applicationStatus = @applicationStatus,
                                lastStatusDate = GetDate()
                                where applicationId = @applicationId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationStatus", applicationStatus);
                        Cmd.Parameters.AddWithValue("@applicationId", applicationId);

                        Con.Open();


                        isStatusUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Updating Application Status");
            }

            return isStatusUpdated;
        }
    }
}
