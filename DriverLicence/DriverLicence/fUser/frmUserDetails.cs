using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence.fUser
{
    public partial class frmUserDetails : Form
    {
        public frmUserDetails(int id)
        {
            InitializeComponent();
            ctrUserCard1.LoadUserInfo(id);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
