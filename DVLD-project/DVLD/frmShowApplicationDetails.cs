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
    public partial class frmShowApplicationDetails : Form
    {
        int _LocalID = -1;
        public frmShowApplicationDetails(int ID)
        {
            InitializeComponent();
            _LocalID = ID;
        }

        private void frmShowApplicationDetails_Load(object sender, EventArgs e)
        {
            ucShowApplicationInfo1.ApplicationInfo(_LocalID);
        }


    }
}
