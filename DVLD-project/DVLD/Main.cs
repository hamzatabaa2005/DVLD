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
    public partial class Main : Form
    {

        public Main()
        {
            InitializeComponent();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeopleManagement frm=new frmPeopleManagement();
            frm.ShowDialog();   
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsersManagement frm=new frmUsersManagement();

            frm.ShowDialog();

        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void currentUserInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmShowUserInfo frm=new frmShowUserInfo(clsGlobalSetting.User.UserID);
            frm.ShowDialog();

        }

        private void changePasswordToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmChangePassword frm=new frmChangePassword(clsGlobalSetting.User.UserID);
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageApplicationTypes frm=new frmManageApplicationTypes();  
            frm.ShowDialog();   
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestTypes frm=new frmManageTestTypes();    
            frm.ShowDialog();
        }

        private void localLocenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivinglicense frm=new frmNewLocalDrivinglicense(-1);
            frm.ShowDialog();
        }

        private void localLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageLocalLicenseApplication frm=new frmManageLocalLicenseApplication();
            frm.ShowDialog();
        }

        private void accountSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void apllicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDrivers frm=new frmDrivers();
            frm.ShowDialog();
        }

        private void globalLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frminternationalLicenseApplication frm=new frminternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddInternationalLicense frm = new frmAddInternationalLicense();
            frm.ShowDialog();
        }

        private void renewDrivinngLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicense frm=new frmRenewLocalDrivingLicense();
            frm.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplacmentForLost frm=new frmReplacmentForLost();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetaindLicense frm=new frmReleaseDetaindLicense();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageLocalLicenseApplication frm =new frmManageLocalLicenseApplication();
            frm.ShowDialog();
        }

        private void detaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm=new frmDetainLicense();
            frm.ShowDialog();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageDetainLicense frm = new frmManageDetainLicense();
            frm.ShowDialog();
        }

        private void relaseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReleaseDetaindLicense frm = new frmReleaseDetaindLicense();
            frm.ShowDialog();
        }
    }
}
