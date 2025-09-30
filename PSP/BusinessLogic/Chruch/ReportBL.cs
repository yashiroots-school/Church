using Microsoft.Ajax.Utilities;
using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.BusinessLogic.Chruch
{
   public class ReportBL
    {
        public static DataTable GetChurchDetails(string chruchName)
        {
            try
            {
                return ChruchServiceDBO.GetChurchDetails(chruchName);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }
        public static DataTable GetFamilyDropDown(string chruchName)
        {
            try
            {
                return ChruchServiceDBO.FamilyDropDown(chruchName);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }
        public static List<BaptismReportModel> GetBaptimsReports(string chruchName, string FromDateStr, string ToDateStr, string PaymentModeId, string year)
        {
            List<BaptismReportModel> billHeadings = new List<BaptismReportModel>();
            try
            {
                DataTable resultDt = ChruchServiceDBO.GetBaptismReport(chruchName, FromDateStr, ToDateStr, PaymentModeId, year);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        billHeadings.Add(MappingDBTOModelGetBillHeading(row));
                    }
                }
                return billHeadings;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return billHeadings;
            }
        }
        public static List<SubscriprtionReportModel> GetSubscriptionReports(string chruchName, string FromDateStr, string ToDateStr, string PaymentModeId,string Year,string FamilyId)
        {
            List<SubscriprtionReportModel> billHeadings = new List<SubscriprtionReportModel>();
            try
            {
                DataTable resultDt = ChruchServiceDBO.GetSubscriptionReport(chruchName, FromDateStr, ToDateStr, PaymentModeId,Year,FamilyId);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        billHeadings.Add(MappingDBToModelGetSubscriptionReport(row));
                    }
                }
                return billHeadings;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return billHeadings;
            }
        }
        public static StaticsReportModel GetStaticsReport(string chruchName, string FromDateStr, string ToDateStr)
        {
            List<StaticsReportModel> billHeadings = new List<StaticsReportModel>();
            try
            {
                DataTable resultDt = ChruchServiceDBO.GetStaticsReport(chruchName, FromDateStr, ToDateStr);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        billHeadings.Add(MappingDBToModelGetStaticsReportModel(row));
                    }
                }
                return billHeadings.FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return billHeadings.FirstOrDefault();
            }
        }
        public static List<MassBookingReportModel> GetMassBookingReports(string chruchName, string FromDateStr, string ToDateStr, string PaymentModeId, string Year)
        {
            List<MassBookingReportModel> billHeadings = new List<MassBookingReportModel>();
            try
            {
                DataTable resultDt = ChruchServiceDBO.GetMassBookingReport(chruchName, FromDateStr, ToDateStr, PaymentModeId, Year);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        billHeadings.Add(MapMassBookingReport(row));
                    }
                }
                return billHeadings;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return billHeadings;
            }
        }
      public static List<MarriageReportModel> GetMarriageReport(string chruchName, string FromDateStr, string ToDateStr, string PaymentModeId, string Year)
        {
            List<MarriageReportModel> billHeadings = new List<MarriageReportModel>();
            try
            {
                DataTable resultDt = ChruchServiceDBO.GetMarriageReport(chruchName, FromDateStr, ToDateStr, PaymentModeId, Year);
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                        billHeadings.Add(MapMarriageReport(row));
                    }
                }
                return billHeadings;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return billHeadings;
            }
        }
        public static BaptismReportModel MappingDBTOModelGetBillHeading(DataRow row)
        {

            BaptismReportModel billHeadings = new BaptismReportModel
            {
                FirstName = row["FirstName"] != DBNull.Value ? Convert.ToString(row["FirstName"]) : null,
                LastName = row["LastName"] != DBNull.Value ? Convert.ToString(row["LastName"]) : null,

                DateOfBaptism = row["DateofBaptism"] != DBNull.Value ? Convert.ToDateTime(row["DateofBaptism"]) : DateTime.MinValue,
                DeathDate = row["DeathDate"] != DBNull.Value ? Convert.ToDateTime(row["DeathDate"]) : DateTime.MinValue,

                BillingId = row["BillingId"] != DBNull.Value ? Convert.ToInt32(row["BillingId"]) : 0,
                CreatedDate = row["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(row["CreatedDate"]) : DateTime.MinValue,

                MemberId = row["MemberId"] != DBNull.Value ? Convert.ToString(row["MemberId"]) : null,
                Year = row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : 0,

                PaymentMode = row["PaymentMode"] != DBNull.Value ? Convert.ToString(row["PaymentMode"]) : null,
                MainHeading = row["MainHeading"] != DBNull.Value ? Convert.ToString(row["MainHeading"]) : null,

                Total = row["Total"] != DBNull.Value ? Convert.ToDecimal(row["Total"]) : 0,
                BillAmount = row["BillAmount"] != DBNull.Value ? Convert.ToDecimal(row["BillAmount"]) : 0,
                PaidAmount = row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0,
                Discount = row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) : 0,
                DueAmount = row["DueAmount"] != DBNull.Value ? Convert.ToDecimal(row["DueAmount"]) : 0,

                BillingYear = row["BillingYear"] != DBNull.Value ? Convert.ToString(row["BillingYear"]) : null

            };

            return billHeadings;
        }
        public static SubscriprtionReportModel MappingDBToModelGetSubscriptionReport(DataRow row)
        {
            SubscriprtionReportModel billingReport = new SubscriprtionReportModel
            {
                BillingId = row["BillingId"] != DBNull.Value ? Convert.ToInt32(row["BillingId"]) : 0,
                CreatedDate = row["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(row["CreatedDate"]) : DateTime.MinValue,
                MemberId = row["RegistrationNumber"] != DBNull.Value ? Convert.ToString(row["RegistrationNumber"]) : null,
                Year = row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : 0,
                PaymentMode = row["PaymentMode"] != DBNull.Value ? Convert.ToString(row["PaymentMode"]) : null,
                MainHeading = row["MainHeading"] != DBNull.Value ? Convert.ToString(row["MainHeading"]) : null,
                Total = row["Total"] != DBNull.Value ? Convert.ToDecimal(row["Total"]) : 0,
                BillAmount = row["BillAmount"] != DBNull.Value ? Convert.ToDecimal(row["BillAmount"]) : 0,
                PaidAmount = row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0,
                Discount = row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) : 0,
                DueAmount = row["DueAmount"] != DBNull.Value ? Convert.ToDecimal(row["DueAmount"]) : 0,
                SubHeadings = row["SubHeadings"] != DBNull.Value ? Convert.ToString(row["SubHeadings"]) : null,
                BillingYear = row["BillingYear"] != DBNull.Value ? Convert.ToString(row["BillingYear"]) : null,
                HeadName = row["HeadName"] != DBNull.Value ? Convert.ToString(row["HeadName"]) : null,
            };

            return billingReport;
        }
        public static MassBookingReportModel MapMassBookingReport(DataRow row)
        {
            return new MassBookingReportModel
            {
                MassBookingName = row["MassBookingName"] != DBNull.Value ? Convert.ToString(row["MassBookingName"]) : null,
                MassBookingDate = row["MassBookingDate"] != DBNull.Value ? Convert.ToDateTime(row["MassBookingDate"]) : DateTime.MinValue,

                BillingId = row["BillingId"] != DBNull.Value ? Convert.ToInt32(row["BillingId"]) : 0,
                BillingYear = row["BillingYear"] != DBNull.Value ? Convert.ToString(row["BillingYear"]) : null,

                CreatedDate = row["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(row["CreatedDate"]) : DateTime.MinValue,
                MemberId = row["MemberId"] != DBNull.Value ? Convert.ToString(row["MemberId"]) : null,

                Year = row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : 0,
                MainHeading = row["MainHeading"] != DBNull.Value ? Convert.ToString(row["MainHeading"]) : null,

                Total = row["Total"] != DBNull.Value ? Convert.ToDecimal(row["Total"]) : 0,
                BillAmount = row["BillAmount"] != DBNull.Value ? Convert.ToDecimal(row["BillAmount"]) : 0,
                PaidAmount = row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0,
                Discount = row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) : 0,
                DueAmount = row["DueAmount"] != DBNull.Value ? Convert.ToDecimal(row["DueAmount"]) : 0,
                PaymentMode = row["PaymentMode"] != DBNull.Value ? Convert.ToString(row["PaymentMode"]) : null,
                BillHeading = row["BillHeading"] != DBNull.Value ? Convert.ToString(row["BillHeading"]) : null
            };
        }
        public static MarriageReportModel MapMarriageReport(DataRow row)
        {
            return new MarriageReportModel
            {
                RegistrationNo = row["RegistrationNo"] != DBNull.Value ? Convert.ToString(row["RegistrationNo"]) : null,
                DateOfMarriage = row["DateOfMarriage"] != DBNull.Value ? Convert.ToDateTime(row["DateOfMarriage"]) : DateTime.MinValue,
                ChurchOfMarriage = row["ChurchOfMarriage"] != DBNull.Value ? Convert.ToString(row["ChurchOfMarriage"]) : null,
                ChurchName = row["ChurchName"] != DBNull.Value ? Convert.ToString(row["ChurchName"]) : null,

                BillingId = row["BillingId"] != DBNull.Value ? Convert.ToInt32(row["BillingId"]) : 0,
                CreatedDate = row["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(row["CreatedDate"]) : DateTime.MinValue,
                MemberId = row["MemberId"] != DBNull.Value ? Convert.ToString(row["MemberId"]) : null,

                Year = row["Year"] != DBNull.Value ? Convert.ToInt32(row["Year"]) : 0,
                PaymentMode = row["PaymentMode"] != DBNull.Value ? Convert.ToString(row["PaymentMode"]) : null,
                MainHeading = row["MainHeading"] != DBNull.Value ? Convert.ToString(row["MainHeading"]) : null,

                Total = row["Total"] != DBNull.Value ? Convert.ToDecimal(row["Total"]) : 0,
                BillAmount = row["BillAmount"] != DBNull.Value ? Convert.ToDecimal(row["BillAmount"]) : 0,
                PaidAmount = row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0,
                Discount = row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) : 0,
                DueAmount = row["DueAmount"] != DBNull.Value ? Convert.ToDecimal(row["DueAmount"]) : 0,

                BillingYear = row["BillingYear"] != DBNull.Value ? Convert.ToString(row["BillingYear"]) : null
            };
        }
        public static StaticsReportModel MappingDBToModelGetStaticsReportModel(DataRow row)
                {
            StaticsReportModel billingReport = new StaticsReportModel
            {
                Baptism1Yr = row["Upto1Year"] != DBNull.Value ? Convert.ToInt64(row["Upto1Year"]) : 0,
                Baptism1To7Yr = row["1to7Years"] != DBNull.Value ? Convert.ToInt64(row["1to7Years"]) : 0,
                Baptism1To7plusYr = row["Over7YearsOld"] != DBNull.Value ? Convert.ToInt64(row["Over7YearsOld"]) : 0,
                Confirmation = row["ConfirmationCount"] != DBNull.Value ? Convert.ToInt64(row["ConfirmationCount"]) : 0,
                FHC = row["FHCCount"] != DBNull.Value ? Convert.ToInt64(row["FHCCount"]) : 0,
                MainHeading = row["MainHeading"] != DBNull.Value ? Convert.ToString(row["MainHeading"]) : null,
                //Total = row["Total"] != DBNull.Value ? Convert.ToDecimal(row["Total"]) : 0,
                //BillAmount = row["BillAmount"] != DBNull.Value ? Convert.ToDecimal(row["BillAmount"]) : 0,
                //PaidAmount = row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0,
                //Discount = row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) : 0,
                //DueAmount = row["DueAmount"] != DBNull.Value ? Convert.ToDecimal(row["DueAmount"]) : 0,
                //SubHeadings = row["SubHeadings"] != DBNull.Value ? Convert.ToString(row["SubHeadings"]) : null,
                //BillingYear = row["BillingYear"] != DBNull.Value ? Convert.ToString(row["BillingYear"]) : null
            };

            return billingReport;
        }


    }
}
