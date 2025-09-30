using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.VillageChapel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class VillageChapelBL
    {

        public static int AddVillageChapelDetails(AddVillageChapel familyViewModel)
        {
            try
            {

                string chruchName = "";

                switch (familyViewModel.ChruchName)
                {
                    case "St.JOHN THE EVANLIST CHURCH":
                        chruchName = "1";
                        break;
                    case "Chruch2":
                        chruchName = "2";
                        break;
                    case "Chruch3":
                        chruchName = "3";
                        break;
                    case "Chruch4":
                        chruchName = "4";
                        break;
                    default:
                        chruchName = "5";
                        break;

                }
                int result = ChruchServiceDBO.InsertVillageChapelDetails(familyViewModel, chruchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;

            }
        }
    }
}