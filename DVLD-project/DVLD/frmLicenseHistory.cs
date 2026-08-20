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
    public partial class frmLicenseHistory : Form
    {
        string _NationalNo="";
        public frmLicenseHistory(string NationalNo)
        {
            InitializeComponent();
            _NationalNo = NationalNo;
        }



        private void _LoadData()
        {
            ucShowPersonDetailsWithFilter1.PersonInfo(clsPeople.Find(_NationalNo).ID);
            ucDriverLicense1._LoadData(clsDrivers.Find(clsPeople.Find(_NationalNo).ID).DriverID);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void ucDriverLicense1_Load(object sender, EventArgs e)
        {
            
        }

        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
    }
}
