using System.Data;
using LicenseData;

namespace LicenseBusiness
{
    public class clsUser
    { 
        static public string GetUsername(int userId)
        {
            return clsUserData.GetUsername(userId);
        }
        static public clsUser Find(string username, string password)
        {
            int personID = 0, userID = 0;
            bool isActive = false;

            if (clsUserData.Find(ref userID,ref personID,username, password,ref isActive))
            {
                return new clsUser(userID, username, password, isActive, personID);
            }
            else
            {
                return null;
            }

        }
        static public clsUser Find(string username)
        {
            int personID = 0, userID = 0;
            bool isActive = false;
            string password = "";

            if (clsUserData.Find(ref userID, ref personID, username, ref password, ref isActive))
            {
                return new clsUser(userID, username, password, isActive, personID);
            }
            else
            {
                return null;
            }

        }
        static public clsUser Find(int userId)
        {
            int personID = 0;
            bool isActive = false;
            string password = "", username = "";

            if (clsUserData.Find(userId, ref personID, ref username, ref password, ref isActive))
            {
                return new clsUser(userId, username, password, isActive, personID);
            }
            else
            {
                return null;
            }

        }
        static public DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
        static public bool IsUsernameExist(string username)
        {
            return clsUserData.IsUsernameExist(username);
        }
        public bool IsPasswordCorrect(string password)
        {
            return clsUserData.IsUsernameAndPasswordExist(Username, password);
        }
        bool _Add()
        {
            UserId =  clsUserData.Add(Username, Password, IsActive, PersonID);

            return UserId != -1;
        }
        bool _Update()
        {
            return clsUserData.Update(UserId, PersonID, Username, Password, IsActive);
        }
        public bool Save()
        {
            if(_Mode == enMode.AddNew)
            {
                if(_Add())
                {
                    _Mode = enMode.Update;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return _Update();
            }
        }
        static public bool Delete(int userId)
        {
            return clsUserData.Delete(userId);
        }
        public bool ChangePassword(string newPassword)
        {
            string oldPassword = Password;
            if(_Update())
            {
                return true;
            }
            else
            {
                Password = oldPassword;
                return false;
            }
        }
        public clsUser()
        {
            PersonID = -1;
            UserId = -1;
            Username = "";
            Password = "";
            IsActive = false;
            _Mode = enMode.AddNew;
        }
        public clsUser(int userID, string userName, string password, bool isActive, int personID)
        {
            UserId = userID;
            PersonID = personID;
            PersonInfo = clsPerson.Find(PersonID);
            Username = userName;
            Password = password;
            IsActive = isActive;
            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update };
        enMode _Mode;
        public int PersonID { get; set; }
        public clsPerson PersonInfo;
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
    }
}
