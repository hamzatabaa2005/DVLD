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
    public partial class ucDriverLicense : UserControl
    {
        public ucDriverLicense()
        {
            InitializeComponent();
        }


        public void _LoadData(int DriverID)
        {

            dgvLocal.DataSource = clsLicense.Get(DriverID);
            lblRecord.Text = "Record # " + dgvLocal.DisplayedRowCount(false);

            dataGridView1.DataSource = clsInternationalLicenses.GetByDriverID(DriverID);
            lblGlobalRecord.Text = "Record # " + dgvLocal.DisplayedRowCount(false);
        }

        private void ucDriverLicense_Load(object sender, EventArgs e)
        {
            

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dgvLocal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(tabControl1.SelectedIndex==0)
            {
                
                    int LicenseID = Convert.ToInt32(dgvLocal.CurrentRow.Cells[0].Value);
                    frmLicenseInfo frm = new frmLicenseInfo(LicenseID);
                    frm.ShowDialog();
             
            }
            else
            {
              
                    int ILLicenseID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[2].Value);
                    frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(ILLicenseID);
                    frm.ShowDialog();
                
            }
        }
    }
}
