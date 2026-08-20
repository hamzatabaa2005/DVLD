using Business_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD
{
    public partial class ucDrivingLicenseInfo : UserControl
    {

        public int licenseID = -1;
        public ucDrivingLicenseInfo()
        {
            InitializeComponent();
        }

        private void ucDrivingLicenseInfo_Load(object sender, EventArgs e)
        {
            
        }

        public void LoadLicenseInfo(int LicenseID)
        {
            if (LicenseID>-1)
            {
                licenseID = LicenseID;
                clsLicense license = clsLicense.Find(LicenseID);
                clsPeople person = clsPeople.Find(clsDrivers.FindByDriverID(license.DriverID).PersonID);
                lblClass.Text = clsLicenseClasses.Find(license.LicenseClassID).ClassName;
                lblName.Text = person.FirstName + " " + person.SecondName + " " + person.ThirdName + " " + person.LastName;
                lblLicenseID.Text = LicenseID.ToString();
                lblNationalNo.Text = person.NationalNO.ToString();
                lblGendor.Text = (person.Gendor == 0) ? "Male" : "Female";
                lblIssueDate.Text = license.IssueDate.ToShortDateString();
                lblIssueReason.Text = (license.IssueReason == 1) ? "New License" : (license.IssueReason == 2) ? "Renewal" :
                    (license.IssueReason == 3) ? "Replacment for Damaged" : "Repalcment for Lost ";
                lblNotes.Text = (string.IsNullOrEmpty(license.Notes)) ? "No Notes " : license.Notes;
                lblIsActive.Text = (license.IsActive) ? "yes" : "No";
                lblDateOfBirth.Text = person.DateOfBirth.ToShortDateString();
              
                lblDriverID.Text = license.DriverID.ToString();
                lblExpirationDate.Text = license.ExpirationDate.ToShortDateString();
                lblDentaind.Text = (clsDetainedLicenses.ISDetained(license.LicenseID))?"yes":"No";

                pictureBox1.ImageLocation = person.Image;

            }
            else return; 
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
