using DataAccess_DVLD;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsDetainedLicenses
    {

        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public float FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public int ReleaseApplicationID { get; set; }

        public enum enMode { Add = 0, Update = 1 };
        public enMode Mode = enMode.Add;
        public clsDetainedLicenses()
        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleaseDate = DateTime.Now;
            this.ReleasedByUserID = -1;
            this.ReleaseApplicationID = -1;
            this. Mode = enMode.Add;
        }

        private clsDetainedLicenses(int detainID, int licenseID, DateTime detainDate, float fineFees, int createdByUserID, bool isReleased, DateTime releaseDate, int releasedByUserID, int releaseApplicationID)
        {
            this.DetainID = detainID;
            this.LicenseID = licenseID;
            this.DetainDate = detainDate;
            this.FineFees = fineFees;
            this.CreatedByUserID = createdByUserID;
            this.IsReleased = isReleased;
            this.ReleaseDate = releaseDate;
            this.ReleasedByUserID = releasedByUserID;
            this.ReleaseApplicationID = releaseApplicationID;
            this.Mode = enMode.Update;
        }

        private bool _AddDetain()
        {
            this.DetainID = clsDetainedLicensesData.AddDetain(this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
            return this.DetainID > 0;
        }

        private bool _UpdateDetain()
        {
            return clsDetainedLicensesData.UpdateDetain(this.DetainID ,this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.Add:
                    return _AddDetain();
                case enMode.Update:
                    return _UpdateDetain();

            }
            return false;
        }

        public static bool ISDetained(int LicenseID)
        {
            return clsDetainedLicensesData.ISDetained(LicenseID);
        }

        public static DataTable GetDetained()
        {
            return clsDetainedLicensesData.GetDetained();


        }


        public static clsDetainedLicenses Find(int DetainID)
        {
            int LicenseID = -1 , CreatedByUserID=-1, ReleasedByUserID=-1, ReleaseApplicationID=-1;
            DateTime DetainDate = DateTime.Now, ReleaseDate = DateTime.Now;
            float FineFees = 0;
            bool IsReleased = false;
         if(clsDetainedLicensesData.GetDetainedByID(DetainID, ref LicenseID,ref DetainDate,ref FineFees,ref CreatedByUserID, ref IsReleased,ref ReleaseDate,ref ReleasedByUserID,ref ReleaseApplicationID))
            {
                return new clsDetainedLicenses(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID); 
            }
            return null;
        }

        public static clsDetainedLicenses FindbyLicenseID(int LicenseID)
        {
            int DetainID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
            DateTime DetainDate = DateTime.Now, ReleaseDate = DateTime.Now;
            float FineFees = 0;
            bool IsReleased = false;
            if (clsDetainedLicensesData.GetDetainedByLicenseID(LicenseID, ref DetainID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicenses(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            return null;
        }
    }
}
