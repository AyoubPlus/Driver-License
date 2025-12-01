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

namespace DriverLicence.fTest
{
    public partial class frmTestAppointmentList : Form
    {
        clsLDLApp _LDLApp;
        enTestType _TestType;
        void _LoadData()
        {
            dgvTestApointments.DataSource = _LDLApp.GetAllTestAppointment(_TestType);
            lbRecord.Text = dgvTestApointments.Rows.Count.ToString();
            ctrLDLAppCard1.LoadLDLAppInfo(_LDLApp.LDLAppID);
        }
        public frmTestAppointmentList(int lDLAppId, enTestType testTypeId)
        {
            InitializeComponent();
            _LDLApp = clsLDLApp.Find(lDLAppId);
            _TestType = testTypeId;   
        }
        private void frmTestAppointmentList_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
        private void btnAddLAppointment_Click(object sender, EventArgs e)
        {
            if(_LDLApp.DoesPaassedTestType(_TestType))
            {
                MessageBox.Show("You Already Past This Test");
                return;
            }
            else if(_LDLApp.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("there Alraedy An Active Appointment");
                return;
            }
            Form frm = new frmScheduleTest(_LDLApp.LDLAppID, _TestType);
            frm.ShowDialog();
            _LoadData();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int testAppointmentId = Convert.ToInt32(dgvTestApointments.CurrentRow.
                Cells[0].Value);

            if(clsTestAppointment.IsAppointmentLocked(testAppointmentId))
            {
                MessageBox.Show("You Can Not Edit Because You Already Take This Test");
                return;
            }

            Form frm = new frmScheduleTest(_LDLApp.LDLAppID, _TestType, testAppointmentId);
            frm.ShowDialog();
            _LoadData();

        }
        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int testAppointmentId = Convert.ToInt32(dgvTestApointments.CurrentRow.
                Cells[0].Value);

            if(clsTestAppointment.IsAppointmentLocked(testAppointmentId))
            {
                MessageBox.Show("You Already Take This Test");
                return;
            }
            Form frm = new frmTakeTest(testAppointmentId);
            frm.ShowDialog();
            _LoadData();
        }
    }
}
