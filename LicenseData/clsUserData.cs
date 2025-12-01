using System;
using System.Data;
using System.Data.SqlClient;
using D = LicenseData.clsDataSettings;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;

namespace LicenseData
{
    public class clsUserData
    {
        static public string GetUsername(int userId)
        {
            SqlConnection Con = new SqlConnection(clsDataSettings.ConStr);
            string Query = "select Username from Users where userId = @userId;";
            SqlCommand Cmd = new SqlCommand(Query, Con);
            Cmd.Parameters.AddWithValue("@userId", userId);
            string Username = "";
            try
            {
                Con.Open();
                Username = Cmd.ExecuteScalar().ToString();
            }
            catch { }
            finally
            {
                Con.Close();
            }
            return Username;
        }
        static public bool Find(ref int userId, ref int personID, string username,
            string password, ref bool isActive)
        {
            bool IsExist = false;

            try
            {
                using(SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = 
                        @"select * from Users where userName = @userName and password = 
                        @password;";
                    using(SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@userName", username);
                        Cmd.Parameters.AddWithValue("@password", password);
                        Con.Open();
                        using(SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                userId = H.Int(Reader["userId"]);
                                personID = H.Int(Reader["personID"]);
                                isActive = H.Bool(Reader["isActive"]);

                                IsExist = true;
                            }
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                U.ThrowException(ex, "Finding User by Username and Password");
            }

            return IsExist;
        }
        static public bool Find(int userId, ref int personID, ref string username,
            ref string password, ref bool isActive)
        {
            bool IsExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from Users where userId = @userId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@userId", userId);
                        Con.Open();
                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                password = H.Str(Reader["password"]);
                                username = H.Str(Reader["username"]);
                                personID = H.Int(Reader["personID"]);
                                isActive = H.Bool(Reader["isActive"]);

                                IsExist = true;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding User by UserId");
            }

            return IsExist;
        }
        static public bool Find(ref int userId, ref int personID, string username, 
            ref string password, ref bool isActive)
        {
            bool IsExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select * from Users where username = @username;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@username", username);
                        Con.Open();
                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                password = H.Str(Reader["password"]);
                                userId = H.Int(Reader["userId"]);
                                personID = H.Int(Reader["personID"]);
                                isActive = H.Bool(Reader["isActive"]);

                                IsExist = true;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding User by UserId");
            }

            return IsExist;
        }
        static public bool IsUsernameExist(string Username)
        {
            SqlConnection Con = new SqlConnection(clsDataSettings.ConStr);
            string Query = "select find = 1 from Users where Username = @Username;";
            SqlCommand Cmd = new SqlCommand(Query, Con);
            Cmd.Parameters.AddWithValue("@Username", Username);
            bool IsExist = false;
            try
            {
                Con.Open();
                SqlDataReader Reader = Cmd.ExecuteReader();
                if (Reader.HasRows)
                {
                    IsExist = true;
                }
            }
            catch { }
            finally
            {
                Con.Close();
            }
            return IsExist;
        }
        static public bool IsUsernameAndPasswordExist(string Username, string Password)
        {
            SqlConnection Con = new SqlConnection(clsDataSettings.ConStr);
            string Query = "select find = 1 from Users where Username = @Username and Password = @Password;";
            SqlCommand Cmd = new SqlCommand(Query, Con);
            Cmd.Parameters.AddWithValue("@Username", Username);
            Cmd.Parameters.AddWithValue("@Password", Password);
            bool IsExist = false;
            try
            {
                Con.Open();
                SqlDataReader Reader = Cmd.ExecuteReader();
                if (Reader.HasRows)
                {
                    IsExist = true;
                }
            }
            catch { }
            finally
            {
                Con.Close();
            }
            return IsExist;
        }
        static public int Add(string username, string password, bool isActive, int personID)
        {
            int userId = -1;

            try
            {
                using(SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"insert into Users values
                                    (@personID, @username, @password, @isActive)
                                    select @@IDENTITY;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@isActive", isActive);
                        Cmd.Parameters.AddWithValue("@personID", personID);
                        H.Str(Cmd, "@username", username);
                        H.Str(Cmd, "@password", password);

                        Con.Open();
                        userId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            } 
            catch(Exception ex)
            {
                U.ThrowException(ex, "Adding User");
            }

            return userId;
        }
        static public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select users.userId as [User ID],
                        Persons.FirstName + ' ' + Persons.LastName as [Full Name],
                        users.UserName,
                        case 
                        when Users.IsActive = 1 then 'Yes'
                        when Users.IsActive = 0 then 'No'
                        end as [Is Active]
                        from Users inner join Persons
                        on Users.PersonID = Persons.personId;";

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
                U.ThrowException(ex, "Get All Users");
            }

            return dt;
        }
        static public bool Delete(int userId)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "delete from Users where userId = @userId;";
                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@userId", userId);
                        Con.Open();
                        IsDeleted = (Cmd.ExecuteNonQuery() > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Deleting User");
            }

            return IsDeleted;
        }
        static public bool Update(int userId, int personID, string username, string password,
            bool isActive)
        {
            bool isUpdated = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"Update Users set username = @username,
                                    password = @password, isActive = @isActive,
                                    personID = @personID  where userId = @userId;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {

                        Cmd.Parameters.AddWithValue("@userId", userId);
                        Cmd.Parameters.AddWithValue("@personID", personID);
                        Cmd.Parameters.AddWithValue("@isActive", isActive);
                        H.Str(Cmd, "@username", username);
                        H.Str(Cmd, "@password", password);

                        Con.Open();

                        isUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Updating User");
            }

            return isUpdated;
        }
    }
}
