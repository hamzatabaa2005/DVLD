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
    public partial class frmDrivers : Form
    {
        public frmDrivers()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _loadData()
        {
            dataGridView1.DataSource = clsDriver_View.Get();
            lblRecrd.Text = "Record # " + dataGridView1.DisplayedRowCount(false).ToString();
            cbFilter.SelectedIndex = 0;

        }
        private void frmDrivers_Load(object sender, EventArgs e)
        {

            _loadData();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.SelectedIndex == 0) ? false : true;
            txtFilter.Text = "";
            cbFilter.Tag = cbFilter.Text;
            dataGridView1.DataSource = clsDriver_View.Get();
        }

        private void txtFilter_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtFilter.Text != "")
                dataGridView1.DataSource = clsDriver_View.SerchBy(cbFilter.Tag.ToString(), txtFilter.Text);
            else
            {
                dataGridView1.DataSource = clsDriver_View.Get();
            }
        }
    }
}
