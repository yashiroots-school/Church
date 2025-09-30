using PSP.DataBaseLogic.Chruch;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class LoginBL
    {

        public static int ValidateUser(string userName, string password , string chruchName)
        {
            try
            {
                DataTable resultDT = new DataTable();


                resultDT = ChruchServiceDBO.ValidateUser(userName, password, chruchName);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    return 1;

                }

                return 0;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }

        }
    }
}