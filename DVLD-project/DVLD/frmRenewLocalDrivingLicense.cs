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

    public partial class frmRenewLocalDrivingLicense : Form
    {
        int _Driver = -1;
        int _LicenseID = -1;

        public frmRenewLocalDrivingLicense()
        {
            InitializeComponent();
            
        }

        private void _LoadData()
        {
            llblShowLicenseHistory.Enabled = false;
            llblSHowNewLicenseInfo.Enabled = false;
            btnRenew.Enabled = true;
            lblAppDate.Text = DateTime.Now.ToString("d");
            lblIssueDate.Text = DateTime.Now.ToString("d");
            lblAppFees.Text = clsApplicationTypes.Find(2).Fees.ToString();
            lblCreatedBY.Text = clsGlobalSetting.User.UserName;

           

        }


        private void ucDriverLicenseInfoWithFilter1_Find(int obj)
        {
            if (clsLicense.IsLicenseExist(obj))
            {
                _LicenseID = obj;
                clsLicense license = clsLicense.Find(_LicenseID);
                _Driver = license.DriverID;

                if (!clsLicense.IsExpired(obj))
                {
                    MessageBox.Show("The selected driver's license is not expired. Renewal is not allowed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnRenew.Enabled = false;
                    ucDriverLicenseInfoWithFilter1.LoadData();
                    llblShowLicenseHistory.Enabled = true;
                }
                else
                {
                    ucDriverLicenseInfoWithFilter1.LoadData();
                    llblShowLicenseHistory.Enabled = true;
                    lblLicenseFees.Text = clsLicenseClasses.Find(license.LicenseClassID).ClassFees.ToString();
                    lblOldLicenseID.Text = _LicenseID.ToString();
                    lblTotalFees.Text = (clsApplicationTypes.Find(2).Fees + clsLicenseClasses.Find(license.LicenseClassID).ClassFees).ToString();
                    lblExpirationDate.Text = DateTime.Now.AddYears(clsLicenseClasses.Find(license.LicenseClassID).DefaultValidityLength).ToString("d");

                }
            }
            else
            {
                MessageBox.Show("The selected driver's license does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        
            }
        }

        private void frmRenewLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llblShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsPeople.Find(clsDrivers.FindByDriverID(_Driver).PersonID).NationalNO);
            frm.ShowDialog();
        }

        private void llblSHowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(Convert.ToInt32(lblRLicenseID.Text));
        frm.ShowDialog();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {

            clsLicense L = new clsLicense();
            clsApplication Ap = new clsApplication();


            L.DriverID = _Driver;
            L.LicenseClassID = clsLicense.Find(_LicenseID).LicenseClassID;
            L.Notes=textBox1.Text;
            L.PaidFees = Convert.ToSingle(lblLicenseFees.Text);
            L.IssueReason = 2; 
            L.IssueDate = DateTime.Now;
            L.ExpirationDate = DateTime.Now.AddYears(clsLicenseClasses.Find(L.LicenseClassID).DefaultValidityLength);
            L.IsActive = true;
            L.CreatedByUserID = clsGlobalSetting.User.UserID;
            Ap.PersonID = clsDrivers.FindByDriverID(L.DriverID).PersonID;
            Ap.Date = DateTime.Now;
            Ap.ApplicationTypeID = 6;
            Ap.Status = 3;
            Ap.LastStatusaDate = DateTime.Now;
            Ap.Fees = clsApplicationTypes.Find(6).Fees;
            Ap.UserID = clsGlobalSetting.User.UserID;

            if (Ap.Save())
            {
                L.ApplicationID = Ap.ApplicationID;
                if (L.Save())
                {
                    MessageBox.Show("International License Issued Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llblSHowNewLicenseInfo.Enabled = true;
                    lblRLAppID.Text = L.ApplicationID.ToString();
                    lblRLicenseID.Text = L.LicenseID.ToString();
                    clsLicense.Deactivate(_LicenseID);

                }
                else
                {
                    MessageBox.Show("Error Issuing International License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    clsApplication.DeleteApplicationByID(Ap.ApplicationID);

                }
            }
            else
            {
                MessageBox.Show("Error creating Application for International License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }



        }

        private void ucDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
