using DataAccess_DVLD;
using System;

namespace Business_DVLD
{
    public class clsTests
    {
        public enum enMode { Add = 0, Update = 1 };
        public enMode Mode = enMode.Add;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        public clsTests()
        {
            TestID = -1;
            TestAppointmentID = -1;
            TestResult = false;
            Notes = "";
            CreatedByUserID = -1;
            Mode = enMode.Add;
        }

        private bool _AddTest()
        {
            int newID = clsTestsData.AddTest(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
            this.TestID = newID;
            return (this.TestID > 0);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    return _AddTest();

                case enMode.Update:
                    // Update not implemented for now
                    return false;
            }
            return false;
        }
    }
}
