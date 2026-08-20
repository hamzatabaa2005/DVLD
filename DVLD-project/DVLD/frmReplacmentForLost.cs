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
    public partial class frmReplacmentForLost : Form
    {
        public frmReplacmentForLost()
        {
            InitializeComponent();
        }
        int _DriverID = -1;
        int _LicenseID = -1;

        private void _LoadData()
        { 
            rbDamagedLicense.Checked = true;
            llblShowLicenseHistory.Enabled=false;
            llblShowNewLicenseInfo.Enabled=false;
            lblCreatedBY.Text = clsGlobalSetting.User.UserName;
            lblAppDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblAppFees.Text=(rbDamagedLicense.Checked)?clsApplicationTypes.Find(3).Fees.ToString(): clsApplicationTypes.Find(4).Fees.ToString();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReplacmentForLost_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void ucDriverLicenseInfoWithFilter1_Find(int obj)
        {
            if (clsLicense.IsLicenseExist(obj))
            {
                _LicenseID = obj;
                clsLicense License = clsLicense.Find(_LicenseID);
                _DriverID =License.DriverID;
                lblOldLicenseID.Text = License.LicenseID.ToString();

                if (clsLicense.ISActive(obj))
                {
                   llblShowLicenseHistory.Enabled = true;
                     btnIssueReplacment.Enabled = true;
                }
                else
                {
                   MessageBox.Show("License is not active.", "DVLD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                   btnIssueReplacment.Enabled = false;
                    llblShowLicenseHistory.Enabled = true;
                }
            }
            else
            {
               MessageBox.Show("License not found.", "DVLD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void llblShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsPeople.Find(clsDrivers.FindByDriverID(_DriverID).PersonID).NationalNO);
            frm.ShowDialog();
        }

        private void llblShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(Convert.ToInt32(lblReplaceLicenseID.Text));
            frm.ShowDialog();
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblAppFees.Text = clsApplicationTypes.Find(3).Fees.ToString();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblAppFees.Text = clsApplicationTypes.Find(4).Fees.ToString();
        }

        private void btnIssueReplacment_Click(object sender, EventArgs e)
        {
            clsLicense L = new clsLicense();
            clsApplication App = new clsApplication();
             
             App.PersonID  = clsDrivers.FindByDriverID(_DriverID).PersonID;
            App.Date = DateTime.Now;
            App.ApplicationTypeID = (rbDamagedLicense.Checked) ? 3 : 4;
            App.Status = 3;
            App.LastStatusaDate = DateTime.Now;
            App.Fees = Convert.ToSingle(lblAppFees.Text);
            App.UserID = clsGlobalSetting.User.UserID;

            L.DriverID = _DriverID;
            L.LicenseClassID = clsLicense.Find(_LicenseID).LicenseClassID;
            L.IssueDate= DateTime.Now;
            L.ExpirationDate = L.IssueDate.AddYears(10);
            L.PaidFees = 0;
            L.Notes = "";
            L.CreatedByUserID = clsGlobalSetting.User.UserID;
            L.IsActive = true;
            L.IssueReason = (short)((rbDamagedLicense.Checked) ? 3 : 4);


            if (App.Save())
            {
                L.ApplicationID = App.ApplicationID;
                if (L.Save())
                {
                    MessageBox.Show("International License Issued Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llblShowNewLicenseInfo.Enabled = true;
                    lblLRAppID.Text = L.ApplicationID.ToString();
                    lblReplaceLicenseID.Text = L.LicenseID.ToString();
                    clsLicense.Deactivate(_LicenseID);

                }
                else
                {
                    MessageBox.Show("Error Issuing International License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    clsApplication.DeleteApplicationByID(App.ApplicationID);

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
