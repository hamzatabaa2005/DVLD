using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_DVLD;
using System.IO;

namespace DVLD
{
    public partial class frmPeopleManagement : Form
    {
        public frmPeopleManagement()
        {
            InitializeComponent();
        }

        private void _Refresh()
        {
            dgvPeople.DataSource=clsPeople.GetPeople();//load all record to the dgv
            lblRecord.Text = "Record # " + dgvPeople.DisplayedRowCount(false).ToString();//get number of record 
            cbFilter.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPeopleManagement_Load(object sender, EventArgs e)
        {
            _Refresh(); 
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonDetails frm = new frmShowPersonDetails(Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value));//Send Person Info to the form 
            frm.ShowDialog();
            _Refresh();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();   
            _Refresh(); 
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsPeople Person =clsPeople.Find( Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value));
            if (MessageBox.Show("Are you sure you want to delete this person", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)//make sure that user want to delete it
                if (Person!=null)//check if no one using the app delete the person
                {
                    if (clsPeople.DeletePerson(Person.ID))//check if the person Deleted or has a link to another table in data base 
                    {
                        File.Delete(Person.Image);//to delete the photo from the file 
                        MessageBox.Show("Person Deleted Successfully", "Delete",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        
                    }
                    else
                    {
                        MessageBox.Show("Person was not deleted becauese he has linked ","Has Linked",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("this Page will Refresh ", "Not Found ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                    _Refresh();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value));
            frm.ShowDialog();    
            _Refresh();
        }

        private void callToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Call  Later ");
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Send Message Later ");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            _Refresh(); 
        }

     

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)// to make the txt visble when the cb not none 
        {
            txtFilter.Visible=(cbFilter.SelectedIndex==0)?false:true;
            txtFilter.Text = "";
            cbFilter.Tag = cbFilter.Text;
            dgvPeople.DataSource = clsPeople.GetPeople();

        }

        private void txtFilter_KeyUp(object sender, KeyEventArgs e)//serch for the value of the text in the dgv 
        {

            if(txtFilter.Text!="")
           dgvPeople.DataSource= clsPeople.SerchBy(cbFilter.Tag.ToString(), txtFilter.Text);
            else
            {
                dgvPeople.DataSource=clsPeople.GetPeople();
            }
        }
    
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)//to validate person id text only int 
        {
            if (cbFilter.Text =="PersonID" )
            {
              if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
              {
                e.Handled = true; 
              }
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

        }
    }

    
}
