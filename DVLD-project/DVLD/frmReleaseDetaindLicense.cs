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
    public partial class frmReleaseDetaindLicense : Form
    {


        int _Driver = -1;
        int _License = -1;
        public frmReleaseDetaindLicense(int License=-1)
        {
            InitializeComponent();
            _License = License;
        }


        private void _LoadData()
        {

            llblShowLicenesInfo.Enabled = false ;
            llblShowLicensesHistory.Enabled = false;
            btnRelase.Enabled = true;
                    lblAppFees.Text = clsApplicationTypes.Find(5).Fees.ToString();
            lblCreaetedBy.Text=clsGlobalSetting.User.UserName;


            if (_License != -1)
            {
                ucDriverLicenseInfoWithFilter1.LoadData(_License);
                ucDriverLicenseInfoWithFilter1_Find(_License);
               
                ucDriverLicenseInfoWithFilter1.Enabled = false;
            }

        }

        private void frmReleaseDetaindLicense_Load(object sender, EventArgs e)
        {
            
             _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucDriverLicenseInfoWithFilter1_Find(int obj)
        {
            _License = obj;
            if(clsLicense.IsLicenseExist(_License))
            {
              
                clsLicense license = clsLicense.Find(_License);
                _Driver = license.DriverID;
                llblShowLicensesHistory.Enabled = true;
                lblLicenseID.Text = _License.ToString();    
               
                if (!clsDetainedLicenses.ISDetained(_License))
                {
                    MessageBox.Show("This license is not detained", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnRelase.Enabled = false;
                }
                else
                { 
                    clsDetainedLicenses detainedLicense = clsDetainedLicenses.FindbyLicenseID(_License);
                     lblDetaindID.Text = detainedLicense.DetainID.ToString();
                    lblFineFees.Text = detainedLicense.FineFees.ToString();
                    lblDetainDate.Text = detainedLicense.DetainDate.ToShortDateString();
                    lblTotalFees.Text= (detainedLicense.FineFees+clsApplicationTypes.Find(5).Fees).ToString();
                    btnRelase.Enabled = true;
              
                }



            }
            else
            {
                MessageBox.Show("License not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void llblShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsDrivers driver = clsDrivers.FindByDriverID(_Driver);
            clsPeople person = clsPeople.Find(driver.PersonID);
            frmLicenseHistory frm=new frmLicenseHistory(person.NationalNO);
            frm.ShowDialog();
        }

        private void llblShowLicenesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frmLicenseInfo = new frmLicenseInfo(_License);
            frmLicenseInfo.ShowDialog();
        }

        private void btnRelase_Click(object sender, EventArgs e)
        {
            clsApplication app=new clsApplication();
            clsDetainedLicenses detain = clsDetainedLicenses.FindbyLicenseID(_License);

            app.PersonID = clsDrivers.FindByDriverID(_Driver).PersonID;
            app.Date = DateTime.Now;
            app.ApplicationTypeID = 5;
            app.Status = 3;
            app.LastStatusaDate = DateTime.Now;
            app.Fees = Convert.ToSingle(lblAppFees.Text);
            app.UserID = clsGlobalSetting.User.UserID;

            detain.ReleaseDate = DateTime.Now;
            detain.IsReleased = true;
            detain.ReleasedByUserID = clsGlobalSetting.User.UserID;

            if(app.Save())
            {
                lblAppID.Text = app.ApplicationID.ToString();
                detain.ReleaseApplicationID = app.ApplicationID;
                if(detain.Save())
                {
                    MessageBox.Show("detain relase Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llblShowLicenesInfo.Enabled = true;
                }
                else
                {
                    MessageBox.Show("detain relase failed.", "faild", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            else
            {
                MessageBox.Show("Error creating Application for International License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }
    }
}
