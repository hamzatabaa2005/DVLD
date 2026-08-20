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
    public partial class frminternationalLicenseApplication : Form
    {
        public frminternationalLicenseApplication()
        {
            InitializeComponent();
        }


        private void _LoadData()
        {
            dataGridView1.DataSource = clsInternationalLicenses.Get();
            lblRecord.Text = "Record # " + dataGridView1.DisplayedRowCount(false);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonDetails frm = new frmShowPersonDetails(clsDrivers.FindByDriverID( Convert.ToInt32(dataGridView1.CurrentRow.Cells[2].Value)).PersonID);//Send Person Info to the form 
            frm.ShowDialog();
            _LoadData();
            
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsDrivers.FindByDriverID(Convert.ToInt32(dataGridView1.CurrentRow.Cells[2].Value)).PersonID;
            frmLicenseHistory frm = new frmLicenseHistory(clsPeople.Find(PersonID).NationalNO);
            frm.ShowDialog();
            _LoadData();
        }

        private void frminternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(Convert.ToInt32(dataGridView1.CurrentRow.Cells[2].Value));
            frm.ShowDialog(); 
            _LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddInternationalLicense frm = new frmAddInternationalLicense();
            frm.ShowDialog();
                
        }
    }

    }

