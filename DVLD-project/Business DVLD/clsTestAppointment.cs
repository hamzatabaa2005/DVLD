using DataAccess_DVLD;
using System;
using System.Data;

namespace Business_DVLD
{
    public class clsTestAppointment
    {
        public enum enMode { Add = 0, Update = 1 }
        public enMode Mode = enMode.Add;

        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }

        public clsTestAppointment()
        {
            TestAppointmentID = -1;
            TestTypeID = -1;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0f;
            CreatedByUserID = -1;
            IsLocked = false;
            Mode = enMode.Add;
        }

        private clsTestAppointment(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, float PaidFees, int CreatedByUserID, bool IsLocked)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            Mode = enMode.Update;
        }
            
        private bool _AddAppointment()
        {
            int newID = clsTestAppointmentData.AddAppointment(this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked);
            this.TestAppointmentID = newID;
            return (this.TestAppointmentID > 0);
        }

        private bool _UpdateAppointment()
        {
            return clsTestAppointmentData.UpdateAppointment(this.TestAppointmentID, this.AppointmentDate, this.PaidFees, this.IsLocked);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    return _AddAppointment();

                case enMode.Update:
                    return _UpdateAppointment();
            }
            return false;
        }

        

        public static DataTable GetAppointment(int TestType, int LocalDrivingLicenseApplicationID)
        {
            return clsTestAppointmentData.GetTestAppointment(TestType, LocalDrivingLicenseApplicationID);
        }

        public static int GetTestAppointmentID(int TestTypeID, int LocalDrivingLicenseApplicationID, bool IsLocked = false)
        {
            return clsTestAppointmentData.GetTestAppointmentID(TestTypeID, LocalDrivingLicenseApplicationID, IsLocked);
        }

        
        public static clsTestAppointment Find(int TestAppointmentID)
        {
            int TestTypeID = -1;
            int LocalDrivingLicenseApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            float PaidFees = 0f;
            int CreatedByUserID = -1;
            bool IsLocked = false;

            if (clsTestAppointmentData.GetTestAppointmentByID(TestAppointmentID, ref TestTypeID, ref LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked))
            {
                return new clsTestAppointment(TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked);
            }
            else
            {
                return null;
            }
        }

        public static bool _LoockAppointment(int TestAppointmentID)
        {
            return clsTestAppointmentData.LookAppointment(TestAppointmentID);
        }

    }
}
