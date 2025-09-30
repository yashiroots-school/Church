using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Baptism;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace PSP.BusinessLogic.Chruch
{
    public class BaptismBL
    {

        public static int AddBaptism(XElement baptismDetails, string chruchName)
        {
            try
            {
                return ChruchServiceDBO.InsertBaptismDetails(baptismDetails, chruchName);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static int AddBaptismDetails(AddBaptismViewModel baptismViewModel)
        {
            try
            {
                XElement baptismDetails = new XElement("baptismDetails",
                    new XElement("Age", string.IsNullOrWhiteSpace(baptismViewModel.Age) ? "" : baptismViewModel.Age.Replace("'", "''")),
                    new XElement("ChruchName", string.IsNullOrWhiteSpace(baptismViewModel.ChruchName) ? "" : baptismViewModel.ChruchName.Replace("'", "''")),
                    new XElement("DOB", baptismViewModel.DOB == DateTime.MinValue ? "" : baptismViewModel.DOB.ToString("yyyy-MM-dd").Replace("'", "''")),
                    new XElement("DOBaptism", baptismViewModel.DOBaptism == DateTime.MinValue ? "" : baptismViewModel.DOBaptism.ToString("yyyy-MM-dd").Replace("'", "''")),
                    new XElement("Domicile", string.IsNullOrWhiteSpace(baptismViewModel.Domicile) ? "" : baptismViewModel.Domicile.Replace("'", "''")),
                    new XElement("FatherName", string.IsNullOrWhiteSpace(baptismViewModel.FatherName) ? "" : baptismViewModel.FatherName.Replace("'", "''")),
                    new XElement("Sakrament", string.IsNullOrWhiteSpace(baptismViewModel.Sakrament) ? "" : baptismViewModel.Sakrament.Replace("'", "''")),
                    new XElement("GodFather", string.IsNullOrWhiteSpace(baptismViewModel.GodFather) ? "" : baptismViewModel.GodFather.Replace("'", "''")),
                    new XElement("GodMother", string.IsNullOrWhiteSpace(baptismViewModel.GodMother) ? "" : baptismViewModel.GodMother.Replace("'", "''")),
                    new XElement("Minister", string.IsNullOrWhiteSpace(baptismViewModel.Minister) ? "" : baptismViewModel.Minister.Replace("'", "''")),
                    new XElement("MotherName", string.IsNullOrWhiteSpace(baptismViewModel.MotherName) ? "" : baptismViewModel.MotherName.Replace("'", "''")),
                    new XElement("MotherSurName", string.IsNullOrWhiteSpace(baptismViewModel.MotherSurName) ? "" : baptismViewModel.MotherSurName.Replace("'", "''")),
                    new XElement("Name", string.IsNullOrWhiteSpace(baptismViewModel.Name) ? "" : baptismViewModel.Name.Replace("'", "''")),
                    new XElement("Nationality", string.IsNullOrWhiteSpace(baptismViewModel.Nationality) ? "" : baptismViewModel.Nationality.Replace("'", "''")),
                    new XElement("No", string.IsNullOrWhiteSpace(baptismViewModel.No) ? "" : baptismViewModel.No.Replace("'", "''")),
                    new XElement("Occupation", string.IsNullOrWhiteSpace(baptismViewModel.Occupation) ? "" : baptismViewModel.Occupation.Replace("'", "''")),
                    new XElement("PlaceofBaptism", string.IsNullOrWhiteSpace(baptismViewModel.PlaceofBaptism) ? "" : baptismViewModel.PlaceofBaptism.Replace("'", "''")),
                    new XElement("PlaceOfBirth", string.IsNullOrWhiteSpace(baptismViewModel.PlaceOfBirth) ? "" : baptismViewModel.PlaceOfBirth.Replace("'", "''")),
                    new XElement("Remark", string.IsNullOrWhiteSpace(baptismViewModel.Remark) ? "" : baptismViewModel.Remark.Replace("'", "''")),
                    new XElement("BaptimalName", string.IsNullOrWhiteSpace(baptismViewModel.BaptimalName) ? "" : baptismViewModel.BaptimalName.Replace("'", "''")),
                    new XElement("GodMotherParish", string.IsNullOrWhiteSpace(baptismViewModel.GodMotherParish) ? "" : baptismViewModel.GodMotherParish.Replace("'", "''")),
                    new XElement("GodFatherParish", string.IsNullOrWhiteSpace(baptismViewModel.GodFatherParish) ? "" : baptismViewModel.GodFatherParish.Replace("'", "''")),
                    new XElement("NameOfParishPrisest", string.IsNullOrWhiteSpace(baptismViewModel.NameOfParishPrisest) ? "" : baptismViewModel.NameOfParishPrisest.Replace("'", "''")),
                    new XElement("SignOfPrisest", string.IsNullOrWhiteSpace(baptismViewModel.SignOfPrisest) ? "" : baptismViewModel.SignOfPrisest.Replace("'", "''")),
                    new XElement("Sex", string.IsNullOrWhiteSpace(baptismViewModel.Sex) ? "" : baptismViewModel.Sex.Replace("'", "''")),
                    new XElement("MotherTongue", string.IsNullOrWhiteSpace(baptismViewModel.MotherTongue) ? "" : baptismViewModel.MotherTongue.Replace("'", "''")),
                    new XElement("FamilyNumber", string.IsNullOrWhiteSpace(baptismViewModel.FamilyNumber) ? "" : baptismViewModel.FamilyNumber.Replace("'", "''")),
                    new XElement("ZoneName", string.IsNullOrWhiteSpace(baptismViewModel.ZoneName) ? "" : baptismViewModel.ZoneName.Replace("'", "''")),        // Added
                    new XElement("ZoneCode", string.IsNullOrWhiteSpace(baptismViewModel.ZoneCode) ? "" : baptismViewModel.ZoneCode.Replace("'", "''")),        // Added
                    new XElement("ZonePatron", string.IsNullOrWhiteSpace(baptismViewModel.ZonePatron) ? "" : baptismViewModel.ZonePatron.Replace("'", "''")),
                    new XElement("Remark2", string.IsNullOrWhiteSpace(baptismViewModel.Remark2) ? "" : baptismViewModel.Remark2.Replace("'", "''")),  // Adde
                    new XElement("MOD", baptismViewModel.MOD == DateTime.MinValue ? "" : baptismViewModel.MOD.ToString("yyyy-MM-dd").Replace("'", "''")),
                    new XElement("PlaceMarriage", string.IsNullOrWhiteSpace(baptismViewModel.PlaceMarriage) ? "" : baptismViewModel.PlaceMarriage.Replace("'", "''"))
                );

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

                int result = ChruchServiceDBO.InsertBaptismDetails(baptismDetails, chruchName);
                if (result > 0 || result == -1)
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

        public static int NewBaptismDetails(BaptismRecord baptismData)
        {
            try
            {
                // Create an XElement from the BaptismRecord model
                XElement baptismDetails = new XElement("c",
                    new XElement("chruchName", string.IsNullOrWhiteSpace(baptismData.chruchName) ? "" : baptismData.chruchName.Replace("'", "''")),
                    new XElement("RegBaptismNo", string.IsNullOrWhiteSpace(baptismData.RegBaptismNo) ? "" : baptismData.RegBaptismNo.Replace("'", "''")),
                    new XElement("PlaceofBaptism", string.IsNullOrWhiteSpace(baptismData.PlaceofBaptism) ? "" : baptismData.PlaceofBaptism.Replace("'", "''")),
                    new XElement("DateofBaptism", baptismData.DateofBaptism.HasValue ? baptismData.DateofBaptism.Value.ToString("yyyy-MM-dd").Replace("'", "''") : ""),
                    new XElement("BaptismCountry", string.IsNullOrWhiteSpace(baptismData.BaptismCountry) ? "" : baptismData.BaptismCountry.Replace("'", "''")),
                    new XElement("Minister", string.IsNullOrWhiteSpace(baptismData.Minister) ? "" : baptismData.Minister.Replace("'", "''")),
                    new XElement("FirstName", string.IsNullOrWhiteSpace(baptismData.FirstName) ? "" : baptismData.FirstName.Replace("'", "''")),
                    new XElement("LastName", string.IsNullOrWhiteSpace(baptismData.LastName) ? "" : baptismData.LastName.Replace("'", "''")),
                    new XElement("DOB", baptismData.DOB.HasValue ? baptismData.DOB.Value.ToString("yyyy-MM-dd").Replace("'", "''") : ""),
                    new XElement("Age", baptismData.Age.HasValue ? baptismData.Age.Value.ToString() : ""),
                    new XElement("PlaceOfBirth", string.IsNullOrWhiteSpace(baptismData.PlaceOfBirth) ? "" : baptismData.PlaceOfBirth.Replace("'", "''")),
                    new XElement("Gender", string.IsNullOrWhiteSpace(baptismData.Gender) ? "" : baptismData.Gender.Replace("'", "''")),
                    new XElement("FatherName", string.IsNullOrWhiteSpace(baptismData.FatherName) ? "" : baptismData.FatherName.Replace("'", "''")),
                    new XElement("MotherName", string.IsNullOrWhiteSpace(baptismData.MotherName) ? "" : baptismData.MotherName.Replace("'", "''")),
                    new XElement("FReligion", string.IsNullOrWhiteSpace(baptismData.FReligion) ? "" : baptismData.FReligion.Replace("'", "''")),
                    new XElement("MReligion", string.IsNullOrWhiteSpace(baptismData.MReligion) ? "" : baptismData.MReligion.Replace("'", "''")),
                    new XElement("FDomicile", string.IsNullOrWhiteSpace(baptismData.FDomicile) ? "" : baptismData.FDomicile.Replace("'", "''")),
                    new XElement("MDomicile", string.IsNullOrWhiteSpace(baptismData.MDomicile) ? "" : baptismData.MDomicile.Replace("'", "''")),
                    new XElement("FOccupation", string.IsNullOrWhiteSpace(baptismData.FOccupation) ? "" : baptismData.FOccupation.Replace("'", "''")),
                    new XElement("MOccupation", string.IsNullOrWhiteSpace(baptismData.MOccupation) ? "" : baptismData.MOccupation.Replace("'", "''")),
                    new XElement("GodParent1", string.IsNullOrWhiteSpace(baptismData.GodParent1) ? "" : baptismData.GodParent1.Replace("'", "''")),
                    new XElement("GodParent2", string.IsNullOrWhiteSpace(baptismData.GodParent2) ? "" : baptismData.GodParent2.Replace("'", "''")),
                    new XElement("GodParentplace1", string.IsNullOrWhiteSpace(baptismData.GodParentplace1) ? "" : baptismData.GodParentplace1.Replace("'", "''")),
                    new XElement("GodParentplace2", string.IsNullOrWhiteSpace(baptismData.GodParentplace2) ? "" : baptismData.GodParentplace2.Replace("'", "''")),
                    new XElement("Notes", string.IsNullOrWhiteSpace(baptismData.Notes) ? "" : baptismData.Notes.Replace("'", "''")),
                    new XElement("ConfirmationDate", baptismData.ConfirmationDate.HasValue ? baptismData.ConfirmationDate.Value.ToString("yyyy-MM-dd").Replace("'", "''") : ""),
                    new XElement("ConfirmationRegister", string.IsNullOrWhiteSpace(baptismData.ConfirmationRegister) ? "" : baptismData.ConfirmationRegister.Replace("'", "''")),
                    new XElement("ConfirmationPlace", string.IsNullOrWhiteSpace(baptismData.ConfirmationPlace) ? "" : baptismData.ConfirmationPlace.Replace("'", "''")),
                    new XElement("FhcDate", baptismData.FhcDate.HasValue ? baptismData.FhcDate.Value.ToString("yyyy-MM-dd").Replace("'", "''") : ""),
                    new XElement("FhcRegister", string.IsNullOrWhiteSpace(baptismData.FhcRegister) ? "" : baptismData.FhcRegister.Replace("'", "''")),
                    new XElement("FhcPlace", string.IsNullOrWhiteSpace(baptismData.FhcPlace) ? "" : baptismData.FhcPlace.Replace("'", "''")),
                    new XElement("MarriageDate", baptismData.MarriageDate.HasValue ? baptismData.MarriageDate.Value.ToString("yyyy-MM-dd").Replace("'", "''") : ""),
                    new XElement("MarriedInParish", baptismData.MarriedInParish ? "1" : "0"),
                    new XElement("MarriedRegister", string.IsNullOrWhiteSpace(baptismData.MarriedRegister) ? "" : baptismData.MarriedRegister.Replace("'", "''")),
                    new XElement("MarriagePlace", string.IsNullOrWhiteSpace(baptismData.MarriagePlace) ? "" : baptismData.MarriagePlace.Replace("'", "''")),
                    new XElement("Spouse", string.IsNullOrWhiteSpace(baptismData.Spouse) ? "" : baptismData.Spouse.Replace("'", "''")),
                    new XElement("DeathDate", baptismData.DeathDate.HasValue ? baptismData.DeathDate.Value.ToString("yyyy-MM-dd").Replace("'", "''") : ""),
                    new XElement("DeathRegister", string.IsNullOrWhiteSpace(baptismData.DeathRegister) ? "" : baptismData.DeathRegister.Replace("'", "''")),
                    new XElement("DeathPlace", string.IsNullOrWhiteSpace(baptismData.DeathPlace) ? "" : baptismData.DeathPlace.Replace("'", "''")),
                    new XElement("SocialOccupation", string.IsNullOrWhiteSpace(baptismData.SocialOccupation) ? "" : baptismData.SocialOccupation.Replace("'", "''")),
                    new XElement("Community", string.IsNullOrWhiteSpace(baptismData.Community) ? "" : baptismData.Community.Replace("'", "''")),
                    new XElement("Remark1", string.IsNullOrWhiteSpace(baptismData.Remark1) ? "" : baptismData.Remark1.Replace("'", "''")),
                    new XElement("Remark2", string.IsNullOrWhiteSpace(baptismData.Remark2) ? "" : baptismData.Remark2.Replace("'", "''"))
                );

                string chruchName = "";

                switch (baptismData.chruchName)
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

                int result = ChruchServiceDBO.InsertBaptismDetails(baptismDetails, chruchName);
                return result > 0 || result == -1 ? 1 : 0;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }


        public static List<ViewBaptismModel> GetBaptismDetailsListByID(string chruchName, string RegBaptismNo)
        {
            try
            {

                List<ViewBaptismModel> baptismList = new List<ViewBaptismModel>();
                DataTable resultDT = new DataTable();
                //resultDT = ChruchServiceDBO.GetBaptismDetailsByID(chruchName, RegBaptismNo);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewBaptismDetails(drow));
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

        public static int UpdateBaptismDetails(BaptismRecord baptismDetails, string RegBaptismNo)
        {
            try
            {


               // string chruchName = "";

                //switch (baptismDetails.chruchName)
                //{
                //    case "St.JOHN THE EVANLIST CHURCH":
                //        chruchName = "1";
                //        baptismDetails.chruchName = chruchName;
                //        break;
                //    case "Chruch2":
                //        chruchName = "2";
                //        break;
                //    case "Chruch3":
                //        chruchName = "3";
                //        break;
                //    case "Chruch4":
                //        chruchName = "4";
                //        break;
                //    default:
                //        chruchName = "5";
                //        break;
                //}
                int result = ChruchServiceDBO.UpdateBaptismDetails(baptismDetails, baptismDetails.chruchName);
                 if (result > 0 || result == -1)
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

        public static List<ViewBaptismModel> GetBaptismDetailsListByNo(string chruchName, string No)
        {
            try
            {

                List<ViewBaptismModel> baptismList = new List<ViewBaptismModel>();
                DataTable resultDT = new DataTable();




                resultDT = ChruchServiceDBO.GetBaptismDetailsByNo(chruchName, No);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewBaptismDetails(drow));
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

        public static List<ViewBaptismModel> GetBaptismDetailsListByName(string chruchName, string RegBaptismNo)
        {
            try
            {

                List<ViewBaptismModel> baptismList = new List<ViewBaptismModel>();
                DataTable resultDT = new DataTable();


                resultDT = ChruchServiceDBO.GetBaptismDetailsByName(chruchName, RegBaptismNo);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewBaptismDetails(drow));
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

        public static ViewBaptismModel MappingDBTOModelViewBaptismDetails(DataRow row)
        {
            ViewBaptismModel baptismViewDetails = new ViewBaptismModel
            {
                ChruchName = row["ChruchName"] != DBNull.Value ? Convert.ToString(row["ChruchName"]) : null,
                RegBaptismNo = row["RegBaptismNo"] != DBNull.Value ? Convert.ToString(row["RegBaptismNo"]) : null,
                PlaceofBaptism = row["PlaceofBaptism"] != DBNull.Value ? Convert.ToString(row["PlaceofBaptism"]) : null,
                DateofBaptism = row["DateofBaptism"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["DateofBaptism"]) : null,
                FirstName = row["FirstName"] != DBNull.Value ? Convert.ToString(row["FirstName"]) : null,
                LastName = row["LastName"] != DBNull.Value ? Convert.ToString(row["LastName"]) : null,
                Sex = row["Sex"] != DBNull.Value ? Convert.ToString(row["Sex"]) : null
            };

            return baptismViewDetails;
        }

        public static AddBaptismViewModel GetBaptismByID(string chruchName, int id)
        {
            try
            {

                AddBaptismViewModel baptismList = new AddBaptismViewModel();
                DataTable resultDT = new DataTable();
                resultDT = ChruchServiceDBO.GetBaptismDetailsByID(chruchName, id);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        return MappingDBTOModelViewBaptismDetailsByID(drow);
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

        //public static AddBaptismViewModel MappingDBTOModelViewBaptismDetailsByID(DataRow row)
        //{

        //    AddBaptismViewModel baptismViewDetails = new AddBaptismViewModel();
        //    baptismViewDetails.ChruchName = Convert.ToString(row["ChurchName"]);
        //    baptismViewDetails.Age = Convert.ToString(row["Age"]);

        //    var date = Convert.ToDateTime(row["DOB"]).ToShortDateString();
        //    if (date != " ")
        //    {
        //        baptismViewDetails.DOB = Convert.ToDateTime(row["DOB"]);
        //        baptismViewDetails.DOBStr = date;
        //    }
        //    var date1 = Convert.ToDateTime(row["DOBaptism"]).ToShortDateString();
        //    if (date1 != " ")
        //    {
        //        baptismViewDetails.DOBaptism = Convert.ToDateTime(date1);
        //        baptismViewDetails.DOBaptismStr = date1;
        //    }

        //    //var date2 = Convert.ToDateTime(row["MOD"]).ToShortDateString();
        //    //if (date2 != " ")
        //    //{
        //    //    baptismViewDetails.MOD = Convert.ToDateTime(date2);
        //    //    baptismViewDetails.MOD = date2;
        //    //}

        //    baptismViewDetails.Domicile = Convert.ToString(row["Domicile"]);
        //    baptismViewDetails.FatherName = Convert.ToString(row["FatherName"]);
        //    baptismViewDetails.Sakrament = Convert.ToString(row["Sakrament"]);
        //    baptismViewDetails.GodFather = Convert.ToString(row["GodFather"]);
        //    baptismViewDetails.GodMother = Convert.ToString(row["GodMother"]);
        //    baptismViewDetails.Minister = Convert.ToString(row["Minister"]);
        //    baptismViewDetails.MotherName = Convert.ToString(row["MotherName"]);
        //    baptismViewDetails.MotherSurName = Convert.ToString(row["MotherSurName"]);
        //    baptismViewDetails.Name = Convert.ToString(row["Name"]);
        //    baptismViewDetails.Nationality = Convert.ToString(row["Nationality"]);
        //    baptismViewDetails.No = Convert.ToString(row["No"]);
        //    baptismViewDetails.Occupation = Convert.ToString(row["Occupation"]);
        //    baptismViewDetails.PlaceofBaptism = Convert.ToString(row["PlaceofBaptism"]);
        //    baptismViewDetails.PlaceOfBirth = Convert.ToString(row["PlaceOfBirth"]);
        //    baptismViewDetails.Remark = Convert.ToString(row["Remark"]);
        //    baptismViewDetails.BaptimalName = Convert.ToString(row["BaptimalName"]);
        //    baptismViewDetails.GodMotherParish = Convert.ToString(row["GodMotherParish"]);
        //    baptismViewDetails.GodFatherParish = Convert.ToString(row["GodFatherParish"]);
        //    baptismViewDetails.NameOfParishPrisest = Convert.ToString(row["NameOfParishPrisest"]);
        //    baptismViewDetails.SignOfPrisest = Convert.ToString(row["SignOfPrisest"]);
        //    baptismViewDetails.Sex = Convert.ToString(row["Sex"]);
        //    baptismViewDetails.MotherTongue = Convert.ToString(row["MotherTongue"]);
        //    baptismViewDetails.Remark2 = Convert.ToString(row["Remark2"]);
        //    baptismViewDetails.ZoneName = Convert.ToString(row["ZoneName"]);
        //    baptismViewDetails.ZoneCode = Convert.ToString(row["ZoneCode"]);
        //    baptismViewDetails.ZonePatron = Convert.ToString(row["ZonePatron"]);
        //    baptismViewDetails.FamilyNumber = Convert.ToString(row["familyNumber"]);

        //    return baptismViewDetails;

        //}

        public static AddBaptismViewModel MappingDBTOModelViewBaptismDetailsByID(DataRow row)
        {
            AddBaptismViewModel baptismViewDetails = new AddBaptismViewModel();

            // Existing mappings
            baptismViewDetails.ChruchName = Convert.ToString(row["ChurchName"]);
            baptismViewDetails.Age = Convert.ToString(row["Age"]);

            var dob = row["DOB"];
            if (dob != DBNull.Value)
            {
                baptismViewDetails.DOB = Convert.ToDateTime(dob);
                baptismViewDetails.DOBStr = baptismViewDetails.DOB.ToShortDateString();
            }

            var dobaptism = row["DOBaptism"];
            if (dobaptism != DBNull.Value)
            {
                baptismViewDetails.DOBaptism = Convert.ToDateTime(dobaptism);
                baptismViewDetails.DOBaptismStr = baptismViewDetails.DOBaptism.ToShortDateString();
            }

            var mod = row["MOD"];
            if (mod != DBNull.Value)
            {
                baptismViewDetails.MOD = Convert.ToDateTime(mod);
                baptismViewDetails.MODStr = baptismViewDetails.MOD.ToShortDateString();
            }


            baptismViewDetails.PlaceMarriage = Convert.ToString(row["PlaceMarriage"]);

            baptismViewDetails.Domicile = Convert.ToString(row["Domicile"]);
            baptismViewDetails.FatherName = Convert.ToString(row["FatherName"]);
            baptismViewDetails.Sakrament = Convert.ToString(row["Sakrament"]);
            baptismViewDetails.GodFather = Convert.ToString(row["GodFather"]);
            baptismViewDetails.GodMother = Convert.ToString(row["GodMother"]);
            baptismViewDetails.Minister = Convert.ToString(row["Minister"]);
            baptismViewDetails.MotherName = Convert.ToString(row["MotherName"]);
            baptismViewDetails.MotherSurName = Convert.ToString(row["MotherSurName"]);
            baptismViewDetails.Name = Convert.ToString(row["Name"]);
            baptismViewDetails.Nationality = Convert.ToString(row["Nationality"]);
            baptismViewDetails.No = Convert.ToString(row["No"]);
            baptismViewDetails.Occupation = Convert.ToString(row["Occupation"]);
            baptismViewDetails.PlaceofBaptism = Convert.ToString(row["PlaceofBaptism"]);
            baptismViewDetails.PlaceOfBirth = Convert.ToString(row["PlaceOfBirth"]);
            baptismViewDetails.Remark = Convert.ToString(row["Remark"]);
            baptismViewDetails.BaptimalName = Convert.ToString(row["BaptimalName"]);
            baptismViewDetails.GodMotherParish = Convert.ToString(row["GodMotherParish"]);
            baptismViewDetails.GodFatherParish = Convert.ToString(row["GodFatherParish"]);
            baptismViewDetails.NameOfParishPrisest = Convert.ToString(row["NameOfParishPrisest"]);
            baptismViewDetails.SignOfPrisest = Convert.ToString(row["SignOfPrisest"]);
            baptismViewDetails.Sex = Convert.ToString(row["Sex"]);
            baptismViewDetails.MotherTongue = Convert.ToString(row["MotherTongue"]);
            baptismViewDetails.Remark2 = Convert.ToString(row["Remark2"]);
            baptismViewDetails.ZoneName = Convert.ToString(row["ZoneName"]);
            baptismViewDetails.ZoneCode = Convert.ToString(row["ZoneCode"]);
            baptismViewDetails.ZonePatron = Convert.ToString(row["ZonePatron"]);
            baptismViewDetails.FamilyNumber = Convert.ToString(row["familyNumber"]);

            return baptismViewDetails;
        }


        public static List<ViewBaptismModel> DeleteBaptismByID(string chruchName, string RegBaptismNo)
        {
            try
            {

                List<ViewBaptismModel> baptismList = new List<ViewBaptismModel>();
                DataTable resultDT = new DataTable();


                resultDT = ChruchServiceDBO.DeleteGetDataTableBaptism(chruchName, RegBaptismNo);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelGetBaptismAllDeatils(drow));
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
        public static List<ViewCertificatesModel> GetPreBaptismDetailsList(string id, string chruchName)
        {
            try
            {
                List<ViewCertificatesModel> certificatesList = new List<ViewCertificatesModel>();

                DataTable resultDt = ChruchServiceDBO.GetViewPreCertificates(id, chruchName);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelViewCertificatesDetails(row));
                    }
                }
                return certificatesList;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }
        public static List<ViewCertificatesModel> GetBaptismDetailsList(string id, string chruchName)
        {
            try
            {
                List<ViewCertificatesModel> certificatesList = new List<ViewCertificatesModel>();

                DataTable resultDt = ChruchServiceDBO.GetViewCertificates(id, chruchName);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelViewCertificatesDetails(row));
                    }
                }
                return certificatesList;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }

        public static ViewCertificatesModel MappingDBTOModelViewCertificatesDetails(DataRow row)
        {
            ViewCertificatesModel certificateDetails = new ViewCertificatesModel
            {
                ID = row["ID"] != DBNull.Value ? Convert.ToString(row["ID"]) :"",
                ChruchName = row["ChruchName"] != DBNull.Value ? Convert.ToString(row["ChruchName"]) : null,
                DOBaptism = row["DOBaptism"] != DBNull.Value ? Convert.ToDateTime(row["DOBaptism"]) : DateTime.MinValue,
                DOB = row["DOB"] != DBNull.Value ? Convert.ToDateTime(row["DOB"]) : DateTime.MinValue,
                No = row["No"] != DBNull.Value ? Convert.ToString(row["No"]) : null,
                Age = row["Age"] != DBNull.Value ? Convert.ToString(row["Age"]) : null,
                PlaceOfBirth = row["PlaceOfBirth"] != DBNull.Value ? Convert.ToString(row["PlaceOfBirth"]) : null,
                Name = row["Name"] != DBNull.Value ? Convert.ToString(row["Name"]) : null,
                MotherTongue = row["MotherTongue"] != DBNull.Value ? Convert.ToString(row["MotherTongue"]) : null,
                Sex = row["Sex"] != DBNull.Value ? Convert.ToString(row["Sex"]) : null,
                FatherName = row["FatherName"] != DBNull.Value ? Convert.ToString(row["FatherName"]) : null,
                Sakrament = row["Sakrament"] != DBNull.Value ? Convert.ToString(row["Sakrament"]) : null,
                MotherName = row["MotherName"] != DBNull.Value ? Convert.ToString(row["MotherName"]) : null,
                MotherSurName = row["MotherSurName"] != DBNull.Value ? Convert.ToString(row["MotherSurName"]) : null,
                Nationality = row["Nationality"] != DBNull.Value ? Convert.ToString(row["Nationality"]) : null,
                Domicile = row["Domicile"] != DBNull.Value ? Convert.ToString(row["Domicile"]) : null,
                Occupation = row["Occupation"] != DBNull.Value ? Convert.ToString(row["Occupation"]) : null,
                GodFather = row["GodFather"] != DBNull.Value ? Convert.ToString(row["GodFather"]) : null,
                GodMother = row["GodMother"] != DBNull.Value ? Convert.ToString(row["GodMother"]) : null,
                PlaceofBaptism = row["PlaceofBaptism"] != DBNull.Value ? Convert.ToString(row["PlaceofBaptism"]) : null,
                Minister = row["Minister"] != DBNull.Value ? Convert.ToString(row["Minister"]) : null,
                Remark1 = row["Remark1"] != DBNull.Value ? Convert.ToString(row["Remark1"]) : null,
                BaptimalName = row["BaptimalName"] != DBNull.Value ? Convert.ToString(row["BaptimalName"]) : null,
                GodMotherParish = row["GodMotherParish"] != DBNull.Value ? Convert.ToString(row["GodMotherParish"]) : null,
                GodFatherParish = row["GodFatherParish"] != DBNull.Value ? Convert.ToString(row["GodFatherParish"]) : null,
                NameOfParishPrisest = row["NameOfParishPrisest"] != DBNull.Value ? Convert.ToString(row["NameOfParishPrisest"]) : null,
                SignOfPrisest = row["SignOfPrisest"] != DBNull.Value ? Convert.ToString(row["SignOfPrisest"]) : null,
                DOBStr = row["DOBStr"] != DBNull.Value ? Convert.ToString(row["DOBStr"]) : null,
                DOBaptismStr = row["DOBaptismStr"] != DBNull.Value ? Convert.ToString(row["DOBaptismStr"]) : null,
                Spouse = row["Spouse"] != DBNull.Value ? Convert.ToString(row["Spouse"]) : null,
                MarriageDate = row["MarriageDate"] != DBNull.Value ? Convert.ToDateTime(row["MarriageDate"]) : DateTime.MinValue,
                MarriagePlace = row["MarriagePlace"] != DBNull.Value ? Convert.ToString(row["MarriagePlace"]) : null,
                ConfirmationDate = row["ConfirmationDate"] != DBNull.Value ? Convert.ToDateTime(row["ConfirmationDate"]) : DateTime.MinValue,
                ConfirmationPlace = row["ConfirmationPlace"] != DBNull.Value ? Convert.ToString(row["ConfirmationPlace"]) : null,
                MarriageDateStr = row["MarriageDateStr"] != DBNull.Value ? Convert.ToString(row["MarriageDateStr"]) : null,
                ConfirmationDateStr = row["ConfirmationDateStr"] != DBNull.Value ? Convert.ToString(row["ConfirmationDateStr"]) : null 


            };
            return certificateDetails;
        }

        public static List<ViewBaptismModel> GetBaptismAllDeatils(string chruchName, string baptismNumber, string name, DateTime? dateOfBaptism, int pageNumber, int pageSize)
        {
            try
            {
                List<ViewBaptismModel> certificatesList = new List<ViewBaptismModel>();
                DataTable resultDt = ChruchServiceDBO.GetBaptismAllDeatils(chruchName, baptismNumber, name, dateOfBaptism, pageNumber, pageSize);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetBaptismAllDeatils(row));
                    }
                }
                return certificatesList;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new List<ViewBaptismModel>(); // Return empty list in case of error
            }
        }

        public static ViewBaptismModel MappingDBTOModelGetBaptismAllDeatils(DataRow row)
        {
            ViewBaptismModel baptismViewDetails = new ViewBaptismModel
            {
                RegBaptismNo = row["RegBaptismNo"] != DBNull.Value ? Convert.ToString(row["RegBaptismNo"]) : null,
                PlaceofBaptism = row["PlaceofBaptism"] != DBNull.Value ? Convert.ToString(row["PlaceofBaptism"]) : null,
                DateofBaptism = row["DateofBaptism"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["DateofBaptism"]) : null,
                FirstName = row["FirstName"] != DBNull.Value ? Convert.ToString(row["FirstName"]) : null,
                LastName = row["LastName"] != DBNull.Value ? Convert.ToString(row["LastName"]) : null,
                Sex = row["Sex"] != DBNull.Value ? Convert.ToString(row["Sex"]) : null,
                BillId= row["BillId"] != DBNull.Value ? Convert.ToString(row["BillId"]) : null,
            };

            return baptismViewDetails;
        }

        public static BaptismRecord GetBaptismRecordList(string chruchName, string RegBaptismNo)
        {
            try
            {
                DataTable resultDt = ChruchServiceDBO.GetBaptismRecordList(chruchName, RegBaptismNo);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Assume only one record is expected, as it's based on RegBaptismNo
                    DataRow row = resultDt.Rows[0];
                    return MappingDBTOModelGetBaptismRecordList(row);
                }
                return null;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }

        public static BaptismRecord MappingDBTOModelGetBaptismRecordList(DataRow row)
        {
            return new BaptismRecord
            {
                chruchName = row["chruchName"] != DBNull.Value ? Convert.ToString(row["chruchName"]) : null,
                RegBaptismNo = row["RegBaptismNo"] != DBNull.Value ? Convert.ToString(row["RegBaptismNo"]) : null,
                PlaceofBaptism = row["PlaceofBaptism"] != DBNull.Value ? Convert.ToString(row["PlaceofBaptism"]) : null,
                DateofBaptism = row["DateofBaptism"] != DBNull.Value ? (DateTime?)row["DateofBaptism"] : null,
                BaptismCountry = row["BaptismCountry"] != DBNull.Value ? Convert.ToString(row["BaptismCountry"]) : null,
                Minister = row["Minister"] != DBNull.Value ? Convert.ToString(row["Minister"]) : null,
                FirstName = row["FirstName"] != DBNull.Value ? Convert.ToString(row["FirstName"]) : null,
                LastName = row["LastName"] != DBNull.Value ? Convert.ToString(row["LastName"]) : null,
                DOB = row["DOB"] != DBNull.Value ? (DateTime?)row["DOB"] : null,
                Age = row["Age"] != DBNull.Value ? (int?)row["Age"] : null,
                PlaceOfBirth = row["PlaceOfBirth"] != DBNull.Value ? Convert.ToString(row["PlaceOfBirth"]) : null,
                Gender = row["Gender"] != DBNull.Value ? Convert.ToString(row["Gender"]) : null,
                FatherName = row["FatherName"] != DBNull.Value ? Convert.ToString(row["FatherName"]) : null,
                MotherName = row["MotherName"] != DBNull.Value ? Convert.ToString(row["MotherName"]) : null,
                FReligion = row["FReligion"] != DBNull.Value ? Convert.ToString(row["FReligion"]) : null,
                MReligion = row["MReligion"] != DBNull.Value ? Convert.ToString(row["MReligion"]) : null,
                FDomicile = row["FDomicile"] != DBNull.Value ? Convert.ToString(row["FDomicile"]) : null,
                MDomicile = row["MDomicile"] != DBNull.Value ? Convert.ToString(row["MDomicile"]) : null,
                FOccupation = row["FOccupation"] != DBNull.Value ? Convert.ToString(row["FOccupation"]) : null,
                MOccupation = row["MOccupation"] != DBNull.Value ? Convert.ToString(row["MOccupation"]) : null,
                GodParent1 = row["GodParent1"] != DBNull.Value ? Convert.ToString(row["GodParent1"]) : null,
                GodParent2 = row["GodParent2"] != DBNull.Value ? Convert.ToString(row["GodParent2"]) : null,
                GodParentplace1 = row["GodParentplace1"] != DBNull.Value ? Convert.ToString(row["GodParentplace1"]) : null,
                GodParentplace2 = row["GodParentplace2"] != DBNull.Value ? Convert.ToString(row["GodParentplace2"]) : null,
                Notes = row["Notes"] != DBNull.Value ? Convert.ToString(row["Notes"]) : null,
                ConfirmationDate = row["ConfirmationDate"] != DBNull.Value ? (DateTime?)row["ConfirmationDate"] : null,
                ConfirmationRegister = row["ConfirmationRegister"] != DBNull.Value ? Convert.ToString(row["ConfirmationRegister"]) : null,
                ConfirmationPlace = row["ConfirmationPlace"] != DBNull.Value ? Convert.ToString(row["ConfirmationPlace"]) : null,
                FhcDate = row["FhcDate"] != DBNull.Value ? (DateTime?)row["FhcDate"] : null,
                FhcRegister = row["FhcRegister"] != DBNull.Value ? Convert.ToString(row["FhcRegister"]) : null,
                FhcPlace = row["FhcPlace"] != DBNull.Value ? Convert.ToString(row["FhcPlace"]) : null,
                MarriageDate = row["MarriageDate"] != DBNull.Value ? (DateTime?)row["MarriageDate"] : null,
                MarriedInParish = row["MarriedInParish"] != DBNull.Value ? Convert.ToBoolean(row["MarriedInParish"]) : false,
                MarriedRegister = row["MarriedRegister"] != DBNull.Value ? Convert.ToString(row["MarriedRegister"]) : null,
                MarriagePlace = row["MarriagePlace"] != DBNull.Value ? Convert.ToString(row["MarriagePlace"]) : null,
                Spouse = row["Spouse"] != DBNull.Value ? Convert.ToString(row["Spouse"]) : null,
                DeathDate = row["DeathDate"] != DBNull.Value ? (DateTime?)row["DeathDate"] : null,
                DeathRegister = row["DeathRegister"] != DBNull.Value ? Convert.ToString(row["DeathRegister"]) : null,
                DeathPlace = row["DeathPlace"] != DBNull.Value ? Convert.ToString(row["DeathPlace"]) : null,
                SocialOccupation = row["SocialOccupation"] != DBNull.Value ? Convert.ToString(row["SocialOccupation"]) : null,
                Community = row["Community"] != DBNull.Value ? Convert.ToString(row["Community"]) : null,
                Remark1 = row["Remark1"] != DBNull.Value ? Convert.ToString(row["Remark1"]) : null,
                Remark2 = row["Remark2"] != DBNull.Value ? Convert.ToString(row["Remark2"]) : null
            };
        }



    }
}