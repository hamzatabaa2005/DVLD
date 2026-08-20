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
    public partial class ucShowPersonDetailsWithFilter : UserControl
    {
        public ucShowPersonDetailsWithFilter()
        {
            InitializeComponent();
        }


        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(PersonID);
            }
        }




        private void ucShowPersonDetails1_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                if (cbFilter.Text == "PersonID" && !string.IsNullOrEmpty(txtFilter.Text))
                {
                      if (clsPeople.IsPersonExist(Convert.ToInt32(txtFilter.Text)))
                      { 
                        ucShowPersonDetails1.PersonInfo(Convert.ToInt32(txtFilter.Text));
                      }
                      else
                      {
                       MessageBox.Show("Person not Found");
                      }
                }
                else if (cbFilter.Text == "NationalNo" && !string.IsNullOrEmpty(txtFilter.Text))
                {
                     if (clsPeople.IsPersonExist(txtFilter.Text))
                     {
                       ucShowPersonDetails1.PersonInfo(clsPeople.Find(txtFilter.Text).ID);
                     }
                     else
                     {
                       MessageBox.Show("Person not Found");
                     }
                }
                if(OnPersonSelected!=null)
                {
                OnPersonSelected(ucShowPersonDetails1.ID);
                }
                
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
        }

        public void PersonInfo(int ID )
        {
         
            groupBox1.Enabled = false;
            ucShowPersonDetails1.PersonInfo(ID);

        }
        private void ucShowPersonDetailsWithFilter_Load(object sender, EventArgs e)
        {

        }
    }
}
