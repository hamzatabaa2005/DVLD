using Business_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmTestAppointment : Form
    {
     

        int _LocalID = -1;
        int _TestType = -1;
        int _RowCount = -1;
        bool _IsLoocked = true;
        bool _IsPassed = false;
        public frmTestAppointment(int LocalID,int TestType)
        {
            InitializeComponent();
            _LocalID = LocalID;
            _TestType = TestType;
        }

     
       private void _LoadData()
        {

            ucShowApplicationInfo1.ApplicationInfo(_LocalID);
            dgvTestAppointment.DataSource = clsTestAppointment.GetAppointment(_TestType,_LocalID);
            foreach (DataGridViewRow row in dgvTestAppointment.Rows)
            {
                _IsLoocked = true;
               if(!Convert.ToBoolean(row.Cells["IsLocked"].Value))
                {
                    _IsLoocked = false;
                    break;
                }

            }
            _RowCount = dgvTestAppointment.DisplayedRowCount(false);
            

           
            lblRecord.Text = "Record # " + _RowCount;

            if(_TestType==1)
            {
                pictureBox1.Image = Properties.Resources.eye__1_;
                label1.Text = "Vission test appoitment";
              _IsPassed=  (ucShowApplicationInfo1.TestPassed==1)? true : false;
            }
            else if (_TestType==2)
            {
                pictureBox1.Image = Properties.Resources.creative_writing;
                label1.Text = "Written test appoitment";
                _IsPassed = (ucShowApplicationInfo1.TestPassed == 2) ? true : false;
            }
            else if (_TestType==3)
            {
                pictureBox1.Image = Properties.Resources.motorway__1_;
                label1.Text = "Practical test appoitment";
                _IsPassed = (ucShowApplicationInfo1.TestPassed == 3) ? true : false;
               
            }



        }
        private void frmVisionTestAppointment_Load(object sender, EventArgs e)
        {
        _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTestAppointment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            if (!_IsLoocked)
            {
                MessageBox.Show("You already have an appointment ", "have  appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (_IsPassed)
            {
                MessageBox.Show("person already passed the test", "Test passed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                frmScheduleTest frm = new frmScheduleTest(_LocalID, _TestType, (_RowCount == 0) ? 0 : _RowCount, -1); // add the appointmenttest id form here
                frm.ShowDialog();
                _LoadData();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnAddAppointment_MouseUp(object sender, MouseEventArgs e)
        {
         
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void editTestAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScheduleTest frm = new frmScheduleTest(_LocalID, _TestType, (_RowCount == 0) ? 0 : _RowCount , Convert.ToInt32(dgvTestAppointment.CurrentRow.Cells[0].Value)); // add the appointmenttest id form here
            frm.ShowDialog();
            _LoadData();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTest frm = new frmTakeTest(_LocalID, (_RowCount == 0) ? 0 : _RowCount -1  ,_TestType);
            frm.ShowDialog();
            _LoadData();
        }
    }
}
