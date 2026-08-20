using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public  class clsDrivers
    {

        public int DriverID { set; get; }
        public int PersonID { set; get; }
        public int CreatedByUserID { set; get; }
        public DateTime CreatedDate { set; get; }

   
        public enum enMode { Add = 0, Update = 1 };
        public enMode Mode = enMode.Add;
        public clsDrivers()
        {
            DriverID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            CreatedDate = DateTime.Now;
            Mode = enMode.Add;
        }

        private clsDrivers(int DriverID, int personID, int CreatedByUserID, DateTime CreatedDate)
        {
            this.DriverID= DriverID;
          this. PersonID = personID;
          this.CreatedDate= CreatedDate;
            this.CreatedByUserID = CreatedByUserID;
         
            Mode = enMode.Update;
        }


        private bool _AddUser()
        {

            this.DriverID = clsDriversData.AddNewDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);
            return this.DriverID > -1;

        }

        private bool _Update()
        {

            return false;

        }

        public static bool DeleteUserByUserID(int ID)
        {
            return false;
        }

        //public static DataTable GetAllUsers()
        //{
        //    return clsUsersData.GetAllUsers();
        //}

        //public static DataTable GetUsers()
        //{
        //    DataTable dt = GetAllUsers();
        //    DataTable dt2 = new DataTable();
        //    dt2.Columns.Add("UserID");
        //    dt2.Columns.Add("PersonID");
        //    dt2.Columns.Add("FullName");
        //    dt2.Columns.Add("UserName");
        //    dt2.Columns.Add("IsActive", typeof(bool));


        //    clsPeople person = new clsPeople();
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        person = clsPeople.Find(Convert.ToInt32(row["PersonID"]));
        //        dt2.Rows.Add(row["UserID"], row["PersonID"], person.FirstName + person.SecondName + person.ThirdName + person.LastName, row["UserName"],
        //          row["IsActive"]);
        //    }
        //    return dt2;
        //}

        //public static DataTable SerchBy(string SerchKey, string Value)
        //{
        //    DataTable dt = GetUsers();
        //    DataTable dt2 = new DataTable();
        //    dt2.Columns.Add("UserID");
        //    dt2.Columns.Add("PersonID");
        //    dt2.Columns.Add("FullName");
        //    dt2.Columns.Add("UserName");
        //    dt2.Columns.Add("IsActive", typeof(bool));
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        if (row[SerchKey].ToString().ToLower().StartsWith(Value.ToLower()))
        //        {
        //            dt2.Rows.Add(row["UserID"], row["FullName"], row["PersonID"], row["UserName"],
        //              row["IsActive"]);
        //        }
        //    }
        //    return dt2;
        //}
        public static bool IsDriverExist(int PersonID)
        {
            return clsDriversData.ISDriverExist(PersonID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    return _AddUser();
                case enMode.Update:
                    return _Update();

            }
            return false;

        }

        public static clsDrivers Find(int PersonID)
        {

            int DriverID = -1,CreatedByUserID=-1;
            DateTime CreatedDate = DateTime.Now;
            

            if (clsDriversData.GetUserByPersomID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate))
            {
                return new clsDrivers(DriverID, PersonID, CreatedByUserID, CreatedDate);
            }
            else return null;

        }


        public static clsDrivers FindByDriverID(int DriverID)
        {

            int PersonID = -1, CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;


            if (clsDriversData.GetUserByDriverID(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))
            {
                return new clsDrivers(DriverID, PersonID, CreatedByUserID, CreatedDate);
            }
            else return null;

        }


    }
}
