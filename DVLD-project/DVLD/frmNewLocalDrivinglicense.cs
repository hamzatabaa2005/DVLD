using Business_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Internal;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmNewLocalDrivinglicense : Form
    {

        int _CheckAppID = 0;

        
        int _LocalDrivingLicenseApplicationID = -1;// to validate the constructer parrameter if -1 its add and if >0 update ;
        int _AppID = -1;

        clsApplication _Application=null; 
        clsLocalDrivingLicenseApplications _LoacalDrivengLicenseApplication=null;
        
        string UserName=clsGlobalSetting.User.UserName;

        public enum enMode { Add = 0, Update = 1 }// to trace if the order is update or add 
         enMode Mode = enMode.Add;

        public frmNewLocalDrivinglicense(int LocalDrivingLicenseApplicationID )
        {
            InitializeComponent();
            
            if (LocalDrivingLicenseApplicationID == -1 )
            {     
            this.Mode = enMode.Add;
            }
            else
            {  
             
                this._LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
                this.Mode = enMode.Update;
            }
        }

        private void _LoadData()
        {
            DataTable dt = clsLicenseClasses.GetLicenseClasses();// getting the class info from database 

            foreach (DataRow dr in dt.Rows)
            {
                cbLicenseClass.Items.Add(dr["ClassName"]);
            }    // select the name of class and put thim all in the combo box 

            cbLicenseClass.SelectedIndex = 0; // select where the combo box start 

            lblDate.Text = DateTime.Now.ToString(); // get this moment  time  

            lblFees.Text = clsApplicationTypes.Find(1).Fees.ToString();  // get the fees of this application 

            lblCreatedBy.Text = UserName; // get user name 
            
            if(Mode==enMode.Add) // check if the request is add 
            {
                label1.Text = "Add New Local Driving Licenses ";

                _Application =new clsApplication(); // create new app ;

                _LoacalDrivengLicenseApplication=new clsLocalDrivingLicenseApplications(); //  create new local app ; 

                return;
            }

            _LoacalDrivengLicenseApplication = clsLocalDrivingLicenseApplications.Find(_LocalDrivingLicenseApplicationID); // find the  application 

            _Application = clsApplication.Find(_LoacalDrivengLicenseApplication.ApplicationID); //  application 

            label1.Text = "Edit Local Driving License";
            // fill the edit form by the form of the application and person 

            ucShowPersonDetailsWithFilter1.PersonInfo(_Application.PersonID);
            
            lblID.Text=_Application.ApplicationID.ToString(); 

            lblDate.Text = _Application.Date.ToString();

            lblFees.Text= _Application.Fees.ToString();

            lblCreatedBy.Text = clsUsers.Find(_Application.UserID).UserName;

            cbLicenseClass.SelectedIndex = _LoacalDrivengLicenseApplication.LicenseClassID-1 ; 

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Application.ApplicationTypeID = 1;// to  select the type of app as localdriving licens 

            _Application.UserID = clsUsers.Find(lblCreatedBy.Text).UserID;// get user Id 

            _Application.Fees = Convert.ToSingle(lblFees.Text); // get the fee of the app 

            _LoacalDrivengLicenseApplication.LicenseClassID = cbLicenseClass.SelectedIndex+1; // licence id 

            _CheckAppID = clsLocalDrivingLicenseApplications.HasSameApp(_Application.PersonID, cbLicenseClass.SelectedIndex + 1);


            if (_CheckAppID<0||Mode==enMode.Update)
            {
                if (_Application.Save())
                {
                    _LoacalDrivengLicenseApplication.ApplicationID = _Application.ApplicationID;
                    if (_LoacalDrivengLicenseApplication.Save())
                    {
                        MessageBox.Show("Saved Successfully");
                        Mode = enMode.Update;
                        lblID.Text=_Application.ApplicationID.ToString();
                        label1.Text = "Edit Local Driving Licenses";
                    }
                    else
                    {
                        MessageBox.Show("Faild To Save Local Driving License");
                       
                    }

                }
                else
                {
                    MessageBox.Show("Faild To Save ");
                }
            }
            else
            {
                MessageBox.Show("choose another Licensee Class , the Selected Person Already Have An Active App for Selected Class with ID = " + _CheckAppID, "error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            
        }
        private void frmNewLocalDrivinglicense_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void ucShowPersonDetailsWithFilter1_OnPersonSelected(int obj)// get the person info from the selected person (event)
        {
            if (clsPeople.IsPersonExist(obj))// check if the person is exist 
            {
               _Application.PersonID = obj;// send the person id 
            }

        }

        private void cbLicenseClass_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ucShowPersonDetailsWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
