using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_DVLD;

namespace DVLD
{
    public partial class frmUsersManagement : Form
    {
        public frmUsersManagement()
        {
            InitializeComponent();
        }
     
        private  void _Refresh()
        {
            dgvAllUsers.DataSource = clsUsers.GetUsers();
            lblRecordNo.Text="Records # "+dgvAllUsers.DisplayedRowCount(false).ToString();
            cbFilter.SelectedIndex = 0;
            cbFilterIsActive.SelectedIndex = 0;
         
        }
        private void frmUsersManagement_Load(object sender, EventArgs e)
        {
            _Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserInfo frm = new frmShowUserInfo(Convert.ToInt32(dgvAllUsers.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _Refresh();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUser frm = new frmAddUser(-1);
            frm.ShowDialog();
            _Refresh();
        }

        private void UpdateUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUser frm = new frmAddUser(Convert.ToInt32(dgvAllUsers.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _Refresh();
        }

        private void deleteUserToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int UserID = Convert.ToInt32(dgvAllUsers.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("are you sure you want to delete this user", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsUsers.IsUserExist(UserID))
                {
                    if (clsUsers.DeleteUserByUserID(UserID))
                    {
                        MessageBox.Show("User Deleted Successfully");
                    }
                    else
                    {
                        MessageBox.Show("User was not deleted because it has linked to it ");
                    }
                }
                else
                {
                    MessageBox.Show("this Page will close because the user not found");
                }

            }
            _Refresh();

        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(Convert.ToInt32(dgvAllUsers.CurrentRow.Cells[0].Value));    
            frm.ShowDialog();
            _Refresh();
        }

        private void callToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Call later");
        }

        private void sendEmalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Send Email Later");
        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            frmAddUser frm = new frmAddUser(-1);
            frm.ShowDialog();
            _Refresh();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text == "None" || cbFilter.Text == "IsActive") ? false : true;
            cbFilterIsActive.Visible = cbFilter.Text == "IsActive";
            txtFilter.Text = "";
            cbFilter.Tag = cbFilter.Text;
            dgvAllUsers.DataSource = clsUsers.GetUsers();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilter.SelectedIndex==1||cbFilter.SelectedIndex==2)
            {
                if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void txtFilter_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtFilter.Text != "")
                dgvAllUsers.DataSource = clsUsers.SerchBy(cbFilter.Tag.ToString(), txtFilter.Text);
            else
            {
                dgvAllUsers.DataSource = clsUsers.GetUsers();
            }
        }

        private void cbFilterIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterIsActive.Text == "All")
            {
                dgvAllUsers.DataSource = clsUsers.GetUsers();
            }
            else
            {
                dgvAllUsers.DataSource = clsUsers.SerchBy(cbFilter.Text, (cbFilterIsActive.Text=="Yes")?"True":"False");
            }
        }
    }
}
