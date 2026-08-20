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
    public partial class ucShowUserInfo : UserControl
    {
        public ucShowUserInfo()
        {
            InitializeComponent();
        }
        clsUsers _User = null;

        private void ucShowUserInfo_Load(object sender, EventArgs e)
        {

        }
        public  void UserInfo(int UserID)
        {
            _User = clsUsers.Find(UserID);
            lblUserID.Text=_User.UserID.ToString();
            lblUserName.Text=_User.UserName;
            lblIsActive.Text=(_User.IsActive)?"Yes":"No";
        }
    }
}
