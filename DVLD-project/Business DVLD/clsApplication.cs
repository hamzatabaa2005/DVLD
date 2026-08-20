using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsApplication
    {

        public enum enMode {Add=0,Update=1};
        public enMode Mode = enMode.Add;

        public int ApplicationID {  get; set; } 
        public int PersonID {  get; set; }
        public DateTime Date { get; set; }
        public int ApplicationTypeID { get; set; }
        public int Status {  get; set; }
        public DateTime LastStatusaDate { get; set; }

        public float Fees {  get; set; }
        public int UserID {  get; set; }

       
        public clsApplication()
        {
            this.ApplicationID = -1;
            this.PersonID = -1;
            this.Date = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.Status = 1;
            this.LastStatusaDate = DateTime.Now;
            this.Fees = 0;
            this.UserID = -1;
            this.Mode = enMode.Add;

        }
        private clsApplication(int ApplicationID,int PersonID,DateTime Date,int ApplicationType,int Status,DateTime LastStatusDate,float Fees,int UserID)
        {
            this.ApplicationID = ApplicationID;
            this.PersonID = PersonID;
            this.Date = Date;
            this.ApplicationTypeID = ApplicationType;
            this.Status = Status;
            this.LastStatusaDate = LastStatusDate;
            this.Fees = Fees;
            this.UserID = UserID;
            this.Mode = enMode.Update;
        }


        private bool _Add()
        {
            this.ApplicationID = clsApplicationData.AddApplication(this.PersonID, this.Date, this.ApplicationTypeID, this.Status, this.LastStatusaDate, this.Fees, this.UserID);
            return this.ApplicationID >= 0;
        }

       private bool _Update ()
        {
            return clsApplicationData.Update(this.ApplicationID, this.PersonID, this.Date, this.ApplicationTypeID, this.Status, this.LastStatusaDate, this.Fees, this.UserID);
        }


        public static bool UpdateStatus(int ApplicationID,short Status)
        {
            return clsApplicationData.UpdateStatus(ApplicationID,Status);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    return _Add();
               case enMode.Update:
                    return _Update();

            }
            return false;

        }

        public static bool DeleteApplicationByID(int ID )
        {
            return clsApplicationData.DeleteApplicationByID( ID);
        }

        public static clsApplication Find(int ID )
        {
            int PersonID = -1, ApplicationType = -1, Status = -1, UserID = -1;
            DateTime ApplicationDate=DateTime.Now, LastDate=DateTime.Now;
            float PaidFees = 0;
            if (clsApplicationData.GetApplicationByID(ID,ref PersonID,ref ApplicationDate,ref ApplicationType,ref Status,ref LastDate,ref PaidFees,ref UserID))
            {
                return new clsApplication(ID, PersonID, ApplicationDate, ApplicationType, Status, LastDate, PaidFees, UserID);
            }
            return null;    
        }

    }
}
