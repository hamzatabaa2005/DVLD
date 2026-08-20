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
    public partial class ucInternationalLicenseInfo : UserControl
    {
        public ucInternationalLicenseInfo()
        {
            InitializeComponent();
        }


        public  void loadData(int DriverID)
        {
            clsInternationalLicenses internationalLicenses = clsInternationalLicenses.Find(DriverID);
            clsPeople person=clsPeople.Find(clsDrivers.FindByDriverID(DriverID).PersonID);
            lblName.Text = person.FirstName+person.SecondName+person.ThirdName+person.LastName;
            lblIntLicenseID.Text = internationalLicenses.InternationalLicenseID.ToString();
            lblLicenseID.Text=internationalLicenses.IssuedUsingLocalLicenseID.ToString();
            lblNationalNO.Text=person.NationalNO;
            lblGendor.Text = (person.Gendor == 1) ? "Male" : "Femal";
            lblIssueDate.Text=internationalLicenses.IssueDate.ToString();
            lblApplicationID.Text=internationalLicenses.ApplicationID.ToString();
            lblIsActive.Text = (internationalLicenses.IsActive) ? "yes" : "No";
            lblDateOfBirth.Text=person.DateOfBirth.ToString();
            lblDriverID.Text=DriverID.ToString();
            lblExpirationDate.Text = internationalLicenses.ExpirationDate.ToString();
            pictureBox1.ImageLocation = person.Image;
            

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
