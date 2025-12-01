using LicenseData;
using System.Data;
using System;

namespace LicenseBusiness
{
    public class clsPerson
    {
        static public string GetImagePath(int personId)
        {
            return clsPersonData.GetImagePath(personId);
        }
        static public DataTable GetAllPersons()
        {
            return clsPersonData.GetAllPersons();
        }
        static public clsPerson Find(int personId)
        {
            string nationalNo = "", firstName = "", lastName = "", phone = "", email = "", 
                imagePath = "", address = "";
            int countryID = 0; 
            DateTime dateOfBirth = DateTime.Now;
            byte gender = 1;

            if(clsPersonData.Find(personId,ref nationalNo, ref firstName, ref lastName, ref dateOfBirth,
                ref gender, ref address, ref phone, ref email, ref countryID, ref imagePath))
            {
                return new clsPerson(personId, nationalNo, firstName, lastName, dateOfBirth,
                    countryID, phone, email, imagePath, (enGender)gender, address);
            }
            else
            {
                return null;
            }
        }
        static public clsPerson Find(string nationalNo)
        {
            string firstName = "", lastName = "", phone = "", email = "", imagePath = "",
                address = "";
            int personId = 0, countryID = 0; 
            DateTime dateOfBirth = DateTime.Now;
            byte gender = 1;

            if (clsPersonData.Find(ref personId, nationalNo, ref firstName, ref lastName, 
                ref dateOfBirth, ref gender, ref address, ref phone, ref email, ref countryID, 
                ref imagePath))
            {
                return new clsPerson(personId, nationalNo, firstName, lastName, dateOfBirth, 
                    countryID, phone, email, imagePath, (enGender)gender, address);
            }
            else
            {
                return null;
            }
        }
        static public bool IsNationalNoExist(string nationalNo)
        {
            return clsPersonData.IsNationalNoExist(nationalNo);
        }
        bool _Add()
        {
            PersonId = clsPersonData.Add(NationalNo, FirstName, LastName, DateOfBirth, (byte)Gender, 
                Address, Phone, Email, CountryID, ImagePath);
            return PersonId != -1;
        }
        public bool _Update()
        {
            return clsPersonData.Update(PersonId, NationalNo, FirstName,LastName, DateOfBirth,
                (byte)Gender, Address, Phone, Email, CountryID,
                ImagePath);
        }
        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if(_Add())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _Update();
            }

            return false;
        }
        static public bool Delete(int personId)
        {
            return clsPersonData.Delete(personId);
        }
        static public int GetPersonID(string NotionalNo)
        {
            return clsPersonData.GetPersonId(NotionalNo);
        }
        public clsPerson()
        {
            NationalNo = "";
            FirstName = "";
            LastName = "";
            Email = "";
            Phone = "";
            DateOfBirth = DateTime.Now;
            CountryID = 1;
            ImagePath = "";
            Gender = enGender.Male;
            Address = "";
            _Mode = enMode.AddNew;
        }
        clsPerson(int personID, string nationalNo, string firstName, string lastName,
            DateTime dateOfBirth, int countryID, string phone, string email, string imagePath,
            enGender gender, string address)
        {
            PersonId = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Email = email;
            DateOfBirth = dateOfBirth;
            CountryID = countryID;
            CountryInfo = clsCountry.Find(CountryID);
            ImagePath = imagePath;
            Gender = gender;
            Address = address;
            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update };
        enMode _Mode;
        public enum enGender { Female = 0, Male = 1 };
        public enGender Gender { get; set; }
        public string GenderName 
        { 
            get 
            {
                return (Gender == enGender.Male) ? "Male" : "Female";
            } 
        }
        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }
        public int PersonId { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int CountryID 
        { 
            get;
            set;
        }
        public clsCountry CountryInfo;
        public string Address { get; set; }
        public string ImagePath { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}
