using System;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsDriverData
    {
        static public int GetClass3DriverLicesneID(int driverID)
        {
            int licenseID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @" select LicenseID from Licenses 
                        where DriverID = @driverID and LicenseClassID = 3;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();

                        Cmd.Parameters.AddWithValue("@driverID", driverID);

                        licenseID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get Driver Class 3 Driver License");
            }

            return licenseID;
        }
        static public DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select * from Drivers_View;";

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
                U.ThrowException(ex, "Get All Drivers");
            }

            return dt;
        }
        static public int Add(int personID, int createdByUserID, DateTime createdDate)
        {
            int driverID = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"insert into Drivers  values(             
                        @personID, @createdByUserID, @createdDate ) select @@IDENTITY ";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();

                        Cmd.Parameters.AddWithValue("@personID", personID);
                        Cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);
                        Cmd.Parameters.AddWithValue("@createdDate", createdDate);

                        driverID = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding Driver");
            }

            return driverID;
        }
        static public bool Find(int driverID, ref int personID, ref int createdByUserID, 
            ref DateTime createdDate)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select * from Drivers where  driverID = @driverID";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();

                        Cmd.Parameters.AddWithValue("@driverID", driverID);

                        using (SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                personID = H.Int(reader["personID"]);
                                createdByUserID = H.Int(reader["createdByUserID"]);
                                createdDate = H.Date(reader["createdDate"]);

                                isFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Driver");
            }

            return isFound;
        }
    }
}
