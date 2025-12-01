using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsValidate;


namespace DriverLicence.fTest.fTestTypes
{
    public partial class frmAddEditTestType : Form
    {
        enum enMode { AddNew = 0, Update}
        enMode _Mode;
        clsTestType _TestType;
        void _Reset()
        {
            lblTestTypeID.Text = "[N/A]";
            txtDescription.Text = "";
            txtFees.Text = "";
            txtTitle.Text = "";
        }
        void _LoadTestTypeInfo()
        {
            lblTestTypeID.Text = _TestType.Type.ToString();
            txtDescription.Text = _TestType.Description;
            txtFees.Text = _TestType.Fees.ToString();
            txtTitle.Text = _TestType.Name;
        }
        public frmAddEditTestType()
        {
            InitializeComponent();
            _Mode =enMode.AddNew;
            _TestType = new clsTestType();
        }
        public frmAddEditTestType(enTestType testType)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _TestType = clsTestType.Find(testType);
        }
        private void frmAddEditTestType_Load(object sender, EventArgs e)
        {
            switch (_Mode)
            {
                case enMode.Update:
                    if(_TestType == null)
                    {
                        MessageBox.Show("This test type is not Found");
                        Close();
                        return;
                    }
                    _LoadTestTypeInfo();

                    break;

                default:
                    _Reset();
                    break;
            }
        }
        private void txt_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = !ValidateEmptyText(sender, epTestType);
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some Field Are Not Valid");
                return;
            }

            _TestType.Name = txtTitle.Text;
            _TestType.Fees = Convert.ToDecimal(txtFees.Text);
            _TestType.Description = txtDescription.Text;

            if (_TestType.Save())
            {
                MessageBox.Show("Data Saved Succefully");
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Saved Data Failed");
                this.Close();
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                e.Handled = clsUtil.IsStringContain(txtFees.Text, '.') > 0;
            }
            else
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

    }
}
