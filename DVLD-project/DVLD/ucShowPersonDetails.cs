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
    public partial class ucShowPersonDetails : UserControl
    {
        public ucShowPersonDetails()
        {
            InitializeComponent();
        }

       public int ID=-1;
        private clsPeople _Person = null;
        public void PersonInfo(int Id )
        {
            //load person info 
            ID = Id;
            _Person=clsPeople.Find(Id);
            lblPersonID.Text = _Person.ID.ToString();
            lblName.Text = _Person.FirstName + " " +_Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            lblNationalNo.Text = _Person.NationalNO;
            lblGendar.Text = (_Person.Gendor == 0) ? "Male" : "Female";
            lblEmail.Text = _Person.Email;   
            lblAddress.Text = _Person.Address;   
            lblDateOfBirth.Text=_Person.DateOfBirth.ToString();
            lblPhone.Text=_Person.Phone;
            lblCountry.Text = clsCountry.Find(_Person.NationalCountryID).Name;
            pbImage.ImageLocation = _Person.Image;

        }
        private void ucShowPersonDetails_Load(object sender, EventArgs e)
        {
            lnblEditPersonInfo.Enabled = lblPersonID.Text != "";
        }

        private void lnblEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           frmAddEditPerson frm=new frmAddEditPerson(ID);
            frm.ShowDialog();   
        }

     
    }
}
