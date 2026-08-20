using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsTestType
    {
        public int ID { set; get; }
        public string Title { set; get; }
        public string Description { set; get; }
        public float Fees { set; get; }

        public clsTestType()
        {
            this.ID = -1;
            this.Title = "";
            this.Description = "";
            this.Fees = 0;
        }

        private clsTestType(int ID , string Title,string Description,float Fees)
        {
            this.ID=ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
        }

        public static clsTestType Find(int ID)
        {
            string Title = "",Description="";
            float Fees = 0;
            if (clsTestTypesData.GetTestTypesByID(ID, ref Title,ref Description, ref Fees))
            {
                return new clsTestType(ID, Title,Description, Fees);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetTestTypes()
        {
            return clsTestTypesData.GetTestTypes();
        }

        public bool Update()
        {
            return clsTestTypesData.Update(this.ID, this.Title,this.Description, this.Fees);
        }

    }

}
