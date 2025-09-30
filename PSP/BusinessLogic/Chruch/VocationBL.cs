using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch.Parish;
using PSP.Models.Chruch.Vocation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class VocationBL
    {
        public static int AddVocationModelDetails(VocationModel familyViewModel)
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
                int result = ChruchServiceDBO.InsertVocationDetails(familyViewModel, chruchName);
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
        public static int UpdateVocationModelDetails(VocationModel familyViewModel)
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
                int result = ChruchServiceDBO.UpdateVocationDetails(familyViewModel, chruchName);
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

        internal static int UpdateVocationModelDetails(SettingsModel userInfo)
        {
            throw new NotImplementedException();
        }

        public static List<VocationModel> GetVocationByName(string chruchName, string Name)
        {
            try
            {

                List<VocationModel> baptismList = new List<VocationModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetVocationDetailsByName(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewCommunityDetailsDetails(drow));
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

        internal static int UpdateParishModelDetails(AddParishViewModel parishInfo)
        {
            throw new NotImplementedException();
        }

        public static List<VocationModel> GetVocationByDiocese(string chruchName, string Name)
        {
            try
            {

                List<VocationModel> baptismList = new List<VocationModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetVocationByDiocese(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewCommunityDetailsDetails(drow));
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


        public static List<VocationModel> GetVocationByCongregation(string chruchName, string Name)
        {
            try
            {

                List<VocationModel> baptismList = new List<VocationModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetVocationByCongregation(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewCommunityDetailsDetails(drow));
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


        public static VocationModel MappingDBTOModelViewCommunityDetailsDetails(DataRow row)
        {

            VocationModel familyViewDetails = new VocationModel();
            familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.Name = Convert.ToString(row["Name"]);
            familyViewDetails.NameoftheCongregation = Convert.ToString(row["NameoftheCongregation"]);
            familyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            familyViewDetails.NameoftheDiocese = Convert.ToString(row["NameoftheDiocese"]);
            familyViewDetails.Novice = Convert.ToString(row["Novice"]);
            familyViewDetails.PrefixName = Convert.ToString(row["PrefixName"]);           
            return familyViewDetails;

        }

        public static VocationModel GetVocationModelByID(string chruchName, int id)
        {
            try
            {

                VocationModel holyDetails = new VocationModel();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetVocationDetailsByID(chruchName, id);

                if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDTHOF.Rows)
                    {

                        holyDetails = MappingDBTOModelViewCommunityDetailsByID(drow);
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

        public static VocationModel MappingDBTOModelViewCommunityDetailsByID(DataRow row)
        {
            VocationModel holyViewDetails = new VocationModel();
            holyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            holyViewDetails.ID = Convert.ToInt32(row["ID"]);
            holyViewDetails.Name = Convert.ToString(row["Name"]);
            holyViewDetails.NameoftheCongregation = Convert.ToString(row["NameoftheCongregation"]);
            holyViewDetails.NameoftheDiocese = Convert.ToString(row["NameoftheDiocese"]);
            holyViewDetails.Novice = Convert.ToString(row["Novice"]);
            holyViewDetails.PrefixName = Convert.ToString(row["PrefixName"]);
            return holyViewDetails;

        }

    }
}