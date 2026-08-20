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
    public partial class frmIssueDriverLicenseForTheFirstTime : Form
    {
        int _LocalID = -1;  
       clsLicense _license = null;
        enum mode { Add=1,Update=2 }
        mode _mode =mode.Add;
        string _ClassName = "";
        public frmIssueDriverLicenseForTheFirstTime(int LocalID, string ClassName)
        {
            InitializeComponent();
            _LocalID = LocalID;
            _ClassName = ClassName;

        }


        private void _LoadData()
        {
            ucShowApplicationInfo1.ApplicationInfo(_LocalID);
            if(_mode==mode.Add)
            {
              _license=new clsLicense();
            }
           

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmIssueDriverLicenseForTheFirstTime_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            _license.ApplicationID = clsLocalDrivingLicenseApplications.Find(_LocalID).ApplicationID ;
         
            if(clsDrivers.IsDriverExist(clsApplication.Find(_license.ApplicationID).PersonID))
            {
                _license.DriverID=clsDrivers.Find(clsApplication.Find(_license.ApplicationID).PersonID).DriverID;
            }
            else
            {
                clsDrivers _driver = new clsDrivers();
                _driver.PersonID = clsApplication.Find(_license.ApplicationID).PersonID;
                _driver.CreatedByUserID = clsGlobalSetting.User.UserID;
                _driver.Mode = clsDrivers.enMode.Add;
                if(_driver.Save())
                {
                    _license.DriverID = _driver.DriverID;
                }
                else
                {
                    MessageBox.Show("Error Creating Driver Record");
                    return;
                }
            }


                _license.LicenseClassID = clsLicenseClasses.Find(_ClassName).LicenseClassID;
            _license.IssueDate = DateTime.Now;
            _license.ExpirationDate = DateTime.Now.AddYears(clsLicenseClasses.Find(_ClassName).DefaultValidityLength);
            _license.Notes = textBox1.Text;
            _license.PaidFees= clsLicenseClasses.Find(_ClassName).ClassFees;
            _license.IsActive = true;
            _license.IssueReason = 1;
            _license.CreatedByUserID = clsGlobalSetting.User.UserID;

            if (_license.Save())
            {

                MessageBox.Show("Driver License Issued Successfully ID " + _license.DriverID.ToString());
                clsApplication.UpdateStatus(_license.ApplicationID, 3);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error Issuing Driver License");
            }

        }
    }
}
