using System.Data;
using D = LicenseData.clsTestTypeData;

namespace LicenseBusiness
{
    public class clsTestType
    {
        public static DataTable GetAll()
        {
            return D.GetAll();
        }
        public static decimal GetFees(enTestType type)
        {
            return D.GetFees((byte)type);
        }
        bool _Add()
        {
            Type = (enTestType)D.Add(Name, Description, Fees);

            return Type != 0;
        }
        bool _Update()
        {
            return D.Update((byte)Type, Name, Description, Fees);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_Add())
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
        public bool Delete(int type)
        {
            return D.Delete(type);
        }
        public static clsTestType Find(enTestType type)
        {
            string testTypeTitle = "", testTypeDescription = "";
            decimal testTypeFees = 0m;

            if (D.Find((byte)type, ref testTypeTitle, ref testTypeDescription,
                ref testTypeFees))
            {
                return new clsTestType(type, testTypeTitle, testTypeDescription,
                    testTypeFees);
            }
            else
            {
                return null;
            }
        }
        public clsTestType()
        {
            Type = 0;
            Name = "";
            Description = "";
            Fees = 0;

            _Mode = enMode.AddNew;
        }
        clsTestType(enTestType type, string name, string description,
            decimal fees)
        {
            Type = type;
            Name = name;
            Description = description;
            Fees = fees;

            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update }
        enMode _Mode;
        public enTestType Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Fees { get; set; }
    }
}