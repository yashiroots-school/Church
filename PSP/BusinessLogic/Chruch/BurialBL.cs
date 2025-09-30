using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Burial;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace PSP.BusinessLogic.Chruch
{
    public class BurialBL
    {
        public static int AddBurialDetails(AddBurialViewModel burialModel)
        {
            try
            {
                string chruchName = "";

                switch (burialModel.ChruchName)
                {
                    case "St.JOHN THE EVANLIST CHURCH":
                        chruchName = "1";
                        break;
                    case "St.JOHN THE EVANGELIST CHURCH":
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
                int result = ChruchServiceDBO.InsertBurialDetails(burialModel, chruchName);
                if (result > 0)
                {
                    return 1;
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

        public static List<ViewBurialModel> GetBurialDetailsListByNo(string chruchName, string No)
        {
            try
            {

                List<ViewBurialModel> baptismList = new List<ViewBurialModel>();
                DataTable resultDT = new DataTable();
                resultDT = ChruchServiceDBO.GetBurialDetailsByNo(chruchName, No);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewBurialDetails(drow));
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

        public static List<ViewBurialModel> GetBurialDetailsListByName(string chruchName, string Name)
        {
            try
            {

                List<ViewBurialModel> baptismList = new List<ViewBurialModel>();
                DataTable resultDT = new DataTable();


                resultDT = ChruchServiceDBO.GetBurialDetailsByName(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewBurialDetails(drow));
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
        public static List<ViewBurialModel> GetAllBurialDetails(string chruchName, string Name, string placeofBirth, string DateofBurial, string DateofDeath, string placeofBurial)
        {
            try
            {

                List<ViewBurialModel> baptismList = new List<ViewBurialModel>();
                DataTable resultDT = new DataTable();


                resultDT = ChruchServiceDBO.GetAllBurialDetails(chruchName, Name, placeofBirth, DateofBurial, DateofDeath, placeofBurial);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewBurialDetails(drow));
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

        public static ViewBurialModel MappingDBTOModelViewBurialDetails(DataRow row)
        {

            ViewBurialModel burialViewDetails = new ViewBurialModel();
            burialViewDetails.ID = Convert.ToInt16(row["ID"]);
            if (row["DateOfBurial"] != null)
            {
                var date = Convert.ToDateTime(row["DateOfBurial"]).ToShortDateString();
                if (date != "1/1/1900")
                {
                    burialViewDetails.DateOfBurial = Convert.ToString(date);
                }
            }
            if (row["DateOfDeath"] != null)
            {
                var date1 = Convert.ToDateTime(row["DateOfDeath"]).ToShortDateString();
                if (date1 != "1/1/1900")
                {
                    burialViewDetails.DateOfDeath = Convert.ToString(date1);
                }
            }

            burialViewDetails.Name = Convert.ToString(row["Name"]);
            burialViewDetails.Sex = Convert.ToString(row["Sex"]);
            burialViewDetails.PlaceOfBurial = Convert.ToString(row["PlaceOfBurial"]);
            burialViewDetails.PlaceOfBirth = Convert.ToString(row["PlaceOfBirth"]);
            burialViewDetails.BillId = Convert.ToString(row["BillId"]);
            burialViewDetails.No = Convert.ToString(row["No"]);
            return burialViewDetails;

        }

        public static AddBurialViewModel GetBurialByID(string chruchName, int id)
        {
            try
            {

                AddBurialViewModel baptismList = new AddBurialViewModel();
                DataTable resultDT = new DataTable();
                resultDT = ChruchServiceDBO.GetBurialDetailsByID(chruchName, id);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        return MappingDBTOModelViewBurialDetailsByID(drow);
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

        public static AddBurialViewModel MappingDBTOModelViewBurialDetailsByID(DataRow row)
        {

            AddBurialViewModel burialViewDetails = new AddBurialViewModel();
            burialViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            burialViewDetails.Age = Convert.ToString(row["Age"]);

            var date = Convert.ToDateTime(row["DateOfBurial"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                burialViewDetails.DateOfBurial = Convert.ToDateTime(row["DateOfBurial"]);
                burialViewDetails.DateOfBurialStr = date;
            }
            var date1 = Convert.ToDateTime(row["DateOfDeath"]).ToShortDateString();
            if (date1 != "1/1/1900")
            {
                burialViewDetails.DateOfDeath = Convert.ToDateTime(date1);
                burialViewDetails.DateOfDeathStr = date1;
            }

            burialViewDetails.Cemetery = Convert.ToString(row["Cemetery"]);
            burialViewDetails.Community = Convert.ToString(row["Community"]);
            burialViewDetails.FatherName = Convert.ToString(row["FatherName"]);
            burialViewDetails.Minister = Convert.ToString(row["Minister"]);
            burialViewDetails.MotherName = Convert.ToString(row["MotherName"]);
            burialViewDetails.Name = Convert.ToString(row["Name"]);
            burialViewDetails.No = Convert.ToString(row["No"]);
            burialViewDetails.ParishPrist = Convert.ToString(row["ParishPrist"]);
            burialViewDetails.PartnerName = Convert.ToString(row["PartnerName"]);
            burialViewDetails.Remarks = Convert.ToString(row["Remarks"]);
            burialViewDetails.Residence = Convert.ToString(row["Residence"]);
            burialViewDetails.Sex = Convert.ToString(row["Sex"]);
            burialViewDetails.PlaceOfBirth = Convert.ToString(row["PlaceOfBirth"]);
            burialViewDetails.PlaceOfBurial = Convert.ToString(row["PlaceOfBurial"]);
            burialViewDetails.Profession = Convert.ToString(row["Profession"]);
            burialViewDetails.FamilyNoInParishReg = Convert.ToString(row["FamilyNoInParishReg"]);
            burialViewDetails.ParishDioOfOrigin = Convert.ToString(row["ParishDioOfOrigin"]);
            burialViewDetails.Confession = Convert.ToString(row["Confession"]);
            burialViewDetails.HolyCommunion = Convert.ToString(row["HolyCommunion"]);
            burialViewDetails.AnointingOfSick = Convert.ToString(row["AnointingOfSick"]);
            burialViewDetails.CauseOfDeath = Convert.ToString(row["CauseOfDeath"]);



            return burialViewDetails;

        }

        public static int UpdateBurialDetails(AddBurialViewModel baptismViewModel, int ID)
        {
            try
            {


                string chruchName = "";

                switch (baptismViewModel.ChruchName)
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
                int result = ChruchServiceDBO.UpdateBurialDetails(baptismViewModel, ID, chruchName);
                if (result > 0)
                {
                    return 1;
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

        public static List<ViewBurialModel> DeleteBurialBuID(string chruchName, int  id)
        {
            try
            {

                List<ViewBurialModel> baptismList = new List<ViewBurialModel>();
                DataTable resultDT = new DataTable();
                
                resultDT = ChruchServiceDBO.DeleteGetDataTableBurial(chruchName, id);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewBurialDetails(drow));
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

    }
}