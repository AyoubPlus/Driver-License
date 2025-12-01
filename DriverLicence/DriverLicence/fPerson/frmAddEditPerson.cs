using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.IO;
using System.Windows.Forms;

namespace DriverLicence.fPerson
{
    public partial class frmAddEditPerson : Form
    {
        public event Predicate<int> OnPersonSaved;
        enum enMode { AddNew = 0, Update = 1 }
        enMode _Mode;
        clsPerson _Person;
        void _TestPerson()
        {
            lbID.Text = "[N/A]";
            txtNationalNo.Text = "FD345728";
            txtFirstName.Text = "Mohammed";
            txtLastName.Text = "Abu_Hahoud";
            rbMale.Checked = true;
            cbCountry.SelectedIndex = 44;
            txtPhone.Text = "1254354";
            txtEmail.Text = "Abu_Hahoud@Gmail.com";
            txtAddress.Text = "Gordan,Aman,Street 1";
        }
        void _Reset()
        {
            lbID.Text = "[N/A]";
            txtNationalNo.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            rbMale.Checked = true;
            cbCountry.SelectedIndex = 44;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
        }
        void _LoadPersonData()
        {
            txtNationalNo.Text = _Person.NationalNo;
            txtFirstName.Text = _Person.FirstName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            txtPhone.Text = _Person.Phone;
            txtAddress.Text = _Person.Address;
            dtpBirthDate.Value = _Person.DateOfBirth;
            lbID.Text = _Person.PersonId.ToString();

            if (_Person.Gender == clsPerson.enGender.Male)
            {
                rbMale.Checked = true;
            }
            else
            {
                rbFemale.Checked = true;
            }

            if (_Person.CountryID > 0 && _Person.CountryID < cbCountry.Items.Count)
            {
                cbCountry.SelectedIndex = _Person.CountryID - 1;
            }
            if (_Person.ImagePath != "")
            {
                try
                {
                    picPerson.ImageLocation = _Person.ImagePath;
                    llAddImage.Text = "Change Image";
                }
                catch (Exception ex)
                {
                    clsUtil.ThrowException(ex, "Loading Image");
                }
            }
            else
            {
                llRemoveImage.Visible = false;
            }
        }
        bool _HandleImage()
        {
            string SourceFile = picPerson.ImageLocation;

            if (SourceFile == _Person.ImagePath)
            {
                return true;
            }

            if (File.Exists(_Person.ImagePath))
            {
                File.Delete(_Person.ImagePath);
            }

            if (SourceFile != null)
            {

                if (clsUtil.CopyImageToProjectImagesFolder(ref SourceFile))
                {
                    _Person.ImagePath = SourceFile;
                    return true;
                }
                else
                {
                    MessageBox.Show("The Image Is Not Copied");
                    return false;
                }
            }
            else
            {
                _Person.ImagePath = "";
            }
            return true;
        }
        public frmAddEditPerson()
        {
            InitializeComponent();
            _Person = new clsPerson();
        }
        public frmAddEditPerson(int id)
        {
            InitializeComponent();
            _Person = clsPerson.Find(id);
            _Mode = enMode.Update;
        }
        public frmAddEditPerson(string nationalNo)
        {
            InitializeComponent();
            _Person = clsPerson.Find(nationalNo);
            _Mode = enMode.Update;
        }
        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            cbCountry.DataSource = clsCountry.GetAllCountriesNames();
            dtpBirthDate.MaxDate = DateTime.Now.AddYears(-18);

            if (_Mode == enMode.AddNew)
            {
                rbMale.Checked = true;
                lbTitle.Text = "Add Person";
                _Reset();
            }
            else
            {
                if (_Person == null)
                {
                    MessageBox.Show($"This Person Is Not Found");
                    this.Close();
                    return;
                }

                lbTitle.Text = "Edit Person";
                _LoadPersonData();

            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Filed Are Not Valid");
                return;
            }

            _Person.NationalNo = txtNationalNo.Text;
            _Person.Email = txtEmail.Text;
            _Person.Gender = (rbMale.Checked) ? clsPerson.enGender.Male :
                clsPerson.enGender.Female;
            _Person.FirstName = txtFirstName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.Address = txtAddress.Text;
            _Person.CountryID = cbCountry.SelectedIndex + 1;
            _Person.DateOfBirth = dtpBirthDate.Value;
            _Person.Phone = txtPhone.Text;

            if (!_HandleImage())
            {
                return;
            }


            if (_Person.Save())
            {
                MessageBox.Show("Data Saved Suucessfully");
                lbTitle.Text = "Edit Person";
                lbID.Text = _Person.PersonId.ToString();
                _Mode = enMode.Update;
                OnPersonSaved?.Invoke(_Person.PersonId);
            }
            else
            {
                MessageBox.Show("Save Data Failed");
            }
        }
        private void llAddImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "Select an image";
            ofd.Filter = "Image Files (*.jpg; *.png)|*.jpg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picPerson.ImageLocation = ofd.FileName;
                llAddImage.Text = "Change Image";
                llRemoveImage.Visible = true;
            }
        }
        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            llAddImage.Text = "Add Image";
            picPerson.ImageLocation = null;
            llRemoveImage.Visible = false;
            rbMale_CheckedChanged(null, null);
        }
        private void txt_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = !clsValidate.ValidateEmptyText(sender, epPerson);
        }
        private void txtEmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!clsValidate.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                epPerson.SetError(txtEmail, "This Format Is Not Valid");
            }
            else
            {
                e.Cancel = false;
                epPerson.SetError(txtEmail, "");
            }
        }
        private void txtNationalNo_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_Mode == enMode.Update && txtNationalNo.Text == _Person.NationalNo)
            {
                e.Cancel = false;
                epPerson.SetError(txtNationalNo, "");
                return;
            }

            if (clsPerson.IsNationalNoExist(txtNationalNo.Text))
            {
                e.Cancel = true;
                epPerson.SetError(txtNationalNo, "This National No Is Already Exist");
            }
            else
            {
                e.Cancel = !clsValidate.ValidateEmptyText(sender, epPerson);
            }
        }
        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (picPerson.ImageLocation != null)
            {
                return;
            }

            if (rbMale.Checked)
            {
                picPerson.Image = Properties.Resources.Male_512;
            }
            else
            {
                picPerson.Image = Properties.Resources.Female_512;
            }
        }
    }
}
