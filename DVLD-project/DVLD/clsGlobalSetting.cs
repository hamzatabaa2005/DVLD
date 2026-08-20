using Business_DVLD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD
{
    public class clsGlobalSetting
    {
       public static clsUsers User = null;

     public   clsGlobalSetting(string UserName)
        {
          User =  clsUsers.Find(UserName);  
        }

    }
}
