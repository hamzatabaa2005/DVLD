using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsLicenseClasses
    {

        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }

        public short MinimumAllowedAge { get; set; }

        public short DefaultValidityLength { get; set; }

        public float ClassFees {  get; set; }
        
        private clsLicenseClasses(int LicenseClassID,string ClassNAme,string ClassDescription,short MinimumAllowedAge,short DefaultValidityLength,float ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassNAme;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
        }

        private clsLicenseClasses(string ClassName, int  LicenseClassID, string ClassDescription, short MinimumAllowedAge, short DefaultValidityLength, float ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
        }

        public static DataTable GetLicenseClasses()
        {
            return clsLicenseClassesData.GetLicenseClasses();
        }


        public static clsLicenseClasses Find(int LicenseClassID)
        {

      
            string ClassName = "", ClassDescription = "";
            short  MinimumAllowedAge = 0, DefaultValidityLength=0;
            float ClassFees = 0;

            if (clsLicenseClassesData.GetUserByID( LicenseClassID, ref  ClassName, ref  ClassDescription, ref  MinimumAllowedAge, ref  DefaultValidityLength, ref  ClassFees))
            {
                return new clsLicenseClasses(LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            }
            else return null;

        }


        public static clsLicenseClasses Find(string ClassName)
        {


            string  ClassDescription = "";
            int LicenseClassID = 0;
            short MinimumAllowedAge = 0, DefaultValidityLength = 0;
            float ClassFees = 0;

            if (clsLicenseClassesData.GetLicenseClassByName(ClassName, ref LicenseClassID, ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
            {
                return new clsLicenseClasses(ClassName, LicenseClassID, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            }
            else return null;

        }

    }
}
