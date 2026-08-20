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
    public class clsDriver_View
    {


        public static DataTable SerchBy(string SerchKey, string Value)
        {


            DataTable dt = clsDriver_View.Get();
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("DriverID");
            dt2.Columns.Add("PersonID");
            dt2.Columns.Add("NationalNo");
            dt2.Columns.Add("FullName");
            dt2.Columns.Add("CreatedDate");
            dt2.Columns.Add("NumberOfActiveLicenses");
        

            foreach (DataRow row in dt.Rows)
            {
                if (row[SerchKey].ToString().ToLower().StartsWith(Value.ToLower()))
                {

                    dt2.Rows.Add(row["DriverID"], row["PersonID"], row["NationalNo"], row["FullName"]
                    , row["CreatedDate"], row["NumberOfActiveLicenses"]);
                }
            }
            return dt2;
        }

        public static DataTable Get()
        {
            return clsDriver_ViewData.GetDriver();
        }

    }
}
