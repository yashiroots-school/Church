using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Community;
using PSP.Models.Chruch.HolyCommunion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class CommunityBL
    {
        public static int AddCommunityDetails(AddComunityViewModel familyViewModel)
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
                int result = ChruchServiceDBO.InsertCommunityDetails(familyViewModel, chruchName);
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
        public static int UpdateCommunityDetails(AddComunityViewModel familyViewModel)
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
                int result = ChruchServiceDBO.UpdateCommunityDetails(familyViewModel, chruchName);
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
        public static List<ViewCommunityModel> GetCommunityDetailsListByDesignation(string chruchName, string Name)
        {
            try
            {

                List<ViewCommunityModel> baptismList = new List<ViewCommunityModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetCommunityDetailsByName(chruchName, Name);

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

        public static ViewCommunityModel MappingDBTOModelViewCommunityDetailsDetails(DataRow row)
        {

            ViewCommunityModel familyViewDetails = new ViewCommunityModel();
            familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.CommunityName = Convert.ToString(row["CommunityName"]);
            familyViewDetails.Name = Convert.ToString(row["Name"]);
            var date = Convert.ToDateTime(row["FromYear"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                familyViewDetails.FromDate = date;
            }

            date = Convert.ToDateTime(row["ToYear"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                familyViewDetails.ToDate = date;
            }
            familyViewDetails.Designation = Convert.ToString(row["Designation"]);
            return familyViewDetails;

        }

        public static AddComunityViewModel GetCommunityByID(string chruchName, int id)
        {
            try
            {

                AddComunityViewModel holyDetails = new AddComunityViewModel();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetCommunityDetailsByID(chruchName, id);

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

        public static AddComunityViewModel MappingDBTOModelViewCommunityDetailsByID(DataRow row)
        {
            AddComunityViewModel holyViewDetails = new AddComunityViewModel();
            holyViewDetails.CommunityName = Convert.ToString(row["CommunityName"]);
            holyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            holyViewDetails.Designation = Convert.ToString(row["Designation"]);
            holyViewDetails.Name = Convert.ToString(row["Name"]);
            holyViewDetails.Phoneno = Convert.ToString(row["Phoneno"]);
            holyViewDetails.Surname = Convert.ToString(row["Surname"]);
            holyViewDetails.MemberID = Convert.ToString(row["MemberID"]);
            holyViewDetails.Mailid = Convert.ToString(row["Mailid"]);
            var date = Convert.ToDateTime(row["ToYear"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                holyViewDetails.ToYearStr = date;
            }

            date = Convert.ToDateTime(row["FromYear"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                holyViewDetails.FromYearStr = date;
            }

            return holyViewDetails;

        }
    }
}