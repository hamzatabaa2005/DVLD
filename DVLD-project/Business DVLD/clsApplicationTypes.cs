using DataAccess_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_DVLD
{
    public class clsApplicationTypes
    {

        public int ID { get; set; } 
        public string Title { get; set; }

        public float Fees { get; set; }

       public  clsApplicationTypes()
        {
            ID = -1;
            Title = "";
            Fees = 0;
        }
      private clsApplicationTypes(int ID,string Title,float Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
        }

        public static  clsApplicationTypes Find(int ID )
        {
            string Title = "";
            float Fees = 0;
            if(clsDataAplicationTypes.GetApplicationTypeByID(ID,ref Title,ref Fees))
            {
                return new clsApplicationTypes(ID, Title, Fees);
            }
            else
            {
               return  null;
            }
        }

        public static DataTable GetApplicationTypes()
        {
            return clsDataAplicationTypes.GetApplicationTypes();
        }

        public  bool Update()
        {
          return   clsDataAplicationTypes.Update(this.ID,this.Title,this.Fees);
        }

    }
}
