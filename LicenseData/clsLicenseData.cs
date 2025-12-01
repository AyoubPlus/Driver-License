using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsLicenseData
    {
        static public int GetID(int personID, byte licenseClassID)
        {
            int licenseID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select LicenseID from Applications inner join Licenses
                        on Licenses.ApplicationID = Applications.ApplicationID
                        where LicenseClassID = @licenseClassID
                        and ApplicantPersonID = @personID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseClassID", licenseClassID);
                        Cmd.Parameters.AddWithValue("@personID", personID);
                        Con.Open();

                        licenseID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get License ID by person ID and License Class ID");
            }

            return licenseID;
        }
        static public bool SetActive(int licenseId, bool isActive)
        {
            bool isOperationSucced = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @" update Licenses set isActive = @isActive
                                    where licenseId = @licenseId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseId", licenseId);
                        Cmd.Parameters.AddWithValue("@isActive", isActive);
                        Con.Open();

                        isOperationSucced = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Set Active For License");
            }

            return isOperationSucced;
        }
        static public DataTable GetAllLocalDriverLicenses()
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
        static public DataTable GetAllLocalDriverLicenses(int applicantPersonID)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select [License ID] = Licenses.LicenseID,         
                        [Application ID] = Applications.ApplicationID, 
                        [Class Name] = LicenseClasses.ClassName,      
                        [Issue Date] = Licenses.IssueDate,            
                        [Expiration Date] = Licenses.ExpirationDate,  
                        [Is Active] = Licenses.IsActive               
                        from Licenses inner join Applications 
                        on Applications.ApplicationID= Licenses.ApplicationID                      
                        inner join LicenseClasses                     
                        on LicenseClasses.LicenseClassID = Licenses.LicenseClassID                       
                        where Applications.ApplicantPersonID = @applicantPersonID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicantPersonID", applicantPersonID);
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
        static public DataTable GetAllInternationalDriverLicenses(int personID)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select                                                                  
                        [Inter License ID] = InternationalLicenses.InternationalLicenseID, 
                        [Application ID] = InternationalLicenses.ApplicationID,          
                        [Local License ID] = Licenses.LicenseID,                             
                        [Issue Date] = InternationalLicenses.IssueDate,                         
                        [Expiration Date] = InternationalLicenses.ExpirationDate,               
                        [Is Active] = InternationalLicenses.IsActive                            
                        from InternationalLicenses 
                        inner join Licenses                                                     
                        on InternationalLicenses.IssuedUsingLocalLicenseID = Licenses.LicenseID                                                    
                        inner join Drivers                                                      
                        on InternationalLicenses.DriverID = Drivers.DriverID                                                      
                        where Drivers.PersonID = @personID;   ";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@PersonId", personID);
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
                U.ThrowException(ex, "Get All Person International Licenses");
            }

            return dt;
        }
        static public int DriverActiveInterLicense(int driverID)
        {
            int interLicenseD = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select InternationalLicenseID from InternationalLicenses
                        where DriverID = @driverID and IsActive = 1;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@driverID", driverID);
                        Con.Open();

                        interLicenseD = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "checking if Have An Active International License");
            }

            return interLicenseD;
        }
        static public bool IsDetained(int licenseID)
        {
            bool isDetained = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select IsReleased  from DetainedLicenses
                        where LicenseID = 1 order by DetainID desc;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseID", licenseID);
                        Con.Open();

                        isDetained = H.Int(Cmd.ExecuteScalar()) == 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "checking if License Detained");
            }

            return isDetained;
        }
        static public bool Find(ref int licenseID, int applicationID, ref int driverID,
            ref byte licenseClassID, ref DateTime issueDate, ref DateTime expirationDate,
            ref string notes, ref decimal paidFees, ref bool isActive, ref byte issueReason,
            ref int createdByUserID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from Licenses 
                                    where applicationID = @applicationID""; ";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@applicationID", applicationID);
                        Con.Open();

                        using (SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                licenseID = H.Int(reader["licenseID"]);
                                notes = H.Str(reader["notes"]);
                                isActive = H.Bool(reader["isActive"]);
                                paidFees = H.Dec(reader["paidFees"]);
                                issueReason = H.Byte(reader["issueReason"]);
                                createdByUserID = H.Int(reader["createdByUserID"]);
                                driverID = H.Int(reader["driverID"]);
                                licenseClassID = H.Byte(reader["licenseClassID"]);
                                issueDate = H.Date(reader["issueDate"]);
                                expirationDate = H.Date(reader["expirationDate"]);

                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding License by Appliaction ID");
            }

            return isFound;
        }
        static public bool Find(int licenseID, ref int applicationID, ref int driverID,
            ref byte licenseClassID, ref DateTime issueDate, ref DateTime expirationDate,
            ref string notes, ref decimal paidFees, ref bool isActive, ref byte issueReason,
            ref int createdByUserID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from Licenses 
                                    where LicenseID = @licenseID;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@licenseID", licenseID);
                        Con.Open();

                        using (SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                notes = H.Str(reader["notes"]);
                                isActive = H.Bool(reader["isActive"]);
                                paidFees = H.Dec(reader["paidFees"]);
                                issueReason = H.Byte(reader["issueReason"]);
                                createdByUserID = H.Int(reader["createdByUserID"]);
                                applicationID = H.Int(reader["applicationID"]);
                                driverID = H.Int(reader["driverID"]);
                                licenseClassID = H.Byte(reader["licenseClassID"]);
                                issueDate = H.Date(reader["issueDate"]);
                                expirationDate = H.Date(reader["expirationDate"]);

                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding License By ID");
            }

            return isFound;
        }
        static public int Add(int applicationID, int driverID, byte licenseClassID,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees,
            bool isActive, byte issueReason, int createdByUserID)
        {
            int licenseID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"insert into Licenses values (                   
                        @ApplicationID, @DriverID , @LicenseClassID, @IssueDate,
                        @ExpirationDate,@Notes, @PaidFees, @IsActive, @IssueReason, 
                        @CreatedByUserID )  select @@Identity;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();

                        Cmd.Parameters.AddWithValue("@notes", notes);
                        Cmd.Parameters.AddWithValue("@isActive", isActive);
                        Cmd.Parameters.AddWithValue("@paidFees", paidFees);
                        Cmd.Parameters.AddWithValue("@issueReason", issueReason);
                        Cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);
                        Cmd.Parameters.AddWithValue("@applicationID", applicationID);
                        Cmd.Parameters.AddWithValue("@driverID", driverID);
                        Cmd.Parameters.AddWithValue("@licenseClassID", licenseClassID);
                        Cmd.Parameters.AddWithValue("@issueDate", issueDate);
                        Cmd.Parameters.AddWithValue("@expirationDate", expirationDate);

                        licenseID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding License");
            }

            return licenseID;
        }
    }
}
