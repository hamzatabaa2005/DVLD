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
    public partial class frmTakeTest : Form
    {

        clsTests _Test = new clsTests();
        clsTestAppointment_View _TestAppointment = null;
        int _LocalID = -1;
        int _Trail = -1;
        int _TestType = -1;


    


        public frmTakeTest(int LocalID,int Trail, int testType)
        {
            InitializeComponent();
            _LocalID = LocalID;
            _Trail = Trail;
            _TestType = testType;
        }


        private void _Load()
        { 
            _TestAppointment= clsTestAppointment_View.FindByLocalID(_LocalID);
            lblDLAppID.Text = _LocalID.ToString(); 
            lblDClass.Text = _TestAppointment.ClassName;   
            lblName.Text = _TestAppointment.FullName;        
            lblTrail.Text = _Trail.ToString();
            lblDate.Text = _TestAppointment.AppointmentDate.ToString("dd/MM/yyyy"); 
            lblFees.Text = _TestAppointment.PaidFees.ToString("F2");
            rbFail.Checked = true;

            if (_TestType == 1)
            {
                pictureBox1.Image = Properties.Resources.eye__1_;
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


        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Test.TestAppointmentID = _TestAppointment.TestAppointmentID;

            if (string.IsNullOrEmpty(txtNotes.Text))
            {
                _Test.Notes = null;
            }
            else
            {
                _Test.Notes = txtNotes.Text.Trim();
            }
            if (rbPass.Checked)
            {
                _Test.TestResult = true;
            }
            else
            {
                _Test.TestResult = false;
            }
            _Test.CreatedByUserID = clsGlobalSetting.User.UserID;

            _Test.Mode = clsTests.enMode.Add;
           if (_Test.Save())
            {
                MessageBox.Show("Test result saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblTestID.Text = _Test.TestID.ToString();
                rbFail.Enabled = false;
                rbPass.Enabled = false;
                btnSave.Enabled = false;
                clsTestAppointment._LoockAppointment(_LocalID);
               
            }
            else
            {
                MessageBox.Show("Failed to save test result.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
    }
}
