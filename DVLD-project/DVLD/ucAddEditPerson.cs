using Business_DVLD;
using DVLD.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
namespace DVLD
{
    public partial class ucAddEditPerson : UserControl
    {
        public ucAddEditPerson()
        {
            InitializeComponent();
        }

        bool _ImageCheck = false;

     
        private string _FileName = "C:\\Users\\Hamza\\source\\repos\\DVLD\\Dvld Project\\proj";//the File name i want to save image on it 
    


        private static DateTime TodayDate = DateTime.Now;
        private DateTime AdultDate = TodayDate.AddYears(-18);//for dtp validation

        public delegate void SavePerson(object sender, clsPeople Person);//delegate to save the person 

        public event SavePerson dSave;


        public delegate void Close(object sender);//delegate to close the form 

        public event Close dClose;

        private clsPeople _Person = new clsPeople();
        private void _LoadData()
        {
            DataTable dt = clsCountry.GetAllCountry();
            foreach (DataRow r in dt.Rows)
            {
                cbCountry.Items.Add(r["CountryName"]);
            }
            cbCountry.SelectedIndex = 168;
            dtpDateOfBirth.MaxDate = AdultDate;
            lnblRemoveImage.Visible = (pbImage.ImageLocation != null) ? true : false;
            rdMale.Checked = true;
            

        }

        public void Update(clsPeople Person)
        {

            _Person = Person;
            txtFirstName.Text = Person.FirstName;
            txtSecondName.Text = Person.SecondName;
            txtThirdName.Text = Person.ThirdName;
            txtLastName.Text = Person.LastName;
            txtNationalNo.Text = Person.NationalNO;
            if (Person.Gendor == 0)
            {
                rdMale.Checked = true;
            }
            else
            {
                rdFemale.Checked = true;
            }
            txtEmail.Text = Person.Email;
            txtAddress.Text = Person.Address;
            txtPhone.Text = Person.Phone;
            dtpDateOfBirth.Value = Person.DateOfBirth;
            cbCountry.SelectedIndex = Person.NationalCountryID-1;
            pbImage.ImageLocation = Person.Image;

        }


        private void ucAddEditPerson_Load(object sender, EventArgs e)
        {
            _LoadData();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Person.FirstName = txtFirstName.Text;
            _Person.SecondName = txtSecondName.Text;
            _Person.ThirdName = txtThirdName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.NationalNO = txtNationalNo.Text;
            _Person.Email = txtEmail.Text;
            _Person.Address = txtAddress.Text;
            _Person.Phone = txtPhone.Text;
            _Person.Gendor = (short)((rdMale.Checked) ? 0 : 1);
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.NationalCountryID = cbCountry.SelectedIndex+1;
           
            if(_ImageCheck)
            {
               _ImageCheck = false;
                if(!string.IsNullOrEmpty(_Person.Image))//check if there is a prev photo
                File.Delete(_Person.Image);
                string   Distination = Path.Combine(_FileName, (Guid.NewGuid()+".png").ToString());//to make the path with Guid Number
                File.Copy(pbImage.ImageLocation.ToString(), Distination);//to copy the photo for the path i want 
                _Person.Image = Distination;

            }
            dSave?.Invoke(this, _Person);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            dClose?.Invoke(this);
        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text))
            {
                e.Cancel = true;
                txtFirstName.Focus();
                errorProvider1.SetError(txtFirstName, "pleas enter FirstName");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFirstName, "");
            }
        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSecondName.Text))
            {
                e.Cancel = true;
                txtSecondName.Focus();
                errorProvider1.SetError(txtSecondName, "pleas enter SecondName");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtThirdName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtThirdName.Text))
            {
                e.Cancel = true;
                txtThirdName.Focus();
                errorProvider1.SetError(txtThirdName, "pleas enter ThirdName");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtThirdName, "");
            }
        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                e.Cancel = true;
                txtLastName.Focus();
                errorProvider1.SetError(txtLastName, "pleas enter LastName");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtLastName, "");
            }
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (clsPeople.IsPersonExist(txtNationalNo.Text))
            {
                e.Cancel = true;
                txtNationalNo.Focus();
                errorProvider1.SetError(txtNationalNo, "National No already exist");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalNo, "");
            }

            if (string.IsNullOrEmpty(txtNationalNo.Text))
            {

                e.Cancel = true;
                txtNationalNo.Focus();
                errorProvider1.SetError(txtNationalNo, "pleas enter National No");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEmail.Text)  )
            {
                if (!txtEmail.Text.EndsWith("@gmail.com"))
                {
                    e.Cancel = true;
                    txtEmail.Focus();
                    errorProvider1.SetError(txtEmail, "enter the correct form ");
                }
                else
                {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
                }
            }
          


        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAddress.Text))
            {
                e.Cancel = true;
                txtAddress.Focus();
                errorProvider1.SetError(txtAddress, "pleas enter Address");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAddress, "");
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPhone.Text))
            {
                e.Cancel = true;
                txtPhone.Focus();
                errorProvider1.SetError(txtPhone, "pleas enter Phone");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, "");
            }
        }
        
        private void lnblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image File|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 3;
            openFileDialog1.RestoreDirectory = true;

           
           

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {           
               _ImageCheck = true;//to check if the photo change 
                pbImage.Load(openFileDialog1.FileName);   
            }
        }
        private void lnblRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbImage.ImageLocation = null;
            lnblRemoveImage.Visible =  false;
        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            pbImage.Image = Resources.boy; 

        }

        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            pbImage.Image = Resources.woman;

        }

        private void pbImage_Click(object sender, EventArgs e)
        {

        }
    }
}
