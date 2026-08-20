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
    public partial class frmAddEditPerson : Form
    {
         int _ID = -1;
        
        public  enum enMode {Add=0,Update=1 }
        public enMode _Mode=enMode.Add;

         clsPeople _Person;

        public frmAddEditPerson(int ID )
        {
            InitializeComponent();
            if (ID == -1)
            {
                _Mode = enMode.Add;
            }
            else
            {
                _ID = ID;   
                _Mode=enMode.Update;
            }

        }


        private void _LoadData()
        {

            ucAddEditPerson1.dClose += _Close;
            ucAddEditPerson1.dSave += _Save;

            if (_ID==-1)
            {
                lbl.Text = "Add New Person ";
                _Person =new clsPeople();
                return;
            }

            lbl.Text = "Edit Person " + _ID;
            lblPersonID.Text=_ID.ToString();
            _Person = clsPeople.Find(_ID);

            if(!clsPeople.IsPersonExist(_ID))
            {
                MessageBox.Show("This Page will close becuse the person not here ");
            }

            ucAddEditPerson1.Update(_Person);

        }

        private void _Save(object sender,clsPeople person)
        {
            if(person.Save())
            {
                MessageBox.Show("Saved Successfully");
              person.Mode =clsPeople.enMode.Update;
            lbl.Text="Edit Person"+person.ID;
            lblPersonID.Text=person.ID.ToString();
            }
            else
            {
                MessageBox.Show("Faild to Save");
            }
          
           
        }

       
        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            _LoadData();
          
        }

        private void _Close(object sender )
        {
            this.Close();
        }

    }
}
