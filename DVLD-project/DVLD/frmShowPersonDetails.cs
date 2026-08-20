using Business_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Internal;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmShowPersonDetails : Form
    {
        private int _ID;
        public frmShowPersonDetails(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void frmShowPersonDetails_Load(object sender, EventArgs e)
        {
            ucShowPersonDetails1.PersonInfo(_ID);//Send Person Info to the uc 
        }

        
    }
}
