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
    public partial class frmShowInternationalLicenseInfo : Form
    {
        int _DriverID = -1;
        public frmShowInternationalLicenseInfo(int DriverID)
        {
            InitializeComponent();
            _DriverID = DriverID;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _LoadData()
        {
            ucInternationalLicenseInfo1.loadData(_DriverID);
        }
        private void frmShowInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
    }
}
