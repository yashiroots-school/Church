using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Confirmation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class ConfirmationBL
    {
        public static int AddConfirmationDetails(ConfirmationModel familyViewModel)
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
                    case "1":
                        chruchName = "1";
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
                int result = ChruchServiceDBO.InsertConfirmationDetails(familyViewModel, chruchName);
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
        public static int UpdateConfirmationDetails(ConfirmationModel familyViewModel)
        {
            try
            {

                string chruchName = "";

                switch (familyViewModel.ChruchName)
                {
                    case "St.JOHN THE EVANLIST CHURCH":
                        chruchName = "1";
                        break;
                    case "1":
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
                int result = ChruchServiceDBO.UpdateConfirmationDetails(familyViewModel, chruchName);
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
        public static List<ConfirmationModel> GetConfirmationBYName(string chruchName, string Name)
        {
            try
            {

                List<ConfirmationModel> baptismList = new List<ConfirmationModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetConfirmationDetailsByName(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewConfirmationDetails(drow));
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


        public static ConfirmationModel GetConfirmationModelByID(string chruchName, int id)
        {
            try
            {

                ConfirmationModel holyDetails = new ConfirmationModel();
                DataTable resultDTHOF = new DataTable();
                resultDTHOF = ChruchServiceDBO.GetConfirmationDetailsByID(chruchName, id);

                if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDTHOF.Rows)
                    {

                        holyDetails = MappingDBTOModelViewConfirmationDetails(drow);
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
        public static List<ConfirmationModel> GetConfirmationBY(string chruchName)
        {
            try
            {

                List<ConfirmationModel> baptismList = new List<ConfirmationModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetConfirmationDetailsBy(chruchName);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewConfirmationDetails(drow));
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

        public static ConfirmationModel MappingDBTOModelViewConfirmationDetails(DataRow row)
        {

            ConfirmationModel familyViewDetails = new ConfirmationModel();
            familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            var date = Convert.ToDateTime(row["DateofBaptism"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                familyViewDetails.DateofBaptismStr = date;
            }

            var date1 = Convert.ToDateTime(row["DateofConfirmation"]).ToShortDateString();
            if (date1 != "1/1/1900")
            {
                familyViewDetails.DateofConfirmationStr = date1;
            }

            familyViewDetails.FatherName = Convert.ToString(row["FatherName"]);
            familyViewDetails.GodFather = Convert.ToString(row["GodFather"]);
            familyViewDetails.GodMother = Convert.ToString(row["GodMother"]);
            familyViewDetails.MinisterofConfirmation = Convert.ToString(row["MinisterofConfirmation"]);
            familyViewDetails.MotherName = Convert.ToString(row["MotherName"]);
            familyViewDetails.Name = Convert.ToString(row["Name"]);
            familyViewDetails.PlaceofBaptism = Convert.ToString(row["PlaceofBaptism"]);
            familyViewDetails.PlaceofConfirmation = Convert.ToString(row["PlaceofConfirmation"]);
            familyViewDetails.Residence = Convert.ToString(row["Residence"]);
            familyViewDetails.Surname = Convert.ToString(row["Surname"]);
            familyViewDetails.gender = Convert.ToString(row["gender"]);
            familyViewDetails.No = Convert.ToString(row["No"]);
            return familyViewDetails;

        }



        public static List<ConfirmationModel> DeleteConfirmationById(string chruchName, int Id)
        {
            try
            {

                List<ConfirmationModel> baptismList = new List<ConfirmationModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.DeleteGetDataTableConfirmation(chruchName, Id);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewConfirmationDetails(drow));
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

        //public static AddMarriageView GetMarriageByID(string chruchName, int id)
        //{
        //    try
        //    {

        //        AddMarriageView holyDetails = new AddMarriageView();
        //        DataTable resultDTHOF = new DataTable();
        //        resultDTHOF = ChruchServiceDBO.GetMarriageDetailsByID(chruchName, id);

        //        if (resultDTHOF != null && resultDTHOF.Rows != null && resultDTHOF.Rows.Count > 0)
        //        {

        //            foreach (DataRow drow in resultDTHOF.Rows)
        //            {

        //                holyDetails = MappingDBTOModelViewmarriageDetailsByID(drow);
        //            }

        //        }

        //        return holyDetails;

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return null;
        //    }

        //}

        //public static AddMarriageView MappingDBTOModelViewmarriageDetailsByID(DataRow row)
        //{
        //    AddMarriageView holyViewDetails = new AddMarriageView();
        //    holyViewDetails.BrideDomicile= Convert.ToString(row["BrideDomicile"]);
        //    holyViewDetails.BrideFatherName = Convert.ToString(row["BrideFatherName"]);
        //    holyViewDetails.BrideFatherSurName = Convert.ToString(row["BrideFatherSurName"]);
        //    holyViewDetails.BridegDOBAge = Convert.ToString(row["BridegDOBAge"]);
        //    holyViewDetails.BridegroomDOBAge = Convert.ToString(row["BridegroomDOBAge"]);
        //    holyViewDetails.BridegroomDomicile = Convert.ToString(row["BridegroomDomicile"]);
        //    holyViewDetails.BridegroomFatherName = Convert.ToString(row["BridegroomFatherName"]);
        //    holyViewDetails.BridegroomFatherSurName = Convert.ToString(row["BridegroomFatherSurName"]);
        //    holyViewDetails.BridegroomMotherName = Convert.ToString(row["BridegroomMotherName"]);
        //    holyViewDetails.BridegroomMotherSurName = Convert.ToString(row["BridegroomMotherSurName"]);
        //    holyViewDetails.BridegroomName = Convert.ToString(row["BridegroomName"]);
        //    holyViewDetails.BridegroomNationality = Convert.ToString(row["BridegroomNationality"]);
        //    holyViewDetails.BridegroomOccupation = Convert.ToString(row["BridegroomOccupation"]);
        //    holyViewDetails.BridegroomReligion = Convert.ToString(row["BridegroomReligion"]);
        //    holyViewDetails.BrideMotherName = Convert.ToString(row["BrideMotherName"]);
        //    holyViewDetails.BrideMotherSurName = Convert.ToString(row["BrideMotherSurName"]);
        //    holyViewDetails.BrideName = Convert.ToString(row["BrideName"]);
        //    holyViewDetails.BrideNationality = Convert.ToString(row["BrideNationality"]);
        //    holyViewDetails.BrideOccupation = Convert.ToString(row["BrideOccupation"]);
        //    holyViewDetails.BrideReligion = Convert.ToString(row["BrideReligion"]);
        //    holyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
        //    var date = Convert.ToDateTime(row["Dateofmarriage"]).ToShortDateString();
        //    if (date != "1/1/1900")
        //    {
        //        holyViewDetails.DateofmarriageStr = date;
        //    }

        //    holyViewDetails.Marriageheldattheparishof = Convert.ToString(row["Marriageheldattheparishof"]);
        //    holyViewDetails.Placeofmarriage = Convert.ToString(row["Placeofmarriage"]);
        //    holyViewDetails.RegisterNo = Convert.ToString(row["RegisterNo"]);
        //    holyViewDetails.Surname = Convert.ToString(row["Surname"]);
        //    holyViewDetails.WitnessDomicile1 = Convert.ToString(row["WitnessDomicile1"]);
        //    holyViewDetails.WitnessDomicile2 = Convert.ToString(row["WitnessDomicile2"]);
        //    holyViewDetails.Remarks = Convert.ToString(row["Remarks"]);
        //    holyViewDetails.WitnessName1 = Convert.ToString(row["WitnessName1"]);
        //    holyViewDetails.WitnessName2 = Convert.ToString(row["WitnessName2"]);
        //    holyViewDetails.Minister = Convert.ToString(row["Minister"]);
        //    holyViewDetails.WitnessSurName1 = Convert.ToString(row["WitnessSurName1"]);
        //    holyViewDetails.WitnessSurName2 = Convert.ToString(row["WitnessSurName2"]);
        //    holyViewDetails.BSurname=Convert.ToString(row["BrideSurname"]);
        //    return holyViewDetails;

        //}
    }
}