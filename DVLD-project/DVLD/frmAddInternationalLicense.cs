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
    public partial class frmAddInternationalLicense : Form
    {

        int _LocalLicenseID = -1;
        int _DriverID = -1; 
        public frmAddInternationalLicense()
        {
            InitializeComponent();
        }
        

        private void _LoadData()
        {
           
            lblILAppID.Text = "???";
            lblAppDate.Text = DateTime.Now.ToString();
            lblIssueDate.Text = DateTime.Now.ToString();
            lblILLicenseID.Text = "???";
            lblLLicnseID.Text = "???";
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString();
            lblCreatedBy.Text = clsGlobalSetting.User.UserName;
            lblFees.Text = clsApplicationTypes.Find(6).Fees.ToString("C2");
            llblShowLicenseInfo.Enabled = false;
            llblShowLicenseHistory.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           this.Close();
           
        }

        private void frmAddInternationalLicense_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void ucDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            
            clsInternationalLicenses IL = new clsInternationalLicenses();
            clsApplication Ap=new clsApplication();
            
            
            IL.DriverID = _DriverID;
            IL.IssuedUsingLocalLicenseID = _LocalLicenseID;
            IL.IssueDate = DateTime.Now;
            IL.ExpirationDate = DateTime.Now.AddYears(1);
            IL.IsActive = true;
            IL.UserID = clsGlobalSetting.User.UserID;
            Ap.PersonID=clsDrivers.FindByDriverID(IL.DriverID).PersonID;
            Ap.Date=DateTime.Now;
            Ap.ApplicationTypeID=6;
            Ap.Status = 3;
            Ap.LastStatusaDate = DateTime.Now;
            Ap.Fees = clsApplicationTypes.Find(6).Fees;
            Ap.UserID = clsGlobalSetting.User.UserID;   

           
                if (clsLicense.ISActive(_LocalLicenseID))
                {
                    if (!clsLicense.IsExpired(_LocalLicenseID))
                    {
                        if (!clsDetainedLicenses.ISDetained(_LocalLicenseID))
                        {
                            if (!clsInternationalLicenses.DriverIsAlradyHaveLicense(_DriverID))
                            {
                            if (Ap.Save())
                            {
                                IL.ApplicationID = Ap.ApplicationID;
                                if (IL.Save())
                                {
                                    MessageBox.Show("International License Issued Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    llblShowLicenseInfo.Enabled = true;
                                    lblILAppID.Text = IL.ApplicationID.ToString();
                                    lblILLicenseID.Text = IL.InternationalLicenseID.ToString();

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
                                else
                                {
                                MessageBox.Show("An International License has already been issued using this Local License.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                  
                        }

                        }
                        else
                        {
                            MessageBox.Show("The Local License is currently detained. Cannot issue International License.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                    }
                    else
                    {
                        MessageBox.Show("The Local License is expired. Cannot issue International License.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("The Local License is not active. Cannot issue International License.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
           

        

        private void ucDriverLicenseInfoWithFilter1_Find(int obj)
        {
            if (clsLicense.IsLicenseExist(obj) == false)
            {
                MessageBox.Show("The entered License ID does not exist. Please enter a valid Local License ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                _LocalLicenseID = obj;
                clsLicense L = clsLicense.Find(_LocalLicenseID);
                _DriverID = L.DriverID;
                lblLLicnseID.Text = obj.ToString();// event to get the licensID
                llblShowLicenseHistory.Enabled = true;
            }
        }

        private void llblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_DriverID);
            frm.ShowDialog();
        }

        private void llblShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsPeople.Find(clsDrivers.FindByDriverID(_DriverID).PersonID).NationalNO);
            frm.ShowDialog();
        }
    }
}
