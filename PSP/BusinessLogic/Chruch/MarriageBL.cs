using PSP.DataBaseLogic;
using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Community;
using PSP.Models.Chruch.Family;
using PSP.Models.Chruch.Marriage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class MarriageBL
    {
        public static int AddMarriageDetails(MarriageFormModel MarriageViewModel)
        {
            try
            {

                //string chruchName = " ";

                //switch (MarriageViewModel.ChruchName)
                //{
                //    case "St.JOHN THE EVANLIST CHURCH":
                //        chruchName = "1";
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
                int result = ChruchServiceDBO.InsertMarriageFormDetails(MarriageViewModel, MarriageViewModel.ChurchName);
                if (result > 0)
                {
                    return result;
                }
                else
                {
                    return result;
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;

            }
        }

        public static int UpdateMarriageDetails(MarriageFormModel familyViewModel)
        {
            try
            {

                

                //switch (familyViewModel.ChurchName)
                //{
                //    case "St.JOHN THE EVANLIST CHURCH":
                //        chruchName = "1";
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
                int result = ChruchServiceDBO.UpdateMarriageDetails(familyViewModel, familyViewModel.ChurchName);
                if (result > 0 || result == -1)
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

        public static List<ViewMarriageModule> GetMarriageListByBrideGroomname(string chruchName, string Name)
        {
            try
            {

                List<ViewMarriageModule> baptismList = new List<ViewMarriageModule>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetMarriageDetailsByBrideGroomName(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewMarriageDetailsDetails(drow));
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

        public static List<ViewMarriageModule> GetMarriageListByBridename(string chruchName, string Name)
        {
            try
            {

                List<ViewMarriageModule> baptismList = new List<ViewMarriageModule>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetMarriageDetailsByBrideName(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewMarriageDetailsDetails(drow));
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

        public static ViewMarriageModule MappingDBTOModelViewMarriageDetailsDetails(DataRow row)
        {

            ViewMarriageModule familyViewDetails = new ViewMarriageModule();
            // familyViewDetails.ID = Convert.ToInt16(row["ID"]);
            familyViewDetails.BridegroomName = Convert.ToString(row["BridegroomName"]);
            familyViewDetails.BrideName = Convert.ToString(row["BrideName"]);
            var date = Convert.ToDateTime(row["Dateofmarriage"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                //familyViewDetails.Dateofmarriage = date;
            }
            // familyViewDetails.Placeofmarriage = Convert.ToString(row["Placeofmarriage"]);
            return familyViewDetails;

        }

        public static MarriageFormModel GetMarriageByID(string RegistrationNo, string ChurchName)
        {
            try
            {
                MarriageFormModel holyDetails = new MarriageFormModel();
                DataSet resultDS = new DataSet();
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNo", SqlDbType.VarChar)
            {
                Direction = ParameterDirection.Input,
                Value = RegistrationNo
            }
                };

                ServiceDBO obService = new ServiceDBO(ChurchName, 0);
                resultDS = obService.Return_DataSet("GetMarriageDetailsByRegNo", param);

                if (resultDS != null && resultDS.Tables.Count > 0)
                {
                    DataTable marriageRecordsDT = resultDS.Tables[0];
                    DataTable marriageReportsDT = resultDS.Tables[1];

                    if (marriageRecordsDT.Rows.Count > 0)
                    {
                        DataRow recordRow = marriageRecordsDT.Rows[0];
                        holyDetails = MappingDBTOModelViewmarriageDetailsByID(recordRow, marriageReportsDT);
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

        public static MarriageFormModel GetMarriageCertificateByID(string RegistrationNo, string ChurchName)
        {
            try
            {
                MarriageFormModel holyDetails = new MarriageFormModel();
                DataSet resultDS = new DataSet();
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNo", SqlDbType.VarChar)
            {
                Direction = ParameterDirection.Input,
                Value = RegistrationNo
            }
                };

                ServiceDBO obService = new ServiceDBO(ChurchName, 0);
                resultDS = obService.Return_DataSet("GetMarriageCertificDetailsByRegNo", param);

                if (resultDS != null && resultDS.Tables.Count > 0)
                {
                    DataTable marriageRecordsDT = resultDS.Tables[0];
                    DataTable marriageReportsDT = resultDS.Tables[1];

                    if (marriageRecordsDT.Rows.Count > 0)
                    {
                        DataRow recordRow = marriageRecordsDT.Rows[0];
                        holyDetails = MappingDBTOModelViewmarriageDetailsByID(recordRow, marriageReportsDT);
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
        public static MarriageFormModel GetPreMarriageCertificateByID(string RegistrationNo, string ChurchName)
        {
            try
            {
                MarriageFormModel holyDetails = new MarriageFormModel();
                DataSet resultDS = new DataSet();
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@RegistrationNo", SqlDbType.VarChar)
            {
                Direction = ParameterDirection.Input,
                Value = RegistrationNo
            }
                };

                ServiceDBO obService = new ServiceDBO(ChurchName, 0);
                resultDS = obService.Return_DataSet("GetpreMarriageCertificDetailsByRegNo", param);

                if (resultDS != null && resultDS.Tables.Count > 0)
                {
                    DataTable marriageRecordsDT = resultDS.Tables[0];
                    DataTable marriageReportsDT = resultDS.Tables[1];

                    if (marriageRecordsDT.Rows.Count > 0)
                    {
                        DataRow recordRow = marriageRecordsDT.Rows[0];
                        holyDetails = MappingDBTOModelViewmarriageDetailsByID(recordRow, marriageReportsDT);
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
        private static int? SafeToInt(object value)
        {
            if (value == null || value == DBNull.Value) return null;

            int result;
            return int.TryParse(value.ToString(), out result) ? result : (int?)null;
        }

        public static MarriageFormModel MappingDBTOModelViewmarriageDetailsByID(DataRow row, DataTable marriageReports)
        {
            var holyViewDetails = new MarriageFormModel
            {
                // Mapping other fields
                ChurchName = Convert.ToString(row["ChurchName"]),
                RegistrationNo = Convert.ToString(row["RegistrationNo"]),
                PlaceOfMarriage = Convert.ToString(row["PlaceOfMarriage"]),
                DateOfMarriage = row["DateOfMarriage"] != DBNull.Value ? Convert.ToDateTime(row["DateOfMarriage"]) : (DateTime?)null,
                MinisterOfMarriage = Convert.ToString(row["MinisterOfMarriage"]),
                ChurchOfMarriage = Convert.ToString(row["ChurchOfMarriage"]),
                IsReligionConversion = Convert.ToString(row["IsReligionConversion"]),
                BridegroomBaptismParish = Convert.ToString(row["BridegroomBaptismParish"]),
                BrideBaptismParish = Convert.ToString(row["BrideBaptismParish"]),
                BridegroomParish = Convert.ToString(row["BridegroomParish"]),
                BrideParish = Convert.ToString(row["BrideParish"]),
                BridegroomName = Convert.ToString(row["BridegroomName"]),
                BrideName = Convert.ToString(row["BrideName"]),
                BridegroomSurname = Convert.ToString(row["BridegroomSurname"]),
                BrideSurname = Convert.ToString(row["BrideSurname"]),
                BridegroomDOB = row["BridegroomDOB"] != DBNull.Value ? Convert.ToDateTime(row["BridegroomDOB"]) : (DateTime?)null,
                BrideDOB = row["BrideDOB"] != DBNull.Value ? Convert.ToDateTime(row["BrideDOB"]) : (DateTime?)null,
                BridegroomAge = SafeToInt(row["BridegroomAge"]),
                //BrideAge = row["BrideAge"] != DBNull.Value ? Convert.ToInt32(row["BrideAge"]) : (int?)null,
                BrideAge = SafeToInt(row["BrideAge"]),
                BridegroomPOB = Convert.ToString(row["BridegroomPOB"]),
                BridePOB = Convert.ToString(row["BridePOB"]),
                BridegroomStatus = Convert.ToString(row["BridegroomStatus"]),
                BrideStatus = Convert.ToString(row["BrideStatus"]),
                BridegroomDofBaptism = row["BridegroomDofBaptism"] != DBNull.Value ? Convert.ToDateTime(row["BridegroomDofBaptism"]) : (DateTime?)null,
                BrideDofBaptism = row["BrideDofBaptism"] != DBNull.Value ? Convert.ToDateTime(row["BrideDofBaptism"]) : (DateTime?)null,
                BridegroomCofBaptism = Convert.ToString(row["BridegroomCofBaptism"]),
                BrideCofBaptism = Convert.ToString(row["BrideCofBaptism"]),
                BridegroomDofConfirmation = row["BridegroomDofConfirmation"] != DBNull.Value ? Convert.ToDateTime(row["BridegroomDofConfirmation"]) : (DateTime?)null,
                BrideCofConfirmation = row["BrideCofConfirmation"] != DBNull.Value ? Convert.ToDateTime(row["BrideCofConfirmation"]) : (DateTime?)null,
                BridegroomPofConfirmation = Convert.ToString(row["BridegroomPofConfirmation"]),
                BridePofConfirmation = Convert.ToString(row["BridePofConfirmation"]),
                BridegroomOccupation = Convert.ToString(row["BridegroomOccupation"]),
                BrideOccupation = Convert.ToString(row["BrideOccupation"]),
                BridegroomReAddress = Convert.ToString(row["BridegroomReAddress"]),
                BrideReAddress = Convert.ToString(row["BrideReAddress"]),
                BridegroomCountry = Convert.ToString(row["BridegroomCountry"]),
                BrideCountry = Convert.ToString(row["BrideCountry"]),
                BridegroomFName = Convert.ToString(row["BridegroomFName"]),
                BrideFName = Convert.ToString(row["BrideFName"]),
                BridegroomMName = Convert.ToString(row["BridegroomMName"]),
                BrideMName = Convert.ToString(row["BrideMName"]),
                AttendedCourse = Convert.ToString(row["AttendedCourse"]),
                BridegroomWName = Convert.ToString(row["BridegroomWName"]),
                BrideWName = Convert.ToString(row["BrideWName"]),
                BridegroomDomicile = Convert.ToString(row["BridegroomDomicile"]),
                BrideDomicile = Convert.ToString(row["BrideDomicile"]),
                BannLicence = SafeToInt(row["BannLicence"]),
                BannLicenceName = Convert.ToString(row["BannLicence"]),
                Impediments = Convert.ToString(row["Impediments"]),
                Notes = Convert.ToString(row["Notes"]),
                MarriageReport = marriageReports.AsEnumerable()
                                              .Select(r => new MarriageReport
                                              {
                                                  IssueDate = r.Field<DateTime?>("IssueDate"),
                                                  Remark = r.Field<string>("Remark")
                                              }).ToList()
            };

            return holyViewDetails;
        }



        private static List<MarriageReport> MapMarriageReports(DataTable marriageReportsTable)
        {
            var reports = new List<MarriageReport>();

            foreach (DataRow row in marriageReportsTable.Rows)
            {
                var report = new MarriageReport
                {
                    IssueDate = row["IssueDate"] != DBNull.Value ? Convert.ToDateTime(row["IssueDate"]) : (DateTime?)null,
                    Remark = Convert.ToString(row["Remark"])
                };

                reports.Add(report);
            }

            return reports;
        }


        public static AddMarriageView MappingDBTOModelViewmarriageDetailsByID(DataRow row)
        {
            AddMarriageView holyViewDetails = new AddMarriageView();
            holyViewDetails.BrideDomicile = Convert.ToString(row["BrideDomicile"]);
            holyViewDetails.BrideFatherName = Convert.ToString(row["BrideFatherName"]);
            holyViewDetails.BrideFatherSurName = Convert.ToString(row["BrideFatherSurName"]);
            holyViewDetails.BridegDOBAge = Convert.ToString(row["BridegDOBAge"]);
            holyViewDetails.BridegroomDOBAge = Convert.ToString(row["BridegroomDOBAge"]);
            holyViewDetails.BridegroomDomicile = Convert.ToString(row["BridegroomDomicile"]);
            holyViewDetails.BridegroomFatherName = Convert.ToString(row["BridegroomFatherName"]);
            holyViewDetails.BridegroomFatherSurName = Convert.ToString(row["BridegroomFatherSurName"]);
            holyViewDetails.BridegroomMotherName = Convert.ToString(row["BridegroomMotherName"]);
            holyViewDetails.BridegroomMotherSurName = Convert.ToString(row["BridegroomMotherSurName"]);
            holyViewDetails.BridegroomName = Convert.ToString(row["BridegroomName"]);
            holyViewDetails.BridegroomNationality = Convert.ToString(row["BridegroomNationality"]);
            holyViewDetails.BridegroomOccupation = Convert.ToString(row["BridegroomOccupation"]);
            holyViewDetails.BridegroomReligion = Convert.ToString(row["BridegroomReligion"]);
            holyViewDetails.BrideMotherName = Convert.ToString(row["BrideMotherName"]);
            holyViewDetails.BrideMotherSurName = Convert.ToString(row["BrideMotherSurName"]);
            holyViewDetails.BrideName = Convert.ToString(row["BrideName"]);
            holyViewDetails.BrideNationality = Convert.ToString(row["BrideNationality"]);
            holyViewDetails.BrideOccupation = Convert.ToString(row["BrideOccupation"]);
            holyViewDetails.BrideReligion = Convert.ToString(row["BrideReligion"]);
            holyViewDetails.ChruchName = Convert.ToString(row["ChruchName"]);
            var date = Convert.ToDateTime(row["Dateofmarriage"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                holyViewDetails.DateofmarriageStr = date;
            }

            holyViewDetails.Marriageheldattheparishof = Convert.ToString(row["Marriageheldattheparishof"]);
            holyViewDetails.Placeofmarriage = Convert.ToString(row["Placeofmarriage"]);
            holyViewDetails.RegisterNo = Convert.ToString(row["RegisterNo"]);
            holyViewDetails.Surname = Convert.ToString(row["Surname"]);
            holyViewDetails.WitnessDomicile1 = Convert.ToString(row["WitnessDomicile1"]);
            holyViewDetails.WitnessDomicile2 = Convert.ToString(row["WitnessDomicile2"]);
            holyViewDetails.Remarks = Convert.ToString(row["Remarks"]);
            holyViewDetails.WitnessName1 = Convert.ToString(row["WitnessName1"]);
            holyViewDetails.WitnessName2 = Convert.ToString(row["WitnessName2"]);
            holyViewDetails.Minister = Convert.ToString(row["Minister"]);
            holyViewDetails.WitnessSurName1 = Convert.ToString(row["WitnessSurName1"]);
            holyViewDetails.WitnessSurName2 = Convert.ToString(row["WitnessSurName2"]);
            holyViewDetails.BSurname = Convert.ToString(row["BrideSurname"]);
            return holyViewDetails;

        }

        public static List<ViewMarriageModule> DeleteMarriageById(string chruchName, string RegistrationNo)
        {
            try
            {

                List<ViewMarriageModule> baptismList = new List<ViewMarriageModule>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.DeleteGetDataTableMarriage(chruchName, RegistrationNo);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewMarriageDetailsDetails(drow));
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


        //public static List<ViewMarriageModule> GetAllRecordsBy()
        //{


        //}

        public static List<ViewMarriageModule> GetAllRecordsDeatils(string churchName, string registrationNo, string bridegroomName, string brideName, DateTime? dateOfMarriage, int pageNumber, int pageSize)
        {
            try
            {
                List<ViewMarriageModule> certificatesList = new List<ViewMarriageModule>();
                DataTable resultDt = ChruchServiceDBO.GetMarriageAllDeatils(churchName, registrationNo, bridegroomName, brideName, dateOfMarriage, pageNumber, pageSize);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    foreach (DataRow row in resultDt.Rows)
                    {
                        certificatesList.Add(MappingDBTOModelGetMarriageAllDetails(row));
                    }
                }
                return certificatesList;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new List<ViewMarriageModule>();
            }
        }
        public static ViewMarriageModule MappingDBTOModelGetMarriageAllDetails(DataRow row)
        {
            
            ViewMarriageModule marriageModule = new ViewMarriageModule();

            marriageModule.Id=Convert.ToInt32(row["Id"]);
            marriageModule.RegistrationNo = Convert.ToString(row["RegistrationNo"]); // Ensure column name matches the database
            marriageModule.ChruchName = Convert.ToString(row["ChurchName"]); // Ensure column name matches the database
            marriageModule.BridegroomName = Convert.ToString(row["BridegroomName"]); // Ensure column name matches the database
            marriageModule.BrideName = Convert.ToString(row["BrideName"]); // Ensure column name matches the database
            marriageModule.BillNo = Convert.ToString(row["BillId"]);
            // Handle DateOfMarriage with nullable DateTime
            object dateObj = row["DateOfMarriage"];
            if (dateObj != DBNull.Value)
            {
                marriageModule.DateOfMarriage = Convert.ToDateTime(dateObj);
            }
            else
            {
                marriageModule.DateOfMarriage = null; // Nullable DateTime, so this is fine
            }

            marriageModule.PlaceOfMarriage = Convert.ToString(row["PlaceOfMarriage"]); // Ensure column name matches the database

            return marriageModule;
        }


    }
}