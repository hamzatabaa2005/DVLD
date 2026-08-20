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
    public partial class frmDetainLicense : Form
    {

        int _DriverID = -1;
        int _LicenseID = -1;
        public frmDetainLicense()
        {
            InitializeComponent();
        }
        private void _LoadData()
        { 
        llblShowLicenseInfo.Enabled = false;
            llblShowLicensesHistory.Enabled = false;
            btnDetain.Enabled = true;
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobalSetting.User.UserName;

        }

        private void ucDriverLicenseInfoWithFilter1_Find(int obj)
        {
            _LicenseID = obj;
            if (clsLicense.IsLicenseExist(_LicenseID))
            { 
                
                clsLicense license = clsLicense.Find(_LicenseID);
                _DriverID = license.DriverID;
                lblLicenseID.Text = _LicenseID.ToString();
                llblShowLicensesHistory.Enabled = true;

                if (clsDetainedLicenses.ISDetained(_LicenseID))
                {
                    MessageBox.Show("the License Already detained ", "Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  btnDetain.Enabled = false;
                }
                else 
                { 
                    btnDetain.Enabled = true;
                }
               
                if(!clsLicense.ISActive(_LicenseID))
                {
                     MessageBox.Show("the License is not Active ", "Not Active", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnDetain.Enabled = false;
                }
            

            }
            else
            {
                MessageBox.Show("License not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void llblShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(clsPeople.Find(clsDrivers.FindByDriverID(_DriverID).PersonID).NationalNO);
            frm.ShowDialog();
        }

        private void llblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(Convert.ToInt32(lblLicenseID.Text));
            frm.ShowDialog();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            clsDetainedLicenses detainedLicense = new clsDetainedLicenses();
            detainedLicense.LicenseID = _LicenseID;
            detainedLicense.DetainDate = DateTime.Now;
            detainedLicense.FineFees = float.Parse(txtFineFees.Text);
            detainedLicense.CreatedByUserID = clsGlobalSetting.User.UserID;
            if (detainedLicense.Save())
            {
                MessageBox.Show("License detained successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblDetainID.Text =detainedLicense.DetainID.ToString();
                llblShowLicenseInfo.Enabled = true;
            }
            else
            {
                MessageBox.Show("Failed to detain the license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
