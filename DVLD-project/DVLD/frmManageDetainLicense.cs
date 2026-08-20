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
    public partial class frmManageDetainLicense : Form
    {
        public frmManageDetainLicense()
        {
            InitializeComponent();
        }

        private void _LoadData()
        {
            dataGridView1.DataSource = clsDetainedLicenses.GetDetained();
            lblRecord.Text = "Record # " + dataGridView1.DisplayedRowCount(false).ToString();
            
        }

        private void frmManageDetainLicense_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();  
            frm.ShowDialog();

        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value);
            clsLicense license = clsLicense.Find(LicenseID);
            clsDrivers drivers = clsDrivers.FindByDriverID(license.DriverID);
            frmShowPersonDetails frm = new frmShowPersonDetails(drivers.PersonID);
            frm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value));
            frm.ShowDialog();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            frmLicenseHistory frm = new frmLicenseHistory(dataGridView1.CurrentRow.Cells[6].Value.ToString());
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            bool ISRelased = Convert.ToBoolean(dataGridView1.CurrentRow.Cells[3].Value);

            if (ISRelased)
            {
                toolStripMenuItem2.Enabled = false;
            }
            else
            {
                toolStripMenuItem2.Enabled = true;
            }
        }

        private void btnRelase_Click(object sender, EventArgs e)
        {
            frmReleaseDetaindLicense frm = new frmReleaseDetaindLicense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmReleaseDetaindLicense frm =new frmReleaseDetaindLicense(Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value));
            frm.ShowDialog();
        }
    }
}
