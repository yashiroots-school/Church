using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Baptism;
using PSP.Models.Chruch.HolyCommunion;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Web;

namespace PSP.BusinessLogic.Chruch
{
    public class HolyCommunionBL
    {
        public static int AddHolyCommunionDetails(FHC familyViewModel)
        {
            try
            {
                int result = ChruchServiceDBO.InsertHolyCommunionDetails(familyViewModel, familyViewModel.ChurchName);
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
        public static int UpdateHolyCommunionDetails(FHC familyViewModel)
        {
            try
            {
                int result = ChruchServiceDBO.UpdateHolyCommunionDetails(familyViewModel, familyViewModel.ChurchName);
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
        public static List<ViewHolyCommunionViewModel> GetHolyDetailsListByName(string chruchName, string Name)
        {
            try
            {

                List<ViewHolyCommunionViewModel> baptismList = new List<ViewHolyCommunionViewModel>();
                DataTable resultDT = new DataTable();

                resultDT = ChruchServiceDBO.GetHolyDetailsByName(chruchName, Name);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModelViewHolyDetails(drow));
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

        public static ViewHolyCommunionViewModel MappingDBTOModelViewHolyDetails(DataRow row)
        {

            ViewHolyCommunionViewModel familyViewDetails = new ViewHolyCommunionViewModel();
            //  familyViewDetails.RegistrationNumber = Convert.ToInt16(row["ID"]);
            familyViewDetails.FirstName = Convert.ToString(row["Name"]);
            var date = Convert.ToDateTime(row["DateoffirstCommunion"]).ToShortDateString();
            if (date != "1/1/1900")
            {
                // familyViewDetails.DateoffirstCommunion = date;
            }
            // familyViewDetails.PlaceoffirstCommunion = Convert.ToString(row["PlaceoffirstCommunion"]);
            return familyViewDetails;

        }

        public static List<ViewHolyCommunionViewModel> GetHolyByID(string churchName,string regNo, string name, DateTime? dateOfBirth)
        {
            try
            {
                List<ViewHolyCommunionViewModel> holyDetailsList = new List<ViewHolyCommunionViewModel>();
                DataTable resultDTHOF = ChruchServiceDBO.GetHolyDetailsByID(churchName ,regNo, name, dateOfBirth);
                foreach (DataRow drow in resultDTHOF.Rows)
                {
                    holyDetailsList.Add(MappingDBTOModelViewHolyDetailsByID(drow));
                }
                return holyDetailsList;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new List<ViewHolyCommunionViewModel>();
            }
        }
        public static ViewHolyCommunionViewModel MappingDBTOModelViewHolyDetailsByID(DataRow row)
        {
            ViewHolyCommunionViewModel holyViewDetails = new ViewHolyCommunionViewModel();
            holyViewDetails.ID = Convert.ToInt32(row["ID"]);
            holyViewDetails.RegistrationNumber = Convert.ToString(row["RegistrationNumber"]);
            holyViewDetails.FirstName = Convert.ToString(row["FirstName"]);
            holyViewDetails.LastName = Convert.ToString(row["LastName"]);
            holyViewDetails.Place = Convert.ToString(row["Place"]);
            holyViewDetails.BillId= Convert.ToString(row["BillId"]);

            if (row["Dob"] != DBNull.Value) // Changed from "DateOfFHC" to "DOb"
            {
                holyViewDetails.Dob = Convert.ToDateTime(row["Dob"]); // Updated to set DOb
            }
            else
            {
                holyViewDetails.Dob = DateTime.MinValue;
            }
            //holyViewDetails.TotalRecords = Convert.ToInt32(row["TotalRecords"]);
            //holyViewDetails.TotalRecords = Convert.ToInt32(row["TotalRecords"]);
            return holyViewDetails;
        }


        public static FHC GetHolyDetails(string churchName, string RegistrationNo)
        {
            try
            {
                FHC holyDetails = new FHC();
                DataSet resultDS = ChruchServiceDBO.GetHolyDetailsByReg(churchName, RegistrationNo);

                if (resultDS != null && resultDS.Tables.Count > 0)
                {
                    DataTable fhcTable = resultDS.Tables[0];
                    if (fhcTable.Rows.Count > 0)
                    {
                        holyDetails = MappingDBTOModeHolyDetailsByID(fhcTable.Rows[0]);
                    }

                    if (resultDS.Tables.Count > 1)
                    {
                        DataTable fhcReportTable = resultDS.Tables[1];
                        holyDetails.FHCReport = new List<FHCReport>();

                        foreach (DataRow row in fhcReportTable.Rows)
                        {
                            var report = new FHCReport
                            {
                                IssueDate = Convert.ToDateTime(row["IssueDate"]),
                                Remark = row["Remark"].ToString()
                            };
                            holyDetails.FHCReport.Add(report);
                        }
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

        private static FHC MappingDBTOModeHolyDetailsByID(DataRow row)
        {
            if (row == null)
            {
                return null;
            }

            return new FHC
            {
                RegistrationNumber = row["RegistrationNumber"] != DBNull.Value ? row["RegistrationNumber"].ToString() : string.Empty,
                Place = row["Place"] != DBNull.Value ? row["Place"].ToString() : string.Empty,
                DateOfFHC = row["DateOfFHC"] != DBNull.Value ? Convert.ToDateTime(row["DateOfFHC"]) : DateTime.MinValue,
                Minister = row["Minister"] != DBNull.Value ? row["Minister"].ToString() : string.Empty,
                Parish = row["Parish"] != DBNull.Value ? row["Parish"].ToString() : string.Empty,
                Church = row["Church"] != DBNull.Value ? row["Church"].ToString() : string.Empty,
                FirstName = row["FirstName"] != DBNull.Value ? row["FirstName"].ToString() : string.Empty,
                LastName = row["LastName"] != DBNull.Value ? row["LastName"].ToString() : string.Empty,
                Dob = row["Dob"] != DBNull.Value ? Convert.ToDateTime(row["Dob"]) : DateTime.MinValue,
                Gender = row["Gender"] != DBNull.Value ? row["Gender"].ToString() : string.Empty,
                Age = row["Age"] != DBNull.Value ? row["Age"].ToString() : string.Empty,
                ParishBaptism = row["ParishBaptism"] != DBNull.Value ? row["ParishBaptism"].ToString() : string.Empty,
                PlaceOfBirth = row["PlaceOfBirth"] != DBNull.Value ? row["PlaceOfBirth"].ToString() : string.Empty,
                PlaceOfBaptism = row["PlaceOfBaptism"] != DBNull.Value ? row["PlaceOfBaptism"].ToString() : string.Empty,
                DateOfBaptism = row["DateOfBaptism"] != DBNull.Value ? Convert.ToDateTime(row["DateOfBaptism"]) : DateTime.MinValue,
                Father = row["Father"] != DBNull.Value ? row["Father"].ToString() : string.Empty,
                Mother = row["Mother"] != DBNull.Value ? row["Mother"].ToString() : string.Empty,
                Notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : string.Empty,
                ChurchName = row["ChurchName"] != DBNull.Value ? row["ChurchName"].ToString() : string.Empty,
                // FHCReport = new List<FHCReport>() 
            };
        }



        public static List<ViewHolyCommunionViewModel> DeleteHolyByID(string churchName, string registrationNumber)
        {
            try
            {
                List<ViewHolyCommunionViewModel> baptismList = new List<ViewHolyCommunionViewModel>();
                DataTable resultDT = ChruchServiceDBO.DeleteHolyCommunionByID(churchName, registrationNumber);

                if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
                {
                    foreach (DataRow drow in resultDT.Rows)
                    {

                        baptismList.Add(MappingDBTOModeHolyDetailsByReg(drow));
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

        public static ViewHolyCommunionViewModel MappingDBTOModeHolyDetailsByReg(DataRow row)
        {
            ViewHolyCommunionViewModel holyViewDetails = new ViewHolyCommunionViewModel();
            holyViewDetails.RegistrationNumber = row["RegistrationNumber"].ToString();
            holyViewDetails.FirstName = row["FirstName"].ToString();
            holyViewDetails.LastName = row["LastName"].ToString();
            holyViewDetails.Place = row["Place"].ToString();

            if (row["Dob"] != DBNull.Value) // Changed from "DateOfFHC" to "DOb"
            {
                holyViewDetails.Dob = Convert.ToDateTime(row["Dob"]); // Updated to set DOb
            }
            else
            {
                holyViewDetails.Dob = DateTime.MinValue;
            }
            return holyViewDetails;
        }






        //public static FHC MappingDBTOModeHolyDetailsByID(DataRow row)
        //{
        //    var holyDetails = new FHC
        //    {
        //        ChurchName = row["ChurchName"] != DBNull.Value ? row["ChurchName"].ToString() : string.Empty,
        //        RegistrationNumber = row["RegistrationNumber"] != DBNull.Value ? row["RegistrationNumber"].ToString() : string.Empty,
        //        Place = row["Place"] != DBNull.Value ? row["Place"].ToString() : string.Empty,
        //        DateOfFHC = row["DateOfFHC"] != DBNull.Value ? Convert.ToDateTime(row["DateOfFHC"]) : DateTime.MinValue,
        //        Minister = row["Minister"] != DBNull.Value ? row["Minister"].ToString() : string.Empty,
        //        Parish = row["Parish"] != DBNull.Value ? row["Parish"].ToString() : string.Empty,
        //        Church = row["Church"] != DBNull.Value ? row["Church"].ToString() : string.Empty,
        //        FirstName = row["FirstName"] != DBNull.Value ? row["FirstName"].ToString() : string.Empty,
        //        LastName = row["LastName"] != DBNull.Value ? row["LastName"].ToString() : string.Empty,
        //        Dob = row["Dob"] != DBNull.Value ? Convert.ToDateTime(row["Dob"]) : DateTime.MinValue,
        //        Gender = row["Gender"] != DBNull.Value ? row["Gender"].ToString() : string.Empty,
        //        Age = row["Age"] != DBNull.Value ? row["Age"].ToString() : string.Empty,
        //        ParishBaptism = row["ParishBaptism"] != DBNull.Value ? row["ParishBaptism"].ToString() : string.Empty,
        //        PlaceOfBirth = row["PlaceOfBirth"] != DBNull.Value ? row["PlaceOfBirth"].ToString() : string.Empty,
        //        PlaceOfBaptism = row["PlaceOfBaptism"] != DBNull.Value ? row["PlaceOfBaptism"].ToString() : string.Empty,
        //        DateOfBaptism = row["DateOfBaptism"] != DBNull.Value ? Convert.ToDateTime(row["DateOfBaptism"]) : DateTime.MinValue,
        //        Father = row["Father"] != DBNull.Value ? row["Father"].ToString() : string.Empty,
        //        Mother = row["Mother"] != DBNull.Value ? row["Mother"].ToString() : string.Empty,
        //        Notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : string.Empty
        //    };

        //    // You might need to handle FHCReport if it is also returned in the DataTable
        //    // Assuming FHCReport details are stored in a separate DataTable and associated by RegistrationNumber
        //    var fhcReports = new List<FHCReport>();

        //    // Example for adding FHCReport details
        //    // This part depends on how the FHCReport data is structured and associated with the main record.
        //    // For demonstration, let's assume there's another DataTable named 'resultFHCReportDT' with FHCReport data.

        //    DataTable resultFHCReportDT = ChruchServiceDBO.GetFHCReportByRegistrationNumber(holyDetails.RegistrationNumber);

        //    if (resultFHCReportDT != null && resultFHCReportDT.Rows.Count > 0)
        //    {
        //        foreach (DataRow reportRow in resultFHCReportDT.Rows)
        //        {
        //            var report = new FHCReport
        //            {
        //                IssueDate = reportRow["IssueDate"] != DBNull.Value ? Convert.ToDateTime(reportRow["IssueDate"]) : DateTime.MinValue,
        //                Remark = reportRow["Remark"] != DBNull.Value ? reportRow["Remark"].ToString() : string.Empty
        //            };

        //            fhcReports.Add(report);
        //        }
        //    }

        //    holyDetails.FHCReport = fhcReports;

        //    return holyDetails;
        //}



        //public static List<ViewHolyCommunionViewModel> DeleteHolyByID(string chruchName, int id)
        //{
        //    try
        //    {

        //        List<ViewHolyCommunionViewModel> baptismList = new List<ViewHolyCommunionViewModel>();
        //        DataTable resultDT = new DataTable();

        //        resultDT = ChruchServiceDBO.DeleteGetDataTableHoly(chruchName, id);

        //        if (resultDT != null && resultDT.Rows != null && resultDT.Rows.Count > 0)
        //        {

        //            foreach (DataRow drow in resultDT.Rows)
        //            {

        //                baptismList.Add(MappingDBTOModelViewHolyDetails(drow));
        //            }

        //        }

        //        return baptismList;

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return null;
        //    }

        //}

    }
}