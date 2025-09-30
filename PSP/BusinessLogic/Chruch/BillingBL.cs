using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PSP.BusinessLogic.Chruch
{
    public class BillingBL
    {

        public static DataTable GetBillingYear(string chruchName)
        {
            try
            {
                return ChruchServiceDBO.GetBillingYear(chruchName);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }

        public static List<BillHeadings> GetBillHeading(string chruchName,string Title)
        {
            List<BillHeadings> billHeadings = new List<BillHeadings>();
            try
            {
                DataTable resultDt= ChruchServiceDBO.GetBillHeading(chruchName,Title);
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

        public static  DataTable GetLastYearDues(string chruchNo, int HeadFamilyId, string year, string Heading)
        {
            try
            {
                return ChruchServiceDBO.GetLastYearDues(chruchNo, HeadFamilyId, year, Heading);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }
        public static BillHeadings MappingDBTOModelGetBillHeading(DataRow row)
        {

            BillHeadings billHeadings = new BillHeadings
            {
                Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                BillHeading1 = row["BillHeading"] != DBNull.Value ? Convert.ToString(row["BillHeading"]) : null,
               
            };

            return billHeadings;
        }
        public static BillModel GetBillingWithDetails(int billingId, int churchId)
        {
            DataSet ds = ChruchServiceDBO.GetBillingWithDetails(churchId, billingId); // use usp_GetBillingWithDetails
            BillModel model = new BillModel();

            if (ds != null && ds.Tables.Count >= 2)
            {
                // Table[0] = Bill info
                if (ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];

                    model.BillingId = SafeConvert.ToInt(row["BillingId"]);
                    model.MemberId = SafeConvert.ToInt(row["MemberId"]);
                    model.Heading = SafeConvert.ToInt(row["Heading"]);
                    model.Year = SafeConvert.ToInt(row["Year"]);
                    model.Amount = SafeConvert.ToDecimal(row["Amount"]);
                    model.BillAmount = SafeConvert.ToDecimal(row["BillAmount"]);
                    model.Discount = SafeConvert.ToDecimal(row["Discount"]);
                    model.Total = SafeConvert.ToDecimal(row["Total"]);
                    model.PaidAmount = SafeConvert.ToDecimal(row["PaidAmount"]);
                    model.DueAmount = SafeConvert.ToDecimal(row["DueAmount"]);
                    model.PaymentMode = SafeConvert.ToInt(row["PaymentMode"]);
                    model.PaidDate = SafeConvert.ToDateTime(row["PaidDate"]);
                    model.BillGeneratedBy = SafeConvert.ToStr(row["BillGeneratedBy"]);
                    model.CreatedDate = SafeConvert.ToDateTime(row["CreatedDate"]);
                    model.CreatedBy = SafeConvert.ToStr(row["CreatedBy"]);
                    model.BillingYear = SafeConvert.ToStr(row["BillingYear"]);
                    model.Name = SafeConvert.ToStr(row["Name"]);
                    model.PaymentModeName = SafeConvert.ToStr(row["PaymentModeName"]);
                    model.ChurchName = SafeConvert.ToStr(row["ChurchName"]);
                    model.Address = SafeConvert.ToStr(row["Address"]);
                    model.ContactNo = SafeConvert.ToStr(row["ContactNo"]);
                }
                // Table[1] = BillDetails
                model.BillDetails = new List<BillDetailModel>();
                foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    model.BillDetails.Add(new BillDetailModel
                    {
                        BillDetailId = SafeConvert.ToInt(dr["BillDetailId"]),
                        BillId = SafeConvert.ToInt(dr["BillId"]),
                        MemberId = SafeConvert.ToInt(dr["MemberId"]),
                        Heading = SafeConvert.ToInt(dr["Heading"]),
                        SubHeading = SafeConvert.ToStr(dr["SubHeadingName"]),
                        BillHeading = SafeConvert.ToStr(dr["BillHeading"]),
                        Year = SafeConvert.ToInt(dr["Year"]),
                        BillAmount = SafeConvert.ToDecimal(dr["BillAmount"]),
                        Discount = SafeConvert.ToDecimal(dr["Discount"]),
                        Total = SafeConvert.ToDecimal(dr["Total"]),
                        PaidAmount = SafeConvert.ToDecimal(dr["PaidAmount"]),
                        DueAmount = SafeConvert.ToDecimal(dr["DueAmount"]),
                        PaymentMode = SafeConvert.ToInt(dr["PaymentMode"]),
                        PaidDate = SafeConvert.ToDateTime(dr["PaidDate"]),
                        BillGeneratedBy = SafeConvert.ToStr(dr["BillGeneratedBy"]),
                        CreatedDate = SafeConvert.ToDateTime(dr["CreatedDate"]),
                        CreatedBy = SafeConvert.ToStr(dr["CreatedBy"]),
                        BillingYear = SafeConvert.ToStr(dr["BillingYear"])
                    });
                }


            }

            return model;
        }
        public static class SafeConvert
        {
            public static int ToInt(object obj)
            {
                int val;
                return int.TryParse(Convert.ToString(obj), out val) ? val : 0;
            }

            public static decimal ToDecimal(object obj)
            {
                decimal val;
                return decimal.TryParse(Convert.ToString(obj), out val) ? val : 0;
            }

            public static DateTime? ToDateTime(object obj)
            {
                DateTime dt;
                return DateTime.TryParse(Convert.ToString(obj), out dt) ? dt : (DateTime?)null;
            }

            public static string ToStr(object obj)
            {
                return Convert.ToString(obj);
            }
        }


    }
}
