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
    public class clsLocalDrivingLicenseApplications_View
    {
        public int ID { get; set; }
        public string ClassName { get; set; }

        public string NationalNo { get; set; }

        public string FullName { get; set; }

        public DateTime ApplicationDate { get; set; }
        public short PassedTestCount { get; set; }
        public string Status { get; set; }

        public clsLocalDrivingLicenseApplications_View()
        {

        }
        private clsLocalDrivingLicenseApplications_View(int ID, string ClassName, string NationalNo, string FullName, DateTime ApplicationDate, short PassedTestCount, string Status)
        {
            this.ID = ID;
            this.ClassName = ClassName;
            this.NationalNo = NationalNo;
            this.FullName = FullName;
            this.ApplicationDate = ApplicationDate;
            this.PassedTestCount = PassedTestCount;
            this.Status = Status;


        }



        public static DataTable SerchBy(string SerchKey, string Value)
        {


            DataTable dt = clsLocalDrivingLicenseApplications_View.Get();
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("LocalDrivingLicenseApplicationID");
            dt2.Columns.Add("ClassName");
            dt2.Columns.Add("NationalNo");
            dt2.Columns.Add("FullName");
            dt2.Columns.Add("ApplicationDate");
            dt2.Columns.Add("PassedTestCount");
            dt2.Columns.Add("Status");

            foreach (DataRow row in dt.Rows)
            {
                if (row[SerchKey].ToString().ToLower().StartsWith(Value.ToLower()))
                {

                    dt2.Rows.Add(row["LocalDrivingLicenseApplicationID"], row["ClassName"], row["NationalNo"], row["FullName"], row["ApplicationDate"]
                    , row["PassedTestCount"], row["Status"]);
                }
            }
            return dt2;
        }
        public static DataTable Get()
        {
            return clsLocalDrivingLicenseApplications_ViewData.GetLocalDrivingLicenseApplicationsData();
        }

        public static clsLocalDrivingLicenseApplications_View Find(int LocalLicenseID)
        {

            short PassedTestCount = 0;
            string ClassName = "", NationalNo = "", FullName = "", Status = "";
            DateTime ApplicationDate = DateTime.Now;



            if (clsLocalDrivingLicenseApplications_ViewData.GetLocalLicenseByID(LocalLicenseID, ref ClassName, ref NationalNo, ref FullName, ref ApplicationDate, ref PassedTestCount, ref Status))
            {
                return new clsLocalDrivingLicenseApplications_View(LocalLicenseID, ClassName, NationalNo, FullName, ApplicationDate, PassedTestCount, Status);
            }
            else return null;



        }

    }
}
