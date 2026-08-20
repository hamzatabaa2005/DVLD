using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Business_DVLD
{
    public class clsInternationalLicenses
    {

          public int InternationalLicenseID { set; get; }
          public int ApplicationID { set; get; }
          public int DriverID { set; get; }
          public int  IssuedUsingLocalLicenseID { set; get; }
          public DateTime IssueDate { set; get; }
          public DateTime ExpirationDate { set; get; }
          public bool IsActive { set; get; }
        public int UserID { set; get; }

        public clsInternationalLicenses()
        {
            this.InternationalLicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1 ;
            this.IssueDate=DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = false;
            this.UserID = -1;

        }

        private clsInternationalLicenses(int internationalLicenseID, int applicationID, int driverID, int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate, bool isActive,int userID)
        {
            InternationalLicenseID = internationalLicenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
            UserID = userID;
        }


        public static clsInternationalLicenses Find(int DriverID)
        {
            int InternationalLicenseID =-1,  ApplicationID =-1, IssuedUsingLocalLicenseID = -1,UserID=-1;
            DateTime IssueDate=DateTime.Now,  ExpirationDate=DateTime.Now;
            bool IsActive=false;
            if (clsInternationalLicensesData.GetInternationalByDriverID(DriverID, ref InternationalLicenseID, ref ApplicationID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate, ref IsActive,ref UserID))
                return new clsInternationalLicenses(DriverID, InternationalLicenseID, ApplicationID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive,UserID);

                    return null;
        }


        private bool _AddInternationalLicense()
        {

            this.InternationalLicenseID = clsInternationalLicensesData.AddInternationalLicense(this.ApplicationID,this.DriverID,this.IssuedUsingLocalLicenseID,this.IssueDate,this.ExpirationDate,this.IsActive,this.UserID);
            return this.InternationalLicenseID > -1;

        }


        public static DataTable Get()
        {
            return clsInternationalLicensesData.GetInternationalLicenses();
        }

        public  bool Save()
        {
            return _AddInternationalLicense();
        }

        public static DataTable GetByDriverID(int DriverID)
        {
            return clsInternationalLicensesData.GetInternationalLicensesByDriver(DriverID);
        }


        public static bool DriverIsAlradyHaveLicense(int DriverID)
        {
            return clsInternationalLicensesData.DriverIsAlreadyhaveLicense(DriverID);
        }

    }
}
