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
    public partial class frmShowUserInfo : Form
    {
        
        clsUsers _User;
        public frmShowUserInfo(int UserID)
        {
            InitializeComponent();
            _User = clsUsers.Find(UserID);
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowUserInfo_Load(object sender, EventArgs e)
        {

            ucShowPersonDetails1.PersonInfo(_User.PersonID);
            ucShowUserInfo1.UserInfo(_User.UserID);    
        }
    }
}
