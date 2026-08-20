using Business_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmScheduleTest : Form
    {
 
        int  _LocalID = -1;
        int  _TestType = -1;
        int _trail = -1;
        int _TestApplicationID = -1;

        clsTestAppointment _TestAppointment = null;

        

        enum enMode
        {
            Add = 1,
            Update = 2
        }
        enMode _mode = enMode.Add;
        public frmScheduleTest(int LocalID,int TestType,int trail,int TestApplicationID)
        {
            InitializeComponent();
            _LocalID = LocalID;
            _TestType = TestType;
            _trail = trail;
            if(TestApplicationID>0)
            {
                _TestApplicationID = TestApplicationID;
                 _mode = enMode.Update;
            }
            else
            {
                _mode = enMode.Add;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void _LoadData()
        {



            clsLocalDrivingLicenseApplications_View app = clsLocalDrivingLicenseApplications_View.Find(_LocalID);
            lblAppID.Text = app.ID.ToString();  
            lblPersonName.Text = app.FullName;
            clsTestType testType = clsTestType.Find(_TestType);
            lblClassName.Text = testType.Title;
            lblFees.Text = testType.Fees.ToString("F2");
            lblTrail.Text = _trail.ToString();
  
            if (_TestType == 1)
            {
                pictureBox1.Image= Properties.Resources.eye__1_;
                groupBox1.Text = "Vission test appoitment";
            }
            else if (_TestType == 2)
            {
                pictureBox1.Image = Properties.Resources.creative_writing;
                groupBox1.Text = "Written test appoitment";
            }
            else if (_TestType == 3)
            {
                pictureBox1.Image = Properties.Resources.motorway__1_;
                groupBox1.Text = "Practical test appoitment";
            }
            
         

            if (lblTrail.Text == "0")
            {
                groupBox2.Enabled = false;
                lblRFees.Text = "0";
                lblTotalFees.Text = testType.Fees.ToString("F2"); ;
                lblRAppID.Text = "N/A";
            }
            else
            {
               groupBox2.Enabled = true;
                lblRFees.Text = "5";
                lblTotalFees.Text = (testType.Fees+(5*_trail)).ToString();
                lblRAppID.Text = "N/A";
                   
            }
            if(_mode== enMode.Add)
            {
               _TestAppointment = new clsTestAppointment();
                return;
            }
            else
            {
                _TestAppointment = clsTestAppointment.Find(_TestApplicationID);
                dtp.Value = _TestAppointment.AppointmentDate;
                if (lblTrail.Text != "0")
                    lblRAppID.Text = _TestAppointment.TestAppointmentID.ToString();

                if (_TestAppointment.IsLocked)
                {
                    btnSave.Enabled = false;
                    dtp.Enabled = false;
                    lbl4.Visible = true;
                }

            } 

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
          _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            _TestAppointment.TestTypeID = _TestType;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalID;
            _TestAppointment.AppointmentDate = dtp.Value;
            _TestAppointment.PaidFees = Convert.ToSingle(lblTotalFees.Text);
            _TestAppointment.CreatedByUserID= clsGlobalSetting.User.UserID;
            _TestAppointment.IsLocked = false;
          
            if (_TestAppointment.Save())
            {
                
                MessageBox.Show("Saved Successfully");
                _TestApplicationID = _TestAppointment.TestAppointmentID;
                _mode = enMode.Update;
                _LoadData();
            
            }
            else
            {
                MessageBox.Show("Faild to Save");
            }
        }
    }
}
