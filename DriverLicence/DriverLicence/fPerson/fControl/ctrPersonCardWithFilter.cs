using LicenseBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence.fPerson.fControl
{
    public partial class ctrPersonCardWithFilter : UserControl
    {
        public event Action<bool> OnPersonFind;
        public bool EnableFilter 
        { 
            set
            {
                gbFilter.Enabled = value;
            }
        }
        public clsPerson Person 
        {
            get
            {
                return ctrPersonCard1.Person;
            }
        }
        public int ID 
        { 
            get
            {
                return ctrPersonCard1.ID;
            }
        }
        public bool LoadPersonInfo(string nationalNo)
        {
            return ctrPersonCard1.LoadPersonInfo(nationalNo);
        }
        public bool LoadPersonInfo(int id)
        {
            return ctrPersonCard1.LoadPersonInfo(id);
        }
        public ctrPersonCardWithFilter()
        {
            InitializeComponent();
        }
        private void ctrPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFindBy.Items.AddRange(new[] { "Person ID", "National No" });
            cbFindBy.SelectedIndex = 0;
        }
        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.OnPersonSaved += LoadPersonInfo;
            frm.ShowDialog();

            OnPersonFind?.Invoke(ctrPersonCard1.Person != null);
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            if(txtFindBy.Text.Trim() == "")
            {
                return;
            }

            switch(cbFindBy.SelectedIndex)
            {
                case 0:
                    int id = Convert.ToInt32(txtFindBy.Text);
                    if(!LoadPersonInfo(id))
                    {
                        MessageBox.Show($"Person with id: {id} Is Not Found");
                    }
                    break;

                case 1:
                    string nationalNo = txtFindBy.Text.Trim();
                    if (!LoadPersonInfo(nationalNo))
                    {
                        MessageBox.Show($"Person with id: {nationalNo} Is Not Found");
                    }
                    break;
            }
            OnPersonFind?.Invoke(ctrPersonCard1.Person != null);
        }
        private void txtFindBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFindBy.SelectedIndex == 0)
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
    }
}
