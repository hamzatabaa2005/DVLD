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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD
{
    public partial class frmManageLocalLicenseApplication : Form
    {
        public frmManageLocalLicenseApplication()
        {
            InitializeComponent();
        }

        private void _Refresh()
        {
            dgvLocalDrivingLicenseApplication.DataSource = clsLocalDrivingLicenseApplications_View.Get();
            lblRecord.Text = "Record # " + dgvLocalDrivingLicenseApplication.DisplayedRowCount(false);
            cbFilter.SelectedIndex = 0;
        }
        private void frmManageLocalLicenseApplication_Load(object sender, EventArgs e)
        {
            _Refresh();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivinglicense frm = new frmNewLocalDrivinglicense(-1);
            frm.ShowDialog();
            _Refresh();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cansle this application ", "Cancel", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
            {
                clsApplication.UpdateStatus(clsLocalDrivingLicenseApplications.Find(Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value)).ApplicationID, 2);
            }
            _Refresh();
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalID = Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value);
            int ApplicationID = clsLocalDrivingLicenseApplications.Find(LocalID).ApplicationID;
            if (MessageBox.Show("Are you sure you want to delete this application", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if (clsLocalDrivingLicenseApplications.DeleteApplicationByID(LocalID))
                {
                    if (clsApplication.DeleteApplicationByID(ApplicationID))
                    {
                        MessageBox.Show("Deleted Successfully");
                    }
                }
                else
                {
                    MessageBox.Show("Faild to Delete");
                }
            }
            _Refresh();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowApplicationDetails frm = new frmShowApplicationDetails(Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _Refresh();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivinglicense frm = new frmNewLocalDrivinglicense(Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _Refresh();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "LocalDrivingLicenseApplicationID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void txtFilter_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtFilter.Text != "")
                dgvLocalDrivingLicenseApplication.DataSource = clsLocalDrivingLicenseApplications_View.SerchBy(cbFilter.Tag.ToString(), txtFilter.Text);
            else
            {
                _Refresh();
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilter.Visible = (cbFilter.SelectedIndex == 0) ? false : true;
            txtFilter.Text = "";
            cbFilter.Tag = cbFilter.Text;
            dgvLocalDrivingLicenseApplication.DataSource = clsLocalDrivingLicenseApplications_View.Get();
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointment frm = new frmTestAppointment(Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value),1);
            frm.ShowDialog();
            _Refresh();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int PassedTest = Convert.ToInt16(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[5].Value);
            // ihave to make validation if the status is cansel so i cant book  an  appointment
          
            scheduleVisionTestToolStripMenuItem.Enabled = false;
            scheduleWrettenTestToolStripMenuItem.Enabled = false;
            scheduleStreetTestToolStripMenuItem.Enabled = false;
            showLicenseToolStripMenuItem.Enabled = false;
            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;
           
           

            string  ApplicationStatus =(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[6].Value).ToString();

            if(ApplicationStatus=="New")
            {
                
                editApplicationToolStripMenuItem.Enabled = true;
                deleteApplicationToolStripMenuItem.Enabled = true;
                cancelToolStripMenuItem.Enabled = true;

            }
           

            if (PassedTest == 0 && ApplicationStatus!="Cancelled")
            {
                scheduleVisionTestToolStripMenuItem.Enabled = true;
            }
            else if (PassedTest == 1 && ApplicationStatus != "Cancelled")
            {
                scheduleWrettenTestToolStripMenuItem.Enabled = true;
            }
            else if (PassedTest == 2 && ApplicationStatus != "Cancelled")
            {
                scheduleStreetTestToolStripMenuItem.Enabled = true;

            }
            else if(PassedTest == 3 && ApplicationStatus != "Cancelled")
            { 
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = true;
            }
        if(ApplicationStatus=="Completed")
            {

                showLicenseToolStripMenuItem.Enabled = true;
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;
                editApplicationToolStripMenuItem.Enabled = false;
                deleteApplicationToolStripMenuItem.Enabled = false;
                cancelToolStripMenuItem.Enabled = false;
                sToolStripMenuItem.Enabled = false;
            }


            sToolStripMenuItem.Enabled = scheduleVisionTestToolStripMenuItem.Enabled
                                        || scheduleWrettenTestToolStripMenuItem.Enabled
                                        || scheduleStreetTestToolStripMenuItem.Enabled;

     

        }

        private void sToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void scheduleWrettenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointment frm = new frmTestAppointment(Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value), 2);
            frm.ShowDialog();
            _Refresh();
           
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointment frm = new frmTestAppointment(Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value),3);
            frm.ShowDialog();
            _Refresh();
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDriverLicenseForTheFirstTime frm = new frmIssueDriverLicenseForTheFirstTime(Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value), dgvLocalDrivingLicenseApplication.CurrentRow.Cells[1].Value.ToString());
            frm.ShowDialog();
            _Refresh();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localID= Convert.ToInt32(dgvLocalDrivingLicenseApplication.CurrentRow.Cells[0].Value);
            clsLocalDrivingLicenseApplications local = clsLocalDrivingLicenseApplications.Find(localID);
            clsApplication app = clsApplication.Find(local.ApplicationID);
            clsLicense license= clsLicense.FindByApplicationID(app.ApplicationID);
            int LicemseID = license.LicenseID;

            frmLicenseInfo frm =new frmLicenseInfo(LicemseID);
            frm.ShowDialog();
            _Refresh();



        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory((dgvLocalDrivingLicenseApplication.CurrentRow.Cells[2].Value).ToString());
            frm.ShowDialog();
        }
    }
}
