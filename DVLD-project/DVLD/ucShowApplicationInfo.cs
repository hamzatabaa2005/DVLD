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

    public partial class ucShowApplicationInfo : UserControl
    {
        clsLocalDrivingLicenseApplications _Local=new clsLocalDrivingLicenseApplications();
        clsLocalDrivingLicenseApplications_View _View = new clsLocalDrivingLicenseApplications_View();

        clsApplication _App=new clsApplication();

        public clsPeople _Person=new clsPeople();

        public int TestPassed=0;

        public ucShowApplicationInfo()
        {
            InitializeComponent();
        }

        private void ucShowApplicationInfo_Load(object sender, EventArgs e)
        {
         lnblShowLicense.Enabled = (_App.Status==3)?true:false;
        }

        public void ApplicationInfo(int localAppID)
        {
            _View = clsLocalDrivingLicenseApplications_View.Find(localAppID);
             _Local= clsLocalDrivingLicenseApplications.Find(localAppID);
             _App= clsApplication.Find(_Local.ApplicationID);
            _Person = clsPeople.Find(_App.PersonID);
            TestPassed = _View.PassedTestCount;
            lblDLAppID.Text=localAppID.ToString();
            lblLicenseClass.Text = _View.ClassName;
            lblPassedTest.Text = _View.PassedTestCount+"/3";
            lblID.Text = _App.ApplicationID.ToString();
            lblStatus.Text = _View.Status;
            lblType.Text = clsApplicationTypes.Find(_App.ApplicationTypeID).Title;
            lblApplication.Text = _Person.FirstName+" "+_Person.SecondName+" "+_Person.ThirdName+" "+_Person.LastName;
            lblDate.Text = _App.Date.ToString();
            lblStatusDate.Text=_App.LastStatusaDate.ToString(); 
            lblCreatedBy.Text =clsUsers.Find( _App.UserID).UserName;
            lblFees.Text = _App.Fees.ToString();

        }

        private void lnblShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          
        }

        private void lnblPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonDetails frm = new frmShowPersonDetails(_Person.ID);
            frm.ShowDialog();
        }
    }
}
