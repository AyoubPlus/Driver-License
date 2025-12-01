using System;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsInterDLicenseData
    {
        static public DataTable GetAll()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select InternationalLicenseID as [International License ID],
                        ApplicationID as [Application ID], DriverID as [Driver ID],
		                IssuedUsingLocalLicenseID as [Local License ID] , IssueDate, 
                        ExpirationDate, IsActive as [Is Active]
		                from InternationalLicenses";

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
                U.ThrowException(ex, "Get All Applicant Person Local Licenses");
            }

            return dt;
        }
        static public bool Find(int internationalLicenseID, ref int driverID,
            ref int issuedUsingLocalLicenseID, ref DateTime issueDate,
            ref DateTime expirationDate, ref bool isActive, ref int applicationId)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from InternationalLicenses 
                                    where internationalLicenseID = @internationalLicenseID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@internationalLicenseID",
                            internationalLicenseID);
                        Con.Open();

                        using (SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                issuedUsingLocalLicenseID = 
                                    H.Int(reader["issuedUsingLocalLicenseID"]);
                                isActive = H.Bool(reader["isActive"]);
                                issueDate = H.Date(reader["issueDate"]);
                                applicationId = H.Int(reader["applicationId"]);
                                driverID = H.Int(reader["driverID"]);
                                expirationDate = H.Date(reader["expirationDate"]);

                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding International License by interID ID");
            }

            return isFound;
        }
        static public int Add(int driverID,  int issuedUsingLocalLicenseID,
            DateTime issueDate, DateTime expirationDate, bool isActive, int applicationId,
            int createdByUserID)
        {
            int internationalLicenseID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = 
                        @"insert into InternationalLicenses values(
                        @applicationId, @driverID, @issuedUsingLocalLicenseID, @issueDate,
                        @expirationDate, @isActive, @createdByUserID) select @@Identity;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();

                        Cmd.Parameters.AddWithValue("@applicationId", applicationId);
                        Cmd.Parameters.AddWithValue("@driverID", driverID);
                        Cmd.Parameters.AddWithValue("@issuedUsingLocalLicenseID", issuedUsingLocalLicenseID);
                        Cmd.Parameters.AddWithValue("@issueDate", issueDate);
                        Cmd.Parameters.AddWithValue("@expirationDate", expirationDate);
                        Cmd.Parameters.AddWithValue("@isActive", isActive);
                        Cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);

                        internationalLicenseID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding International License");
            }

            return internationalLicenseID;
        }
    }
}
