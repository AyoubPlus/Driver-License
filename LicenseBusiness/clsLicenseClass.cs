using System.Collections.Generic;
using D = LicenseData.clsLicenseClassData;

namespace LicenseBusiness
{
    public enum enLicenseClass
    { 
        Class1 = 1, 
        Class2, 
        Class3, 
        Class4, 
        Class5, 
        Class6, 
        Class7 
    }
    public class clsLicenseClass
    {
        static public List<string> GetAllNames()
        {
            return D.GetNames();
        }
        static public string GetName(enLicenseClass classType)
        {
            return D.GetName((byte)classType);
        }
        static public int ValidityLength(enLicenseClass classType)
        {
            return D.GetDefaultValidityLength((byte)classType);
        }
        static public clsLicenseClass Find(enLicenseClass classType)
        {
            byte licenseClassId = (byte)classType;
            string name = "", description = "";
            decimal fees = 0m;
            byte minAllowedAge = 0, defaultValidityLength = 0;

            if (D.Find(licenseClassId, ref name, ref description, ref minAllowedAge,
                ref defaultValidityLength, ref fees))
            {
                return new clsLicenseClass(classType, name, description,
                    minAllowedAge, defaultValidityLength, fees);
            }
            else
            {
                return null;
            }
        }
        public clsLicenseClass()
        {
            ClassType = 0;
            Name = "";
            Description = "";
            MinAllowedAge = 0;
            DefaultValidityLength = 0;
            Fees = 0m;

            _Mode = enMode.AddNew;
        }
        clsLicenseClass(enLicenseClass classType, string name, string description,
            byte minAllowedAge, byte defaultValidityLength, decimal fees)
        {
            ClassType = classType;
            Name = name;
            Description = description;
            MinAllowedAge = minAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            Fees = fees;

            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update }
        enMode _Mode;
        public enLicenseClass ClassType { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte MinAllowedAge { get; set; }
        public byte DefaultValidityLength { get; set; }
        public decimal Fees { get; set; }
    }
}
