using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess_DVLD;
namespace Business_DVLD
{
    public class clsCountry
    {

        public int ID { set; get; }
        public string Name { set; get; }

        

        private clsCountry(int iD, string name)
        {
            ID = iD;
            Name = name;
            
        }

        public static DataTable GetAllCountry()
        {
            return clsCountryData.GetAllCountry();
        }


        public static clsCountry Find(int id)
        {
            string Name="";
            if (clsCountryData.GetCountryByID(id, ref Name))
            {
                return new clsCountry(id, Name);
            }
            else return null;
        }

    }


}
