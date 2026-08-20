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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;
namespace DVLD
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }


        bool _save ;
        string _FilePath = "C:\\Users\\Hamza\\Desktop\\DVLD/Dvld Project/DVLDLogin.txt";

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string FileText = File.ReadAllText(_FilePath);

            if (!string.IsNullOrEmpty(FileText))
            {
                
                string[] Split = FileText.Split(',');
                txtUserName.Text = Split[0];
                txtPassword.Text = Split[1];

            }
            cbRememberMe.Checked = true;

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUsers user = clsUsers.Find(txtUserName.Text);
            if (user!=null&&txtPassword.Text==user.PassWord)
            {
                if (user.IsActive)
                {
                    if(_save)
                    {

                            File.WriteAllText(_FilePath, txtUserName.Text+","+txtPassword.Text);
                    }
                    else
                    {
                        File.WriteAllText(_FilePath, string.Empty);
                    }
                        clsGlobalSetting globalSetting = new clsGlobalSetting(txtUserName.Text);
                    Main frm = new Main();
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("User Is Not Active");
                }
            }
            else
            {
                MessageBox.Show("UserName/Password is not correct ");
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbRememberMe_CheckedChanged(object sender, EventArgs e)
        {
            _save = cbRememberMe.Checked;  
        }
    }
}
