using Driver_License.fGlobal;
using DriverLicence.Properties;
using LicenseBusiness;
using System;
using System.IO;
using System.Windows.Forms;

namespace DriverLicence.fPerson.fControl
{
    public partial class ctrPersonCard : UserControl
    {
        clsPerson _Person;
        public clsPerson Person
        {
            get
            {
                return _Person;
            }
        }
        public int ID
        {
            get
            {
                return _Person?.PersonId ?? -1;
            }
        }
        void _SetPerson()
        {
            llEditPersonInfo.Enabled = true;
            lbPersonID.Text = _Person.PersonId.ToString();
            lbNationalNo.Text = _Person.NationalNo;
            lbFullName.Text = _Person.FullName;
            lbEmail.Text = _Person.Email;
            lbPhone.Text = _Person.Phone;
            lbAddress.Text = _Person.Address;
            lbDateOfBirth.Text = _Person.DateOfBirth.ToString();
            lbGender.Text = (_Person.Gender == clsPerson.enGender.Male) ? "Male" : "Female";

            if (_Person.CountryInfo != null)
                lbCountry.Text = _Person.CountryInfo.CountryName;

            if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                picPerson.ImageLocation = _Person.ImagePath;
            }
            else
            {
                picPerson.Image = (_Person.Gender == clsPerson.enGender.Male) ?
                    Properties.Resources.Male_512 : Properties.Resources.Female_512;
            }

        }
        public void _Reset()
        {
            llEditPersonInfo.Enabled = false;
            lbPersonID.Text = "[????]";
            lbNationalNo.Text = "[????]";
            lbFullName.Text = "[????]";
            lbGender.Text = "[????]";
            lbEmail.Text = "[????]";
            lbPhone.Text = "[????]";
            lbDateOfBirth.Text = "[????]";
            lbCountry.Text = "[????]";
            lbAddress.Text = "[????]";
            picPerson.Image = Resources.Male_512;

        }
        public bool LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);
            if (_Person == null)
            {
                _Reset();
                return false;
            }

            _SetPerson();

            return true;
        }
        public bool LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                _Reset();
                return false;
            }

            _SetPerson();

            return true;
        }
        public ctrPersonCard()
        {
            InitializeComponent();
        }
        private void llEditPersonInfo_LinkClicked(object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmAddEditPerson(ID);
            frm.ShowDialog();
            LoadPersonInfo(ID);
        }
    }
}
