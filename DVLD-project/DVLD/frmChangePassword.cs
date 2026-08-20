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
    public partial class frmChangePassword : Form
    {
     
        clsUsers _User;

        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _User = clsUsers.Find(UserID);

        }
        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            ucShowPersonDetails1.PersonInfo(_User.PersonID);
            ucShowUserInfo1.UserInfo(_User.UserID);

        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _User.PassWord = txtConfirmPass.Text;
            if(_User.Save())
            {
                MessageBox.Show("Saved success");
            }
            else
            {
                MessageBox.Show("Faild to save");
            }
        }

        private void txtCurrentPass_Validating(object sender, CancelEventArgs e)
        {
            if(txtCurrentPass.Text!=_User.PassWord)
            {
              
                errorProvider1.SetError(txtCurrentPass, "Password is incorrect");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCurrentPass, "");
            }
        }

        private void txtConfirmPass_Validating(object sender, CancelEventArgs e)
        {
            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                e.Cancel = true;
                txtConfirmPass.Focus();
                errorProvider1.SetError(txtConfirmPass, "enter same pass");
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPass, "");
            }
        }
    }
}
