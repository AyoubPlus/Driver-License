using System;
using System.Windows.Forms;

namespace DriverLicence.fPerson
{
    public partial class frmPersonDetails : Form
    {
        int _PersonID = -1;
        string _NationalNo = "";
        public frmPersonDetails(int personID)
        {
            InitializeComponent();
            _PersonID = personID;
        }
        public frmPersonDetails(string nationalNo)
        {
            InitializeComponent();
            _NationalNo = nationalNo;
        }
        private void frmPersonDetails_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                if (!ctrPersonCard1.LoadPersonInfo(_PersonID))
                {
                    MessageBox.Show($"Person With id {_PersonID} Is Not Found");
                }
            }
            else
            {
                if (!ctrPersonCard1.LoadPersonInfo(_NationalNo))
                {
                    MessageBox.Show($"Person With nationalNo {_NationalNo} Is Not Found");
                }
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
