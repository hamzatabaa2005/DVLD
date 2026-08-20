using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsLocalDrivingLicenseApplications
    {

        public int LocalDrivingLicenseApplicationsID {  get; set; }
      public int ApplicationID {  get; set; }
        public int LicenseClassID { get; set; }

        public enum enMode {Add=0,Update=1 };
        public enMode Mode;

        public clsLocalDrivingLicenseApplications()
        {
       this.LocalDrivingLicenseApplicationsID = -1;
            this.ApplicationID = -1;
            this.LicenseClassID = -1;
            this.Mode = enMode.Add;

        }

        private clsLocalDrivingLicenseApplications(int LocalDrivingLicenseApplicationsID,int ApplicationID,int LicenseClassID)
        {
            this.LocalDrivingLicenseApplicationsID= LocalDrivingLicenseApplicationsID;
           this.ApplicationID=ApplicationID;
            this.LicenseClassID=LicenseClassID;
            this.Mode = enMode.Update;
        }

        private bool _Add()
        {
            this.LocalDrivingLicenseApplicationsID = clsLocalDrivingLicenseApplicationsData.AddLocalDrivingLicenseApplicationsData(this.ApplicationID,this.LicenseClassID);
            return this.LocalDrivingLicenseApplicationsID >= 0;
        }

        private bool _Update()
        {
            return clsLocalDrivingLicenseApplicationsData.Update(this.ApplicationID, this.LicenseClassID);
        }

        public static clsLocalDrivingLicenseApplications Find(int LocalLicenseID)
        {

            int ApplicationID = -1,LicenseClassID=-1;
          

            if (clsLocalDrivingLicenseApplicationsData.GetLocalLicenseByID(LocalLicenseID,ref ApplicationID,ref LicenseClassID))
            {
                return new clsLocalDrivingLicenseApplications(LocalLicenseID,ApplicationID,LicenseClassID);
            }
            else return null;

        }

    

        public  bool Save()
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

        public static int HasSameApp(int PersonID,int LicenseClassID)
        {
            return clsLocalDrivingLicenseApplicationsData.HasSameApp(PersonID, LicenseClassID);
        }

        public static bool DeleteApplicationByID(int ID )
        {
            return clsLocalDrivingLicenseApplicationsData.DeleteApplicationByID(ID);
        }


  

    }

}
