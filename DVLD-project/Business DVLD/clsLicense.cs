using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsLicense
    {

        public enum enMode { Add = 0, Update = 1 };
        public enMode Mode;

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClassID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float PaidFees { get; set; }
        public bool IsActive { get; set; }
        public short IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        public clsLicense()
        {
            LicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            LicenseClassID = -1;
            IssueDate = DateTime.MinValue;
            ExpirationDate = DateTime.MinValue;
            Notes = null;
            PaidFees = 0f;
            IsActive = false;
            IssueReason = 1;
            CreatedByUserID = -1;
            this.Mode = enMode.Add;
        }

        private clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate, string Notes, float PaidFees, bool IsActive, short IssueReason, int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClassID = LicenseClassID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;
            this.Mode = enMode.Update;
        }

        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;
            DateTime IssueDate = DateTime.MinValue;
            DateTime ExpirationDate = DateTime.MinValue;
            string Notes = null;
            float PaidFees = 0f;
            bool IsActive = false;
            short IssueReason = 0;
            int CreatedByUserID = -1;

            if (LicenseData.GetLicenseByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClassID, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }


        public static clsLicense FindByApplicationID(int ApplicationID)
        {
            int LicenseID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;
            DateTime IssueDate = DateTime.MinValue;
            DateTime ExpirationDate = DateTime.MinValue;
            string Notes = null;
            float PaidFees = 0f;
            bool IsActive = false;
            short IssueReason = 0;
            int CreatedByUserID = -1;

            if (LicenseData.GetLicenseByApplicationID(ApplicationID, ref LicenseID, ref DriverID, ref LicenseClassID, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }


        public static DataTable Get(int DriverID)
        {
            return LicenseData.GetLicenseInfoBYDriver(DriverID);
        }

        private bool _Add()
        {
            this.LicenseID = LicenseData.AddLicense(
                this.ApplicationID,
                this.DriverID,
                this.LicenseClassID,
                this.IssueDate,
                this.ExpirationDate,
                this.Notes,
                this.PaidFees,
                this.IsActive,
                this.IssueReason,
                this.CreatedByUserID);

            return this.LicenseID >= 0;
        }


        public bool Save()
        {
            switch (this.Mode)
            {
                case enMode.Add:
                    return _Add();
                case enMode.Update:
                    // Update path is intentionally commented out for now
                    return false;
            }
            return false;
        }


        public static bool ISActive(int LicenseID)
        {
            return LicenseData.ISActive(LicenseID);
        }


        public static bool IsExpired(int LicenseID)
        {
            return LicenseData.IsExpired(LicenseID);
        }


        public static bool Deactivate(int LicenseID)
        {
            return LicenseData.DeactivateLicense(LicenseID);

        }

        public static bool IsLicenseExist(int LicenseID)
        {
                       return LicenseData.IsLicenseExist(LicenseID);
        }

    }
}
