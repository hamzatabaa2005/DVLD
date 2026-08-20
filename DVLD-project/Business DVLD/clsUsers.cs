using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Deployment.Internal;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static Business_DVLD.clsPeople;

namespace Business_DVLD
{
    public class clsUsers
    {

        public int UserID { set; get; }
        public int PersonID { set; get; }
        public string UserName { set; get; }
        public string PassWord { set; get; }

        public bool IsActive { set; get; }

        public enum enMode {Add=0,Update=1 };
        public enMode Mode = enMode.Add;
        public clsUsers()
        {
            UserID = -1;
            PersonID = -1;
            UserName = "";
            PassWord = "";
            IsActive = false; 
            Mode = enMode.Add;
        }

        private clsUsers(int userID, int personID, string userName, string passWord, bool isActive )
        {
            UserID = userID;
            PersonID = personID;
            UserName = userName;
            PassWord = passWord;
            IsActive = isActive;
            Mode = enMode.Update;
        }


        private  bool _AddUser()
        {

            this.UserID = clsUsersData.AddUser(this.PersonID, this.UserName, this.PassWord, this.IsActive);
                return this.UserID > -1;

        }

        private bool _Update()
        {

            return clsUsersData.UpdateUser(this.UserID, this.PersonID, this.UserName,this.PassWord, this.IsActive);

        }

        public static bool DeleteUserByUserID(int ID )
        {
            return clsUsersData.DeleteUserByUserID(ID);
        }

        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }

        public static DataTable GetUsers()
        {
            DataTable dt = GetAllUsers();
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("UserID");
            dt2.Columns.Add("PersonID");
            dt2.Columns.Add("FullName");
            dt2.Columns.Add("UserName");
            dt2.Columns.Add("IsActive", typeof(bool));
            
           
            clsPeople person=new clsPeople();
            foreach (DataRow row in dt.Rows) {
                person = clsPeople.Find(Convert.ToInt32(row["PersonID"]));
                dt2.Rows.Add(row["UserID"], row["PersonID"],person.FirstName + person.SecondName + person.ThirdName + person.LastName, row["UserName"],
                  row["IsActive"]);
            }
            return dt2;
        }

        public static DataTable SerchBy(string SerchKey,string Value)
        {
            DataTable dt=GetUsers();
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("UserID");
            dt2.Columns.Add("PersonID");
            dt2.Columns.Add("FullName");
            dt2.Columns.Add("UserName");
            dt2.Columns.Add("IsActive", typeof(bool));
            foreach (DataRow row in dt.Rows)
            {
                if (row[SerchKey].ToString().ToLower().StartsWith(Value.ToLower()))
                {
                    dt2.Rows.Add(row["UserID"], row["FullName"],row["PersonID"],  row["UserName"],
                      row["IsActive"]);
                }
            }
            return dt2;
        }
        public static bool IsUserExist(int UserID)
        {
            return clsUsersData.IsUserExist(UserID);
        }

        public  bool Save()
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

        public static clsUsers Find(int UserID)
        {

            int PersonID = -1;
            string UserName = "", PassWord = "";
            bool IsActive = false;

            if (clsUsersData.GetUserByID(UserID, ref PersonID, ref UserName, ref PassWord, ref IsActive))
            {
                return new clsUsers(UserID, PersonID, UserName, PassWord, IsActive);
            }
            else return null;

        }
        public static clsUsers Find(string UserName)
        {
            
            int PersonID = -1,UserID=-1;
            string  PassWord = "";
            bool IsActive = false;

            if (clsUsersData.GetUserByUserName(ref UserID, ref PersonID,  UserName, ref PassWord, ref IsActive))
            {
                return new clsUsers(UserID, PersonID, UserName, PassWord, IsActive);
            }
            else return null;

        }
    }
}
