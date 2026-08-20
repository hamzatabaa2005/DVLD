using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DataAccess_DVLD;

namespace Business_DVLD
{
    public class clsPeople
    {

        public enum enMode {Add=0,Update=1 };
        public enMode Mode = enMode.Add;

        public int ID { set; get; }
        public string NationalNO { set; get; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public DateTime DateOfBirth { set; get; }
        public short Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public int NationalCountryID { set; get; }
        public string Image { set; get; }


        public clsPeople()
        {
            ID=-1;
            NationalNO = "";
            FirstName = "";
            SecondName="";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now;
            Gendor = 0;
            Address = "";
            Phone = "";
            Email = "";
            NationalCountryID = -1;
            Image = "";
            Mode = enMode.Add;
        }

        private clsPeople(int iD, string nationalNO, string firstName, string secondName, string thirdName, string lastName
            , DateTime dateOfBirth, short gendor, string address, string phone, string email, int nationalCountryID, string image)
        {
            ID = iD;
            NationalNO = nationalNO;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gendor = gendor;
            Address = address;
            Phone = phone;
            Email = email;
            NationalCountryID = nationalCountryID;
            Image = image;
           
            Mode = enMode.Update; 
        }
   

        private bool _AddPerson()
        {
                    this.ID = clsPeopleData.AddNewPerson( this.NationalNO, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth
                , this.Gendor, this.Address, this.Phone, this.Email, this.NationalCountryID, this.Image);
            return (this.ID > 0);
        }

        private bool _UpdatePerson()
        {
            return clsPeopleData.UpdatePerson(this.ID, this.NationalNO, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth
                , this.Gendor, this.Address, this.Phone, this.Email, this.NationalCountryID, this.Image);

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:

                    return _AddPerson();

                case enMode.Update:

                    return _UpdatePerson();
                
            }
            return false;
        }

        public static DataTable GetAllPeople()
        {
            return clsPeopleData.GetAllPeople();
        }

        public static DataTable GetPeople()
        {
            DataTable dt= clsPeopleData.GetAllPeople();//save the orginal table 
            DataTable dt2=new DataTable();//create new table with Spescific columns
            dt2.Columns.Add("PersonID");
            dt2.Columns.Add("NationalNo");
            dt2.Columns.Add("FirstName");
            dt2.Columns.Add("SecondName");
            dt2.Columns.Add("ThirdName");
            dt2.Columns.Add("LastName");
            dt2.Columns.Add("Gendar");
            dt2.Columns.Add("DateOfBirth");
            dt2.Columns.Add("Nationality");
            dt2.Columns.Add("Phone");
            dt2.Columns.Add("Email");
            foreach (DataRow row in dt.Rows)
            {
                
                dt2.Rows.Add(row["PersonID"], row["NationalNo"],row["FirstName"], row["SecondName"], row["ThirdName"], row["LastName"]
                    , (row["Gendor"].ToString() == "0") ? "Male" : "Female", row["DateOfBirth"],clsCountry.Find((int)row["NationalityCountryID"]).Name
                    , row["phone"], row["Email"]);//Add Row to the table and cahnge type of some value from the orignal table 
            }


            return dt2;
        }

       
        public static DataTable SerchBy(string SerchKey, string Value)
        {

          
            DataTable dt = clsPeople.GetPeople();
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("PersonID");
            dt2.Columns.Add("NationalNo");
            dt2.Columns.Add("FirstName");
            dt2.Columns.Add("SecondName");
            dt2.Columns.Add("ThirdName");
            dt2.Columns.Add("LastName");
            dt2.Columns.Add("Gendar");
            dt2.Columns.Add("DateOfBirth");
            dt2.Columns.Add("Nationality");
            dt2.Columns.Add("Phone");
            dt2.Columns.Add("Email");
            foreach (DataRow row in dt.Rows)
            {
                
               
                
                if (row[SerchKey].ToString().ToLower().StartsWith( Value.ToLower()))
                {
                  
                    dt2.Rows.Add(row["PersonID"], row["NationalNo"], row["FirstName"], row["SecondName"], row["ThirdName"], row["LastName"]
                    , row["Gendar"] , row["DateOfBirth"],row["Nationality"]
                    , row["phone"], row["Email"]);
                }
            }
            return dt2;
        }

        public static clsPeople Find(int iD)
        {
            string nationalNO = "", firstName = "", secondName = "", thirdName = "", lastName = "", address = "1", phone = "1", email = "1", image = "";
            DateTime dateOfBirth = DateTime.Now;
            short gendor = 0;
            int nationalCountryID = -1;
           
            if(clsPeopleData.GetPersonByID(iD,ref nationalNO,ref firstName,ref secondName,ref thirdName,ref lastName,ref dateOfBirth,ref gendor,
                ref address,ref phone,ref email,ref nationalCountryID,ref image))
            {
                return new clsPeople(iD, nationalNO, firstName, secondName, thirdName, lastName, dateOfBirth, gendor,
                  address, phone, email, nationalCountryID, image); 
            }
            else
            {
                return null;
            }
        }

        public static clsPeople Find(string NationalNo)
        {
            string  firstName = "", secondName = "", thirdName = "", lastName = "", address = "1", phone = "1", email = "1", image = "";
            DateTime dateOfBirth = DateTime.Now;
            short gendor = 0;
            int nationalCountryID = -1,ID=-1;

            if (clsPeopleData.GetPersonByID(  ref ID,NationalNo, ref firstName, ref secondName, ref thirdName, ref lastName, ref dateOfBirth, ref gendor,
                ref address, ref phone, ref email, ref nationalCountryID, ref image))
            {
                return new clsPeople( ID,NationalNo, firstName, secondName, thirdName, lastName, dateOfBirth, gendor,
                  address, phone, email, nationalCountryID, image);
            }
            else
            {
                return null;
            }
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPeopleData.DeletePersonByPersonID(PersonID);
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPeopleData.ISPersonExist(PersonID);
        }


        public static bool IsPersonExist(string National)//to make validate on NationalNo when adding new person
        {
            return clsPeopleData.ISPersonExist(National);
        }
    }
}
