using PSP.Models.Chruch.DashBoard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PSP.DataBaseLogic;
using PSP.DataBaseLogic.Chruch;
using System.Data;
using System.Web.Security;
using PSP.Models.Chruch.Family;
using System.Diagnostics.Tracing;

namespace PSP.BusinessLogic.Chruch
{
    public class DashBoardPages
    {
        public  List<Zone> GetZoneDetails(string churchName, string Id = null)
        {
            List<Zone> zone = new List<Zone>();
            DataTable resultDt = ChruchServiceDBO.GetZoneDetails(churchName, Id);
            if (resultDt != null && resultDt.Rows.Count > 0)
            {
                // Iterate over each row and map it to the model
                foreach (DataRow row in resultDt.Rows)
                {
                    zone.Add(MappingDBTOModelGetZoneDeatils(row));
                }
            }
            return zone;
        }
        public List<DropDownMaster> GetDropDowm(string churchName, string PageName = null, string ValueName = null)
        {
            List<DropDownMaster> dropDowns = new List<DropDownMaster>();
            DataTable resultDt = ChruchServiceDBO.GetDropDown(churchName, PageName, ValueName);
            if (resultDt != null && resultDt.Rows.Count > 0)
            {
                // Iterate over each row and map it to the model
                foreach (DataRow row in resultDt.Rows)
                {
                    dropDowns.Add(MappingDBTOModelDropdown(row));
                }
            }
            return dropDowns;
        }

        //ParishPastoral
        public static int AddParishClargy(ParishClergy parishClergy)
        {
            try
            {

                string chruchName = "";

                switch (parishClergy.ChruchName)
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
                int result = ChruchServiceDBO.InsertParishClargy(parishClergy, chruchName);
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
        public static int DeleteParishClargy(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteParishClargy(Id, chruchName);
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
        public static int AddParishMember(ParishMember parishMember)
        {
            try
            {

                string chruchName = "";

                switch (parishMember.ChruchName)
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
                int result = ChruchServiceDBO.InserParishMember(parishMember, chruchName);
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
        public static int AddUpdateZone(Zone zone)
        {
            try
            {

                string chruchName = "";

                switch (zone.ChurchName)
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
                int result = ChruchServiceDBO.InsertUpdateZone(zone, chruchName);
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
        public static int DeleteZone(int Id)
        {
            try
            {
                string chruchName = "1";
                        
                int result = ChruchServiceDBO.DeleteZone(Id, chruchName);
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
        public static int DeleteParishFinance(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteParishFinance(Id, chruchName);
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
        public static int DeleteAlterServer(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteAlterServer(Id, chruchName);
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
        public static int DeleteCatechismClass(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteCatechismClass(Id, chruchName);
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
        public static int DeleteCatechismStudents(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteCatechismStudents(Id, chruchName);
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
        public static int DeleteParishYouth(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteParishYouth(Id, chruchName);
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
        public static int DeleteChoirInCharges(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteChoirInCharges(Id, chruchName);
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
        public static int DeleteLiturgyandLectorsInCharges(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteLiturgyandLectorsInCharges(Id, chruchName);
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
        public static int DeleteLadiesOfCharity(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteLadiesOfCharity(Id, chruchName);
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
        public static int DeleteKolpingSociety(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteKolpingSociety(Id, chruchName);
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

        public static int DeleteStVincentDePaulSociety(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteStVincentDePaulSociety(Id, chruchName);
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

        public static int DeleteSocialization(int Id)
        {
            try
            {
                string chruchName = "1";

                int result = ChruchServiceDBO.DeleteSocialization(Id, chruchName);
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
        public static List<ParishMember> GetAllRecordsDeatils(string churchName, string Zone, string PersonName, string Membership, string contact,string OfficeBearer, string Id=null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<ParishMember> certificatesList = new List<ParishMember>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetGetParishMemberRecords( churchName,  Zone,  PersonName,  Membership,  contact, OfficeBearer, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetParishMembersAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<ParishMember>();
            }
        }
        public static List<ParishClergy> GetParishClargyRecords(string churchName, string PriestName, string OrdinationDate, string DOB, string contact, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<ParishClergy> certificatesList = new List<ParishClergy>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetGetParishClargyRecords(churchName, PriestName, OrdinationDate, DOB, contact, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetParishClargyAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<ParishClergy>();
            }
        }
        public static List<ViewFamilyAndZonalDetailsModel> GetFamilyAndZoneDeatils(string churchName, string nameOfTheFamilyHead, string registrationNumber, string phoneNo, int pageNumber, int pageSize, string ZoneCode, string ZoneName, string ZonalLeader, string ContactNo, string FeastDate)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<ViewFamilyAndZonalDetailsModel> certificatesList = new List<ViewFamilyAndZonalDetailsModel>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetFamilyAndZonalDetails(churchName, nameOfTheFamilyHead, registrationNumber, phoneNo, pageNumber, pageSize, ZoneCode, ZoneName, ZonalLeader, ContactNo, FeastDate);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetFamilyAndZone(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<ViewFamilyAndZonalDetailsModel>();
            }
        }
        public static ViewFamilyAndZonalDetailsModel MappingDBTOModelGetFamilyAndZone(DataRow row)
        {

            return new ViewFamilyAndZonalDetailsModel
            {
                family = new ViewFamilyDetailsModel
                {
                    HeadFamilyId = row["HeadFamilyId"] != DBNull.Value ? Convert.ToInt32(row["HeadFamilyId"]) : 0,
                    RegistrationNumber = row["RegistrationNumber"] != DBNull.Value ? Convert.ToString(row["RegistrationNumber"]) : null,
                    HeadName = row["HeadName"] != DBNull.Value ? Convert.ToString(row["HeadName"]) : null,
                    Ethnicity = row["Ethnicity"] != DBNull.Value ? Convert.ToString(row["Ethnicity"]) : null,
                    PhoneNumber = row["PhoneNumber"] != DBNull.Value ? Convert.ToString(row["PhoneNumber"]) : null,
                    Zone = row["Zone"] != DBNull.Value ? Convert.ToString(row["Zone"]) : null,
                    ZoneCode = row["ZoneCode"] != DBNull.Value ? Convert.ToString(row["ZoneCode"]) : null
                },
                zone = new Zone
                {
                    id = row["ZoneId"] != DBNull.Value ? Convert.ToInt32(row["ZoneId"]) : 0,
                    ZonePatronSaint = row["Zone"] != DBNull.Value ? Convert.ToString(row["Zone"]) : null,
                    ZonalLeader = row["ZonalLeader"] != DBNull.Value ? Convert.ToString(row["ZonalLeader"]) : null,
                    ZoneLeaderContactNo = row["ZoneLeaderContactNo"] != DBNull.Value ? Convert.ToString(row["ZoneLeaderContactNo"]) : null, 
                    FeastDay = row["FeastDay"] != DBNull.Value ? Convert.ToString(row["FeastDay"]) : null
                }
            };
        }

        public static ParishClergy MappingDBTOModelGetParishClargyAllDeatils(DataRow row)
        {

            ParishClergy parishClergy = new ParishClergy
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                //Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                PriestName = row["PriestName"] != DBNull.Value ? Convert.ToString(row["PriestName"]) : null,
                OrdinationDate = row["OrdinationDate"] != DBNull.Value ? Convert.ToDateTime(row["OrdinationDate"]) : DateTime.MinValue,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,
                DOB = row["DOB"] != DBNull.Value ? Convert.ToDateTime(row["DOB"]) : DateTime.MinValue
            };

            return parishClergy;
        }

        public static ParishMember MappingDBTOModelGetParishMembersAllDeatils(DataRow row)
        {

            ParishMember familyDetails = new ParishMember
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Membership = row["Membership"] != DBNull.Value ? Convert.ToInt32(row["Membership"]) : 0,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,
                OfficeBearer = row["OfficeBearer"] != DBNull.Value ? Convert.ToInt32(row["OfficeBearer"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                MembershipName = row["MembershipName"] != DBNull.Value ? Convert.ToString(row["MembershipName"]) : null,
                OfficeBearerName = row["OfficeBearerName"] != DBNull.Value ? Convert.ToString(row["OfficeBearerName"]) : null,
            };

            return familyDetails;
        }
        public  Zone MappingDBTOModelGetZoneDeatils(DataRow row)
        {

            Zone zone = new Zone
            {
                id = row["ZoneId"] != DBNull.Value ? Convert.ToInt32(row["ZoneId"]) : 0,
                ZoneArea = row["ZoneArea"] != DBNull.Value ? Convert.ToString(row["ZoneArea"]) : null,
                ZoneCode = row["ZoneCode"] != DBNull.Value ? Convert.ToString(row["ZoneCode"]) : null,
                ZoneLeaderContactNo = row["ZoneLeaderContactNo"] != DBNull.Value ? Convert.ToString(row["ZoneLeaderContactNo"]) : null,
                ZonePatronSaint = row["ZonePatronSaint"] != DBNull.Value ? Convert.ToString(row["ZonePatronSaint"]) : null,
                FeastDay = row["FeastDay"] != DBNull.Value ? Convert.ToString(row["FeastDay"]) : null,
                ZonalLeader = row["ZonalLeader"] != DBNull.Value ? Convert.ToString(row["ZonalLeader"]) : null,
            };

            return zone;
        }
        public DropDownMaster MappingDBTOModelDropdown(DataRow row)
        {

            DropDownMaster dropDown = new DropDownMaster
            {
                ID = row["ID"] != DBNull.Value ? Convert.ToInt32(row["ID"]) : 0,
                ValueName = row["ValueName"] != DBNull.Value ? Convert.ToString(row["ValueName"]) : null,
                Type = row["Type"] != DBNull.Value ? Convert.ToString(row["Type"]) : null,
                IsActive = row["IsActive"] != DBNull.Value ? Convert.ToBoolean(row["IsActive"]) : true,
            };

            return dropDown;
        }

        //ParishFinance
        public static int AddParishFinance(ParishFinance parishFinance)
        {
            try
            {

                string chruchName = "";

                switch (parishFinance.ChruchName)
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
                int result = ChruchServiceDBO.InserParishFinance(parishFinance, chruchName);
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
        public static List<ParishFinance> GetAllRecordsDetails(string churchName, string Zone, string PersonName, string Membership, string contact, string OfficeBearer, string Id = null)
        {
            try
            {
                List<ParishFinance> certificatesList = new List<ParishFinance>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetParishFinanceRecords(churchName, Zone, PersonName, Membership, contact, OfficeBearer, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetParishFinanceAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<ParishFinance>();
            }
        }
        public static ParishFinance MappingDBTOModelGetParishFinanceAllDeatils(DataRow row)
        {

            ParishFinance familyDetails = new ParishFinance
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                Membership= row["Membership"] != DBNull.Value ? Convert.ToInt32(row["Membership"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                MembershipName = row["MembershipName"] != DBNull.Value ? Convert.ToString(row["MembershipName"]) : null,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,
                OfficeBearer= row["OfficeBearer"] != DBNull.Value ? Convert.ToInt32(row["OfficeBearer"]) : 0,
                OfficeBearerName = row["OfficeBearerName"] != DBNull.Value ? Convert.ToString(row["OfficeBearerName"]) : null,
            };

            return familyDetails;
        }
        //Socialization
        public static int AddSocialization(Socialization socialization)
        {
            try
            {

                string chruchName = "";

                switch (socialization.ChruchName)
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
                int result = ChruchServiceDBO.InserSocialization(socialization, chruchName);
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
        public static List<Socialization> GetAllRecordsDetails1(string churchName, string Sodality, string PersonName, string Designation, string contact, string Id=null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<Socialization> certificatesList = new List<Socialization>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetSocializationRecords(churchName, Sodality, PersonName, Designation, contact,Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetSocializationAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<Socialization>();
            }
        }
        public static Socialization MappingDBTOModelGetSocializationAllDeatils(DataRow row)
        {

            Socialization familyDetails = new Socialization
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Sodality = row["Sodality"] != DBNull.Value ? Convert.ToInt32(row["Sodality"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                SodalityName = row["SodalityName"] != DBNull.Value ? Convert.ToString(row["SodalityName"]) : null,
            };

            return familyDetails;
        }
        //LegionOfMaryCuria
        public static int AddLegionOfMaryCuria(LegionOfMaryCuria legionOfMaryCuria)
        {
            try
            {

                string chruchName = "";

                switch (legionOfMaryCuria.ChruchName)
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
                int result = ChruchServiceDBO.InserLegionOfMaryCuria(legionOfMaryCuria, chruchName);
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
        
        public static List<LegionOfMaryCuria> GetAllRecordsDetails2(string churchName, string Zone, string PersonName,string Presidium, string Designation, string contact,string Id=null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<LegionOfMaryCuria> certificatesList = new List<LegionOfMaryCuria>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetLegionOfMaryCuriaRecords(churchName, Zone, PersonName, Presidium, Designation, contact, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetLegionOfMaryCuriaAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<LegionOfMaryCuria>();
            }
        }
        public static LegionOfMaryCuria MappingDBTOModelGetLegionOfMaryCuriaAllDeatils(DataRow row)
        {

            LegionOfMaryCuria familyDetails = new LegionOfMaryCuria
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                Presidium = row["Presidium"] != DBNull.Value ? Convert.ToInt32(row["Presidium"]) : 0,
                PresidiumName = row["PresidiumName"] != DBNull.Value ? Convert.ToString(row["PresidiumName"]) : null,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,

            };
            return familyDetails;
        }
        public static int AddAltarServer(AltarServer altarServer)
        {
            try
            {

                string chruchName = "";

                switch (altarServer.ChruchName)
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
                int result = ChruchServiceDBO.InserAltarServer(altarServer, chruchName);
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
        public static List<AltarServer> GetAllRecordsDetails3(string churchName, string Zone, string Name, string Designation, string contact, string Id=null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<AltarServer> certificatesList = new List<AltarServer>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetALtarServerRecords(churchName, Zone, Name, Designation, contact,Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetAltarServerAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<AltarServer>();
            }
        }
        public static AltarServer MappingDBTOModelGetAltarServerAllDeatils(DataRow row)
        {

            AltarServer familyDetails = new AltarServer
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                Name = row["Name"] != DBNull.Value ? Convert.ToString(row["Name"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,

            };

            return familyDetails;
        }
        public static int AddCatechismClass(CatechismClass catechismClass)
        {
            try
            {

                string chruchName = "";

                switch (catechismClass.ChruchName)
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
                int result = ChruchServiceDBO.InserCatechismClass(catechismClass, chruchName);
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
        public static int AddCatechismStudents(Students students)
        {
            try
            {

                string chruchName = "";

                switch (students.ChruchName)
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
                int result = ChruchServiceDBO.InserCatechismStudent(students, chruchName);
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
        public static List<CatechismClass> GetAllRecordsDetails4(string churchName, string Zone, string PersonName, string Designation, string contact, string MaritalStatus, string DIY, string Working, string Office,string Id=null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<CatechismClass> certificatesList = new List<CatechismClass>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetCatechismClassRecords(churchName, Zone, PersonName, Designation, contact, MaritalStatus, DIY, Working, Office, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetCatechismClassAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<CatechismClass>();
            }
        }
        public static List<Students> GetAllStudentsRecords(string churchName, string Zone, string StudentName, string School, string contact, string Class, string Talent, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<Students> certificatesList = new List<Students>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetCatechismStudentsRecords(churchName, Zone, StudentName, School, contact, Class, Talent, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetCatechismStudentsAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<Students>();
            }
        }


        public static CatechismClass MappingDBTOModelGetCatechismClassAllDeatils(DataRow row)
        {

            CatechismClass familyDetails = new CatechismClass
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,
                MaritalStatusName = row["MaritalStatusName"] != DBNull.Value ? Convert.ToString(row["MaritalStatusName"]) : null,
                DIYName = row["DIYName"] != DBNull.Value ? Convert.ToString(row["DIYName"]) : null,
                MaritalStatus = row["MaritalStatus"] != DBNull.Value ? Convert.ToInt32(row["MaritalStatus"]) : 0,
                DIY = row["DIY"] != DBNull.Value ? Convert.ToInt32(row["DIY"]) : 0,
                OfficeName = row["OfficeName"] != DBNull.Value ? Convert.ToString(row["OfficeName"]) : null,
                WorkingName = row["Working"] != DBNull.Value ? Convert.ToString(row["Working"]) : null,
            };

            return familyDetails;
        }

        public static Students MappingDBTOModelGetCatechismStudentsAllDeatils(DataRow row)
        {

            Students students = new Students
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                StudentName = row["StudentName"] != DBNull.Value ? Convert.ToString(row["StudentName"]) : null,
                Class = row["Class"] != DBNull.Value ? Convert.ToInt32(row["Class"]) : 0,
                ClassName = row["ClassName"] != DBNull.Value ? Convert.ToString(row["ClassName"]) : null,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                Contact = row["ContactNo"] != DBNull.Value ? Convert.ToString(row["ContactNo"]) : null,
                School = row["School"] != DBNull.Value ? Convert.ToString(row["School"]) : null,
                Talent = row["Talent"] != DBNull.Value ? Convert.ToString(row["Talent"]) : null,
               
            };

            return students;
        }

        public static int AddParishYouth(ParishYouth parishYouth)
        {
            try
            {

                string chruchName = "";

                switch (parishYouth.ChruchName)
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
                int result = ChruchServiceDBO.InserParishYouth(parishYouth, chruchName);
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
        public static List<ParishYouth> GetAllRecordsDetails5(string churchName, string Zone, string PersonName, string Designation, string ContactDetails, string Category, string Office, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<ParishYouth> certificatesList = new List<ParishYouth>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetParishYouthRecords(churchName, Zone, PersonName, Designation, ContactDetails, Category, Office, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetParishYouthAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<ParishYouth>();
            }
        }
        public static ParishYouth MappingDBTOModelGetParishYouthAllDeatils(DataRow row)
        {

            ParishYouth familyDetails = new ParishYouth
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                Category = row["Category"] != DBNull.Value ? Convert.ToInt32(row["Category"]) : 0,
                CategoryName = row["CategoryName"] != DBNull.Value ? Convert.ToString(row["CategoryName"]) : null,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                ContactDetails = row["ContactDetails"] != DBNull.Value ? Convert.ToString(row["ContactDetails"]) : null,
                OfficeName= row["Office"] != DBNull.Value ? Convert.ToString(row["Office"]) : null,
                WorkingName = row["Working"] != DBNull.Value ? Convert.ToString(row["Working"]) : null,
            };

            return familyDetails;
        }
        //StVincentDePaulSociety
        public static int AddStVincentDePaulSociety(StVincentDePaulSociety stVincentDePaulSociety)
        {
            try
            {

                string chruchName = "";

                switch (stVincentDePaulSociety.ChruchName)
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
                int result = ChruchServiceDBO.InserStVincentDePaulSociety(stVincentDePaulSociety, chruchName);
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
        public static List<StVincentDePaulSociety> GetAllRecordsDetails6(string churchName, string Zone, string PersonName, string Designation, string Contact, string MaritalStatus, string DIY, string Working, string NatureOfBusiness, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<StVincentDePaulSociety> certificatesList = new List<StVincentDePaulSociety>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetStVincentDePaulSocietyRecords(churchName, Zone, PersonName, Designation, Contact, MaritalStatus, DIY, Working, NatureOfBusiness, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetStVincentDePaulSocietyAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<StVincentDePaulSociety>();
            }
        }
        public static StVincentDePaulSociety MappingDBTOModelGetStVincentDePaulSocietyAllDeatils(DataRow row)
        {

            StVincentDePaulSociety familyDetails = new StVincentDePaulSociety
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,
                MaritalStatus = row["MaritalStatus"] != DBNull.Value ? Convert.ToInt32(row["MaritalStatus"]) : 0,
                MaritalStatusName = row["MaritalStatusName"] != DBNull.Value ? Convert.ToString(row["MaritalStatusName"]) : null,
                DIY = row["DIY"] != DBNull.Value ? Convert.ToInt32(row["DIY"]) : 0,
                DIYName = row["DIYName"] != DBNull.Value ? Convert.ToString(row["DIYName"]) : null,
                Working= row["Working"] != DBNull.Value ? Convert.ToString(row["Working"]) : null,
                NatureOfBusiness = row["NatureOfBusiness"] != DBNull.Value ? Convert.ToString(row["NatureOfBusiness"]) : null,
            };

            return familyDetails;
        }
        public static int AddLiturgyandLectorsIncharge(LiturgyandLectorsIncharge liturgyandLectorsIncharge)
        {
            try
            {

                string chruchName = "";

                switch (liturgyandLectorsIncharge.ChruchName)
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
                int result = ChruchServiceDBO.InserLiturgyandLectorsIncharge(liturgyandLectorsIncharge, chruchName);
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
        public static List<LiturgyandLectorsIncharge> GetAllRecordsDetails7(string churchName,string Language, string Zone, string PersonName, string Designation, string ContactNo, string Id=null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<LiturgyandLectorsIncharge> certificatesList = new List<LiturgyandLectorsIncharge>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetLiturgyandLectorsInchargeRecords(churchName,Language, Zone, PersonName, Designation, ContactNo, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetLiturgyandLectorsInchargeAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<LiturgyandLectorsIncharge>();
            }
        }
        public static LiturgyandLectorsIncharge MappingDBTOModelGetLiturgyandLectorsInchargeAllDeatils(DataRow row)
        {

            LiturgyandLectorsIncharge familyDetails = new LiturgyandLectorsIncharge
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Language = row["Language"] != DBNull.Value ? Convert.ToString(row["Language"]) : null,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToString(row["Zone"]) : null,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToString(row["Designation"]) : null,
                Contact = row["ContactNo"] != DBNull.Value ? Convert.ToString(row["ContactNo"]) : null,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                LanguageName = row["LanguageName"] != DBNull.Value ? Convert.ToString(row["LanguageName"]) : null,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null
            };

            return familyDetails;
        }
        public static int AddChoirIncharges(ChoirInCharges choirIncharges)
        {
            try
            {

                string chruchName = "";

                switch (choirIncharges.ChruchName)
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
                int result = ChruchServiceDBO.InserChoirIncharges(choirIncharges, chruchName);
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
        public static List<ChoirInCharges> GetAllRecordsDetails8(string churchName, string Language, string Zone, string PersonName, string Designation, string ContactNo, string MaritalStatus, string DIY, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<ChoirInCharges> certificatesList = new List<ChoirInCharges>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetChoirInchargesRecords(churchName, Language, Zone, PersonName, Designation, ContactNo, MaritalStatus, DIY,Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetChoirInChargesAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<ChoirInCharges>();
            }
        }
        public static ChoirInCharges MappingDBTOModelGetChoirInChargesAllDeatils(DataRow row)
        {

            ChoirInCharges familyDetails = new ChoirInCharges
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Language = row["Language"] != DBNull.Value ? Convert.ToInt32(row["Language"]) : 0,
                LanguageName = row["LanguageName"] != DBNull.Value ? Convert.ToString(row["LanguageName"]) : null,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                ContactNo = row["ContactNo"] != DBNull.Value ? Convert.ToString(row["ContactNo"]) : null,
                MaritalStatus = row["MaritalStatus"] != DBNull.Value ? Convert.ToInt32(row["MaritalStatus"]) : 0,
                DIY = row["DIY"] != DBNull.Value ? Convert.ToInt32(row["DIY"]) : 0,
                MaritalStatusName = row["MaritalStatusName"] != DBNull.Value ? Convert.ToString(row["MaritalStatusName"]) : null,
                DIYName = row["DIYName"] != DBNull.Value ? Convert.ToString(row["DIYName"]) : null,
            };

            return familyDetails;
        }
        public static int AddLadiesOfCharity(LadiesOfCharity ladiesOfCharity)
        {
            try
            {

                string chruchName = "";

                switch (ladiesOfCharity.ChruchName)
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
                int result = ChruchServiceDBO.InserLadiesOfCharity(ladiesOfCharity, chruchName);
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
        public static List<LadiesOfCharity> GetAllRecordsDetails9(string churchName, string Zone, string PersonName, string Designation, string Contact, string Category, string Working, string Office, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<LadiesOfCharity> certificatesList = new List<LadiesOfCharity>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetLadiesOfCharityRecords(churchName, Zone, PersonName, Designation, Contact,Category,Working,Office,Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetLadiesOfCharityAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<LadiesOfCharity>();
            }
        }
        public static LadiesOfCharity MappingDBTOModelGetLadiesOfCharityAllDeatils(DataRow row)
        {

            LadiesOfCharity familyDetails = new LadiesOfCharity
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                Contact = row["Contact"] != DBNull.Value ? Convert.ToString(row["Contact"]) : null,
                Category = row["Category"] != DBNull.Value ? Convert.ToInt32(row["Category"]) : 0,
                CategoryName = row["CategoryName"] != DBNull.Value ? Convert.ToString(row["CategoryName"]) : null,
                WorkingName = row["Working"] != DBNull.Value ? Convert.ToString(row["Working"]) : null,
                OfficeName = row["Office"] != DBNull.Value ? Convert.ToString(row["Office"]) : null,
            };

            return familyDetails;
        }
        public static int AddKolpingSociety(KolpingSociety kolpingSociety)
        {
            try
            {

                string chruchName = "";

                switch (kolpingSociety.ChruchName)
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
                int result = ChruchServiceDBO.InserKolpingSociety(kolpingSociety, chruchName);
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
        public static List<KolpingSociety> GetAllRecordsDetails10(string churchName, string PersonName, string GroupName, string Zone, string ContactNo, string Designation, string Category, string Working, string Office, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<KolpingSociety> certificatesList = new List<KolpingSociety>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetKolpingSocietyRecords(churchName, GroupName, Designation, Zone, PersonName, ContactNo, Category, Working, Office, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetKolpingSocietyAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<KolpingSociety>();
            }
        }
        public static KolpingSociety MappingDBTOModelGetKolpingSocietyAllDeatils(DataRow row)
        {

            KolpingSociety familyDetails = new KolpingSociety
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Group = row["Group"] != DBNull.Value ? Convert.ToInt32(row["Group"]) : 0,
                GroupName = row["GroupName"] != DBNull.Value ? Convert.ToString(row["GroupName"]) : null,
                Designation = row["Designation"] != DBNull.Value ? Convert.ToInt32(row["Designation"]) : 0,
                DesignationName = row["DesignationName"] != DBNull.Value ? Convert.ToString(row["DesignationName"]) : null,
                CategoryName = row["CategoryName"] != DBNull.Value ? Convert.ToString(row["CategoryName"]) : null,
                Zone = row["Zone"] != DBNull.Value ? Convert.ToInt32(row["Zone"]) : 0,
                Category = row["Category"] != DBNull.Value ? Convert.ToInt32(row["Category"]) : 0,
                ZoneName = row["ZoneName"] != DBNull.Value ? Convert.ToString(row["ZoneName"]) : null,
                ContactNo = row["ContactNo"] != DBNull.Value ? Convert.ToString(row["ContactNo"]) : null,
                WorkingName = row["Working"] != DBNull.Value ? Convert.ToString(row["Working"]) : null,
                OfficeName = row["Office"] != DBNull.Value ? Convert.ToString(row["Office"]) : null,
            };

            return familyDetails;
        }
        public static int AddEmployment(Employment employment)
        {
            try
            {

                string chruchName = "";

                switch (employment.ChruchName)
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
                int result = ChruchServiceDBO.InserEmployment(employment, chruchName);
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
        public static List<Employment> GetAllRecordsDetails11(string churchName, string PersonName, string Gender, string RegistrationDate, string DateOfBirth, string Status,string Address)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<Employment> certificatesList = new List<Employment>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetEmploymentRecords(churchName, PersonName,Gender,RegistrationDate, DateOfBirth,Status,Address);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetEmploymentAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<Employment>();
            }
        }
        public static Employment MappingDBTOModelGetEmploymentAllDeatils(DataRow row)
        {

            Employment familyDetails = new Employment
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Gender = row["Gender"] != DBNull.Value ? Convert.ToString(row["Gender"]) : null,
                RegistrationDate = row["RegistrationDate"] != DBNull.Value ? Convert.ToString(row["RegistrationDate"]) : null,
                DateOfBirth = row["DateOfBirth"] != DBNull.Value ? Convert.ToString(row["DateOfBirth"]) : null,
                Status = row["Status"] != DBNull.Value ? Convert.ToString(row["Status"]) : null,
                Address= row["Address"] != DBNull.Value ? Convert.ToString(row["Address"]) : null,

            };

            return familyDetails;
        }
         public static int AddMatrimonialBureau(MatrimonialBureau matrimonialBureau)
        {
            try
            {

                string chruchName = "";

                switch (matrimonialBureau.ChruchName)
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
                int result = ChruchServiceDBO.InserMatrimonialBureau(matrimonialBureau, chruchName);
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
        public static List<MatrimonialBureau> GetAllRecordsDetails12(string churchName, string PersonName, string Gender, string RegistrationDate, string DateOfBirth, string Status, string Address)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<MatrimonialBureau> certificatesList = new List<MatrimonialBureau>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetMatrimonialBureauRecords(churchName, PersonName, Gender, RegistrationDate, DateOfBirth, Status, Address);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetMatrimonialBureauAllDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<MatrimonialBureau>();
            }
        }
        public static MatrimonialBureau MappingDBTOModelGetMatrimonialBureauAllDeatils(DataRow row)
        {

            MatrimonialBureau familyDetails = new MatrimonialBureau
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                PersonName = row["PersonName"] != DBNull.Value ? Convert.ToString(row["PersonName"]) : null,
                Gender = row["Gender"] != DBNull.Value ? Convert.ToString(row["Gender"]) : null,
                RegistrationDate = row["RegistrationDate"] != DBNull.Value ? Convert.ToString(row["RegistrationDate"]) : null,
                DateOfBirth = row["DateOfBirth"] != DBNull.Value ? Convert.ToString(row["DateOfBirth"]) : null,
                Status = row["Status"] != DBNull.Value ? Convert.ToString(row["Status"]) : null,
                Address = row["Address"] != DBNull.Value ? Convert.ToString(row["Address"]) : null,

            };

            return familyDetails;
        }
        #region Donation
        public static List<DonationMaster> GetAllDeonationDeatils(string churchName, string DonarName, string DonarContact, string DonarEmail, string DonarAddress, string PaidAmount, string PaymentMode, string Id = null)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<DonationMaster> certificatesList = new List<DonationMaster>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetDonationRecords(churchName, DonarName, DonarContact, DonarEmail, DonarAddress, PaidAmount, PaymentMode, Id);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetDonationDeatils(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<DonationMaster>();
            }
        }

        public static DonationMaster MappingDBTOModelGetDonationDeatils(DataRow row)
        {
            DonationMaster donationMaster = new DonationMaster
            {
                DonationId = row["DonationId"] != DBNull.Value ? Convert.ToInt64(row["DonationId"]) : 0,
                DonarName = row["DonarName"] != DBNull.Value ? Convert.ToString(row["DonarName"]) : null,
                DonarContact = row["DonarContact"] != DBNull.Value ? Convert.ToString(row["DonarContact"]) : null,
                DonarEmail = row["DonarEmail"] != DBNull.Value ? Convert.ToString(row["DonarEmail"]) : null,
                DonarAddress = row["DonarAddress"] != DBNull.Value ? Convert.ToString(row["DonarAddress"]) : null,
                DonarCountry = row["DonarCountry"] != DBNull.Value ? Convert.ToString(row["DonarCountry"]) : null,
                DonarPANCardNo = row["DonarPANCardNo"] != DBNull.Value ? Convert.ToString(row["DonarPANCardNo"]) : null,
                DonarGSTNo = row["DonarGSTNo"] != DBNull.Value ? Convert.ToString(row["DonarGSTNo"]) : null,
                DonationType = row["DonationType"] != DBNull.Value ? Convert.ToString(row["DonationType"]) : null,
                PaymentMode = row["PaymentMode"] != DBNull.Value ? Convert.ToString(row["PaymentMode"]) : null,
                PaidAmount = row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0,
                Description = row["Description"] != DBNull.Value ? Convert.ToString(row["Description"]) : null,
                ChequeNo = row["ChequeNo"] != DBNull.Value ? Convert.ToString(row["ChequeNo"]) : null,
                BankName = row["BankName"] != DBNull.Value ? Convert.ToString(row["BankName"]) : null,
                IFSCCode = row["IFSCCode"] != DBNull.Value ? Convert.ToString(row["IFSCCode"]) : null,
                TransactionNo = row["TransactionNo"] != DBNull.Value ? Convert.ToString(row["TransactionNo"]) : null,
                TransactionDate = row["TransactionDate"] != DBNull.Value ? Convert.ToDateTime(row["TransactionDate"]) : (DateTime?)null,
                IsActive = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]),
                CreatedDate = row["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(row["CreatedDate"]) : (DateTime?)null,
                CreatedBy = row["CreatedBy"] != DBNull.Value ? Convert.ToString(row["CreatedBy"]) : null,
                UpdatedBy = row["UpdatedBy"] != DBNull.Value ? Convert.ToString(row["UpdatedBy"]) : null,
                UpdatedDate = row["UpdatedDate"] != DBNull.Value ? Convert.ToDateTime(row["UpdatedDate"]) : (DateTime?)null
            };


            return donationMaster;
        }
        public static int AddUpdateDonation(DonationMaster donationMaster)
        {
            try
            {

                string chruchName = "";

                switch (donationMaster.ChurchName)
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
                int result = ChruchServiceDBO.InsertOrUpdateDonation(donationMaster, chruchName);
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
        #endregion Donation
        public static List<CalendarEvent> GetAllCalendarEvents()
        {
            List<CalendarEvent> events = new List<CalendarEvent>();
            try
            {
                DataTable dt = ChruchServiceDBO.GetCalendarEvents("1");
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        events.Add(new CalendarEvent
                        {
                            ID = row["ID"] != DBNull.Value ? Convert.ToInt32(row["ID"]) : 0,
                            CalendarName = row["CalendarName"] != DBNull.Value ? row["CalendarName"].ToString() : "",
                            CalendarDate = row["CalendarDate"] != DBNull.Value ? Convert.ToDateTime(row["CalendarDate"]) : DateTime.MinValue,
                            CalendarType = row["CalendarType"] != DBNull.Value ? row["CalendarType"].ToString() : ""
                        });
                    }
                }
                else
                {
                    return new List<CalendarEvent>();
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
            }
            return events;
        }


        // Get by ID
        public static CalendarEvent GetCalendarEventByID(int id)
        {
            CalendarEvent calendar = null;
            try
            {
                DataTable dt = ChruchServiceDBO.GetCalendarEventByID(id, "1");
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    calendar = new CalendarEvent
                    {
                        ID = Convert.ToInt32(row["ID"]),
                        CalendarName = row["CalendarName"].ToString(),
                        CalendarDate = Convert.ToDateTime(row["CalendarDate"]),
                        CalendarType = row["CalendarType"].ToString()
                    };
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
            }
            return calendar;
        }

        // Add new event
        public static int AddCalendarEvent(CalendarEvent calendar)
        {
            try
            {
                return ChruchServiceDBO.InsertCalendarEvent(calendar, "1");
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        // Update event
        public static int UpdateCalendarEvent(CalendarEvent calendar)
        {
            try
            {
                return ChruchServiceDBO.UpdateCalendarEvent(calendar, "1");
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        // Delete event
        public static int DeleteCalendarEvent(int id)
        {
            try
            {
                return ChruchServiceDBO.DeleteCalendarEvent(id, "1");
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static List<dynamic> GetAllHistory()
        {
            List<dynamic> list = new List<dynamic>();
            DataTable dt = ChruchServiceDBO.GetAllHistory("1");

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    ID = Convert.ToInt32(row["ID"]),
                    Topic = row["Topic"].ToString(),
                    History = row["History"].ToString(),
                    Image = row["Image"].ToString(),
                    Document = row["Document"].ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"]).ToString("dd/MM/yyyy"),
                    ModifiedDate = row["ModifiedDate"] == DBNull.Value ? "" : Convert.ToDateTime(row["ModifiedDate"]).ToString("dd/MM/yyyy")
                });
            }

            return list;
        }


        public static HistoryModel GetHistoryByID(int id)
        {
            DataTable dt = ChruchServiceDBO.GetHistoryByID(id, "1");
            if (dt.Rows.Count == 0) return null;
            DataRow row = dt.Rows[0];
            return new HistoryModel
            {
                ID = Convert.ToInt32(row["ID"]),
                Topic = row["Topic"].ToString(),
                History = row["History"].ToString(),
                Image = row["Image"].ToString(),
                Document = row["Document"].ToString(),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                ModifiedDate = row["ModifiedDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["ModifiedDate"])
            };
        }

        public static int AddHistory(HistoryModel h) => ChruchServiceDBO.InsertHistory(h, "1");
        public static int UpdateHistory(HistoryModel h) => ChruchServiceDBO.UpdateHistory(h, "1");
        public static int DeleteHistory(int id) => ChruchServiceDBO.DeleteHistory(id, "1");


    }
}

