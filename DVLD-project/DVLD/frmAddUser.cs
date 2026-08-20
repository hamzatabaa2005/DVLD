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
    public partial class frmAddUser : Form
    {
        clsUsers _User;

        int _ID = -1;

        enum enMode {Add=0,Update=1 };

        enMode _Mode=enMode.Add;

        public frmAddUser(int ID )
        {
            InitializeComponent();
            if(ID==-1)
            {
                _Mode = enMode.Add;
            }
            else
            {
                _Mode=enMode.Update;
                _ID= ID;
            }
        }

       private void _LoadData()
        {
            if (_ID == -1)
            {
                label1.Text = "Add New User ";
                _User = new clsUsers();
                return;
            }

            label1.Text = "Edit User ";
            
                    _User = clsUsers.Find(_ID);

            if (!clsUsers.IsUserExist(_ID))
            {
                MessageBox.Show("This Page will close becuse the User not here ");
                this.Close();
            }

            lblUserID.Text = _ID.ToString();
            txtUserName.Text = _User.UserName;
            txtPass.Text = _User.PassWord;
            txtConfirmPass.Text= _User.PassWord;
            cbIsActive.Checked = _User.IsActive;
            ucShowPersonDetailsWithFilter1.PersonInfo(_User.PersonID);


        }

        private void frmAddUser_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void ucShowPersonDetailsWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _User.UserName=txtUserName.Text;
            _User.PassWord=txtPass.Text;
            _User.IsActive=cbIsActive.Checked;
            if (_User.Save())
            {
                MessageBox.Show("Saved Successfully");
              _User.Mode = clsUsers.enMode.Update;
              label1.Text = "Edit Person";
            }
            else
            {
                MessageBox.Show("Faild to Save");
            }
            
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex=1;
        } 
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucShowPersonDetailsWithFilter1_OnPersonSelected(int obj)
        {
            _User.PersonID=obj; 
        }
    }
}
