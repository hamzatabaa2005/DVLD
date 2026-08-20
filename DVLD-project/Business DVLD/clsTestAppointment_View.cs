using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsTestAppointment_View
    {

        public int TestAppointmentID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public string TestTypeTitle { get; set; }
        public string ClassName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public bool IsLocked { get; set; }
        public float PaidFees { get; set; }
        public string FullName { get; set; }

        public clsTestAppointment_View()
        {
            TestAppointmentID = -1;
            LocalDrivingLicenseApplicationID = -1;
            TestTypeTitle = "";
            ClassName = "";
            AppointmentDate = DateTime.Now;
            IsLocked = false;
            PaidFees = 0;
            FullName = "";
        }

        private clsTestAppointment_View(int TestAppointmentID, int LocalDrivingLicenseApplicationID, string TestTypeTitle, string ClassName, DateTime AppointmentDate, bool IsLocked, float PaidFees, string FullName)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.TestTypeTitle = TestTypeTitle;
            this.ClassName = ClassName;
            this.AppointmentDate = AppointmentDate;
            this.IsLocked = IsLocked;
            this.PaidFees = PaidFees;
            this.FullName = FullName;
        }

       
        public static clsTestAppointment_View Find(int TestAppointmentID)
        {
            int LocalDrivingLicenseApplicationID = -1;
            string TestTypeTitle = "";
            string ClassName = "";
            DateTime AppointmentDate = DateTime.Now;
            bool IsLocked = false;
            float PaidFees = 0f;
            string FullName = "";

            if (clsTestAppointments_ViewData.FindAppointmentTest(TestAppointmentID, ref LocalDrivingLicenseApplicationID, ref TestTypeTitle, ref ClassName, ref AppointmentDate, ref IsLocked, ref PaidFees, ref FullName))
            {
                return new clsTestAppointment_View(TestAppointmentID, LocalDrivingLicenseApplicationID, TestTypeTitle, ClassName, AppointmentDate, IsLocked, PaidFees, FullName);
            }
            else
            {
                return null;
            }
        }

        public static clsTestAppointment_View FindByLocalID(int LocalDrivingLicenseApplicationID)
        {
            int TestAppointmentID = -1;
            string TestTypeTitle = "";
            string ClassName = "";
            DateTime AppointmentDate = DateTime.Now;
            bool IsLocked = false;
            float PaidFees = 0f;
            string FullName = "";

            if (DataAccess_DVLD.clsTestAppointments_ViewData.FindAppointmentTestByLocalID(LocalDrivingLicenseApplicationID,
                ref TestAppointmentID, ref TestTypeTitle, ref ClassName, ref AppointmentDate, ref IsLocked, ref PaidFees, ref FullName))
            {
                return new clsTestAppointment_View(TestAppointmentID, LocalDrivingLicenseApplicationID, TestTypeTitle, ClassName, AppointmentDate, IsLocked, PaidFees, FullName);
            }
            else
            {
                return null;
            }

        }

        }
}
