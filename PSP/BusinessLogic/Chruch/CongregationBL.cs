using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Congregation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class CongregationBL
    {

        public static int AddCongregationModuleModelDetails(CongregationModule familyViewModel)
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
                int result = ChruchServiceDBO.InsertCongregationDetails(familyViewModel, chruchName);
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
        public static int UpdateCongregationModuleModelDetails(CongregationModule familyViewModel)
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
                int result = ChruchServiceDBO.UpdateCongregationDetails(familyViewModel, chruchName);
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
        public static List<CongregationModule> GetCongregationModuleByName(string chruchName, string Name)
        {
            try
            {

                List<CongregationModule> baptismList = new List<CongregationModule>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetCongregationDetailsByName(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewCongregationDetailsDetails(drow));
                    }

                }

                return baptismList;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }

        }

        public static List<CongregationModule> GetCongregationModuleByCommunity(string chruchName, string Name)
        {
            try
            {

                List<CongregationModule> baptismList = new List<CongregationModule>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetCongregationDetailsByCommunity(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewCongregationDetailsDetails(drow));
                    }

                }

                return baptismList;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }

        }

        
        public static CongregationModule MappingDBTOModelViewCongregationDetailsDetails(DataRow row)
        {

            CongregationModule familyViewDetails = new CongregationModule();
            familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.Name = Convert.ToString(row["Name"]);
            familyViewDetails.CommunityName = Convert.ToString(row["CommunityName"]);
            familyViewDetails.PhoneNo = Convert.ToString(row["PhoneNo"]);
            familyViewDetails.PrefixName = Convert.ToString(row["PrefixName"]);
            familyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            return familyViewDetails;

        }

        public static CongregationModule GetCongregationModelByID(string chruchName, int id)
        {
            try
            {

                CongregationModule holyDetails = new CongregationModule();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetCongregationDetailsByID(chruchName, id);

                if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDTHOF.Rows)
                    {

                        holyDetails = MappingDBTOModelViewCongregationDetailsDetails(drow);
                    }

                }

                return holyDetails;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }

        }

    }
}