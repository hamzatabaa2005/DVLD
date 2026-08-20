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
    public partial class frmManageApplicationTypes : Form
    {
        public frmManageApplicationTypes()
        {
            InitializeComponent();
        }

        private void _Refresh()
        {
            dgvApplicationTypes.DataSource = clsApplicationTypes.GetApplicationTypes();
            lblRecord.Text = "Record # " + dgvApplicationTypes.DisplayedRowCount(false);
        }
        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            _Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateApplicationTypes frm = new frmUpdateApplicationTypes(Convert.ToInt32(dgvApplicationTypes.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _Refresh();
        }
    }
}
