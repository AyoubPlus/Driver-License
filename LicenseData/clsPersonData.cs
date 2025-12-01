using System;
using System.Data.SqlClient;
using System.Data;
using H = LicenseData.clsHandler;
using U = LicenseData.clsUtil;
using D = LicenseData.clsDataSettings;

namespace LicenseData
{
    public class clsPersonData
    {
        static public string GetImagePath(int personId)
        {
            string imagePath = "";
            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select imagePath  from persons  
                                    where personId = @personId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@personId", personId);
                        Con.Open();
                        imagePath = H.Str(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get ImagePath By Person Id");
            }
            return imagePath;
        }
        static public int GetPersonId(string NationalNo)
        {
            int personId = 0;
            try
            {
                using(SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = @"select personId  from persons  
                                    where NationalNo = @NationalNo";

                    using(SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
                        Con.Open();
                        personId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Get Person ID By National No");
            }
            return personId;
        }
        static public bool Find(int personId, ref string nationalNo, ref string firstName,
            ref string lastName, ref DateTime dateOfBirth, ref byte gender, ref string address,
            ref string phone, ref string email, ref int countryID, ref string imagePath)
        {
            bool IsExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "select * from Persons where personId = @personId;";
                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@personId", personId);
                        Con.Open();
                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                nationalNo = H.Str(Reader["NationalNo"]);
                                firstName = H.Str(Reader["FirstName"]);
                                lastName = H.Str(Reader["LastName"]);
                                dateOfBirth = H.Date(Reader["DateOfBirth"]);
                                countryID = H.Int(Reader["CountryID"]);
                                email = H.Str(Reader["Email"]);
                                phone = H.Str(Reader["Phone"]);
                                imagePath = H.Str(Reader["ImagePath"]);
                                gender = H.Byte(Reader["Gender"]);
                                address = H.Str(Reader["Address"]);
                                IsExist = true;
                            }
                        }
                    }
                }
            }
            catch(Exception ex) 
            {
                U.ThrowException(ex, "Finding Person By ID");
            }

            return IsExist;
        }
        static public bool Find(ref int personId, string nationalNo, ref string firstName,
            ref string lastName, ref DateTime dateOfBirth, ref byte gender, ref string address,
            ref string phone, ref string email, ref int countryID, ref string imagePath)
        {
            bool IsExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "select * from Persons where nationalNo = @nationalNo;";
                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@nationalNo", nationalNo);
                        Con.Open();
                        using (SqlDataReader Reader = Cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                personId = H.Int(Reader["personId"]);
                                firstName = H.Str(Reader["FirstName"]);
                                lastName = H.Str(Reader["LastName"]);
                                dateOfBirth = H.Date(Reader["DateOfBirth"]);
                                countryID = H.Int(Reader["CountryID"]);
                                email = H.Str(Reader["Email"]);
                                phone = H.Str(Reader["Phone"]);
                                imagePath = H.Str(Reader["ImagePath"]);
                                gender = H.Byte(Reader["Gender"]);
                                address = H.Str(Reader["Address"]);
                                IsExist = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Finding Person By ID");
            }

            return IsExist;
        }
        static public int Add(string nationalNo, string firstName, string lastName, 
            DateTime dateOfBirth, byte gender, string address, string phone, string email, 
            int countryID, string imagePath)
        {

            int personId = -1;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"insert into Persons values ( @NationalNo, @FirstName,  @LastName,
                     @DateOfBirth, @Gender, @Address, @Phone, @Email,
                     @CountryID, @ImagePath ) select @@IDENTITY;";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@NationalNo", nationalNo);
                        Cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                        Cmd.Parameters.AddWithValue("@Gender", gender);
                        Cmd.Parameters.AddWithValue("@CountryID", countryID);
                        H.Str(Cmd, "@FirstName", firstName);
                        H.Str(Cmd, "@LastName", lastName);
                        H.Str(Cmd, "@Phone", phone);
                        H.Str(Cmd, "@Email", email);
                        H.Str(Cmd, "@ImagePath", imagePath);
                        H.Str(Cmd, "@Address", address);

                        Con.Open();
                        personId = H.Int(Cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Adding Person");
            }

            return personId;
        }
        static public bool Update(int personId, string nationalNo, string firstName, string lastName,
            DateTime dateOfBirth, byte gender, string address, string phone, string email, 
            int countryID, string imagePath)
        {
            bool IsUpdated = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"Update Persons set nationalNo = @nationalNo, firstName = @firstName,
                      lastName = @lastName, dateOfBirth = @dateOfBirth, gender = @gender,
                      address = @address, phone = @phone, email = @email, countryID = @countryID, 
                      imagePath = @imagePath Where personId = @personId";
                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@personId", personId);
                        Cmd.Parameters.AddWithValue("@NationalNo", nationalNo);
                        Cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                        Cmd.Parameters.AddWithValue("@Gender", gender);
                        Cmd.Parameters.AddWithValue("@countryID", countryID);
                        H.Str(Cmd, "@FirstName", firstName);
                        H.Str(Cmd, "@LastName", lastName);
                        H.Str(Cmd, "@Phone", phone);
                        H.Str(Cmd, "@Email", email);
                        H.Str(Cmd, "@ImagePath", imagePath);
                        H.Str(Cmd, "@Address", address);

                        Con.Open();

                        IsUpdated = Cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch(Exception ex)
            {
                U.ThrowException(ex, "Updating Person");
            }

            return IsUpdated;
        }
        static public bool IsNationalNoExist(string NationalNo)
        {
            bool IsExist = false;

            try
            {
                using (SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "select find = 1 from Persons where NationalNo = @NationalNo;";
                    using(SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
                        Con.Open();
                        IsExist = (Cmd.ExecuteScalar() != null);
                    }
                }
            }
            catch(Exception ex)
            {
                U.ThrowException(ex, "Verifing if National No Exist");
            }
            return IsExist;
        }
        static public bool Delete(int personId)
        {
            bool IsDeleted = false;
            try
            {
                using(SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query = "delete from Persons where personId = @personId;";
                    using(SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Cmd.Parameters.AddWithValue("@personId", personId);
                        Con.Open();
                        IsDeleted = (Cmd.ExecuteNonQuery() > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                U.ThrowException(ex, "Deleting Person");
            }

            return IsDeleted;
        }
        static public DataTable GetAllPersons()
        {
            DataTable dt = new DataTable();

            try
            {
                using(SqlConnection Con = new SqlConnection(D.ConStr))
                {
                    string Query =
                        @"select Persons.personId as [Person Id],
                        Persons.NationalNo as [National No], 
                        Persons.FirstName as [First Name], Persons.LastName as [Last Name], 
                        case 
                        when Persons.Gender = 1 then 'Male' 
                        when Persons.Gender = 0 then 'Female'
                        end as Gender,
                        Persons.DateOfBirth as [Date Of Birth], Persons.Phone, Persons.Email,
                        Nationality = Countries.countryName  
                        from Persons inner join Countries 
                        on Countries.CountryId = Persons.CountryId";

                    using (SqlCommand Cmd = new SqlCommand(Query, Con))
                    {
                        Con.Open();
                        using(SqlDataReader reader = Cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                U.ThrowException(ex, "Get All Persons");
            }

            return dt;
        }
    }
}
