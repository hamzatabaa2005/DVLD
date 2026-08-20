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
    public partial class ucDriverLicenseInfoWithFilter : UserControl
    {

        public int LicenseID =-1;

        public bool IsActive = false;


        public event Action<int> Find;

        protected virtual void FindLicenseInfo(int LicenseID)
        {

            Action<int> handler = Find;
            if (handler != null)
            {
                handler(LicenseID);

            }
        }
        public ucDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
            

        }


        public void LoadData(int License=-1)
        {
            if (LicenseID != -1)
            {
                ucDrivingLicenseInfo1.LoadLicenseInfo(LicenseID);
               
            }
            else if (License!=1)
            {
                ucDrivingLicenseInfo1.LoadLicenseInfo(License);
            }
            else return;
        }
        private void ucDriverLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {

            LoadData();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            
            LicenseID=Convert.ToInt32( txtLicenseID.Text);  
              LoadData();
            if(Find!=null)
            {
                FindLicenseInfo(LicenseID);
            }
           
        }

        private void ucDrivingLicenseInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
