using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Village;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class VillageBL
    {

        public static int AddVillageDetails(VillageModule familyViewModel)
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
                int result = ChruchServiceDBO.InsertVillageDetails(familyViewModel, chruchName);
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
        public static int UpdateVillageDetails(VillageModule familyViewModel)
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
                int result = ChruchServiceDBO.UpdateVillageDetails(familyViewModel, chruchName);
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
        public static List<VillageModule> GetPSPVillageByIDNO(string chruchName, string Name)
        {
            try
            {

                List<VillageModule> baptismList = new List<VillageModule>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetVillageDetailsByIDNo(chruchName, Name);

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

        public static List<VillageModule> GetPSPVillageByName(string chruchName, string Name)
        {
            try
            {

                List<VillageModule> baptismList = new List<VillageModule>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetVillageDetailsByName(chruchName, Name);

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
        public static VillageModule MappingDBTOModelViewCommunityDetailsDetails(DataRow row)
        {

            VillageModule familyViewDetails = new VillageModule();
            familyViewDetails.Id = Convert.ToInt16(row["ID"]);
            familyViewDetails.Idno = Convert.ToString(row["Idno"]);
            familyViewDetails.CatGroup = Convert.ToString(row["CatGroup"]);            
            familyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            familyViewDetails.FatherName = Convert.ToString(row["FatherName"]);
            familyViewDetails.Headoffamilyname = Convert.ToString(row["Headoffamilyname"]);
            familyViewDetails.MotherName = Convert.ToString(row["MotherName"]);
            familyViewDetails.NoofFemaleChildren = Convert.ToString(row["NoofFemaleChildren"]);
            familyViewDetails.NoofMaleChildren = Convert.ToString(row["NoofMaleChildren"]);
            familyViewDetails.OtherMembers = Convert.ToString(row["OtherMembers"]);
            familyViewDetails.VillageName = Convert.ToString(row["VillageName"]);
            return familyViewDetails;

        }

        public static VillageModule GetVillageByID(string chruchName, int id)
        {
            try
            {

                VillageModule holyDetails = new VillageModule();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetVillageDetailsByID(chruchName, id);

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

        public static VillageModule MappingDBTOModelViewCommunityDetailsByID(DataRow row)
        {
            VillageModule holyViewDetails = new VillageModule();
            holyViewDetails.CatGroup = Convert.ToString(row["CatGroup"]);
            holyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            holyViewDetails.FatherName = Convert.ToString(row["FatherName"]);
            holyViewDetails.Headoffamilyname = Convert.ToString(row["Headoffamilyname"]);
            holyViewDetails.Id = Convert.ToInt32(row["Id"]);
            holyViewDetails.Idno = Convert.ToString(row["Idno"]);
            holyViewDetails.MotherName = Convert.ToString(row["MotherName"]);
            holyViewDetails.NoofFemaleChildren = Convert.ToString(row["NoofFemaleChildren"]);
            holyViewDetails.NoofMaleChildren = Convert.ToString(row["NoofMaleChildren"]);
            holyViewDetails.OtherMembers = Convert.ToString(row["OtherMembers"]);
            holyViewDetails.Sex = Convert.ToString(row["Sex"]);
            holyViewDetails.VillageName = Convert.ToString(row["VillageName"]);

            return holyViewDetails;

        }



    }
}