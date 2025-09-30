using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch.Baptism;
using PSP.Models.Chruch.Marriage;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PSP.BusinessLogic.Chruch
{
    public class SubscriptionBL
    {
        public static int AddHeading(ConfigureBillAmount model)
        {
            try
            {

                XElement feeDetails = new XElement("feeDetails",
                    new XElement("ChurchName", string.IsNullOrWhiteSpace(model.ChurchName) ? "" : model.ChurchName.Replace("'", "''")),
                    new XElement("FeeHeading", string.IsNullOrWhiteSpace(model.BillHeading) ? "" : model.BillHeading.Replace("'", "''")),
                    new XElement("IsActive", model.IsActive ? "1" : "0"),
                    new XElement("Amount", model.Amount.ToString("F2")),
                    new XElement("Year", string.IsNullOrWhiteSpace(model.Year) ? "" : model.Year.Replace("'", "''"))
                );


                string churchNameId = "";

                switch (model.ChurchName)
                {
                    case "St.JOHN THE EVANGELIST CHURCH":
                        churchNameId = "1";
                        break;
                    case "Church2":
                        churchNameId = "2";
                        break;
                    case "Church3":
                        churchNameId = "3";
                        break;
                    case "Church4":
                        churchNameId = "4";
                        break;
                    default:
                        churchNameId = "5";
                        break;
                }


                int result = ChruchServiceDBO.InsertFeeDetails(model, churchNameId);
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

        public static int SaveDetailsBillingBL(DetailsBilling detailsBilling)
        {
            try
            {
                XElement detailsBillings = new XElement("detailsBillings",
                    new XElement("FamilyNumber", string.IsNullOrWhiteSpace(detailsBilling.FamilyNumber) ? "" : detailsBilling.FamilyNumber.Replace("'", "''")),
                    new XElement("TotalAmount", detailsBilling.TotalAmount),
                    new XElement("ReceivedAmount", detailsBilling.ReceivedAmount),
                    new XElement("DueAmount", detailsBilling.DueAmount),
                    new XElement("Year", string.IsNullOrWhiteSpace(detailsBilling.Year) ? "" : detailsBilling.Year.Replace("'", "''"))
                );

                string xmlData = detailsBillings.ToString();
                int result = ChruchServiceDBO.SaveDetailsBilling(detailsBilling, "1");

                return result;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return 0;
            }
        }

        public static bool FeeHeadingExists(string year, string feeHeading)
        {
            try
            {

                DataTable resultDT = ChruchServiceDBO.FeeHeadingExists(year, feeHeading);
                if (resultDT != null && resultDT.Rows.Count > 0)
                {
                    int count = Convert.ToInt32(resultDT.Rows[0]["RecordCount"]);
                    return count > 0;
                }
                return false;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                throw;
            }
        }

        public static List<ViewFeeDetailsModel> GetFeeDetailsByFamilyNumber(string familyNumber, string chruchName)
        {
            try
            {

                List<ViewFeeDetailsModel> feeDetailsList = new List<ViewFeeDetailsModel>();
                DataTable resultDT = ChruchServiceDBO.GetFeeDetailsByFamilyNumber(familyNumber, chruchName);
                if (resultDT != null && resultDT.Rows.Count > 0)
                {

                    foreach (DataRow drow in resultDT.Rows)
                    {
                        ViewFeeDetailsModel feeDetail = MappingDBTOModelViewFeeDetails(drow);
                        feeDetailsList.Add(feeDetail);
                    }
                }
                return feeDetailsList;
            }
            catch (Exception ex)
            {

                ErrorLogException.LogError(ex);
                return new List<ViewFeeDetailsModel>();
            }
        }

        public static ViewFeeDetailsModel MappingDBTOModelViewFeeDetails(DataRow row)
        {

            ViewFeeDetailsModel feeViewDetails = new ViewFeeDetailsModel
            {

                Name = row["Name"] != DBNull.Value ? row["Name"].ToString() : string.Empty,
                PersonalPhoneNo = row["PersonalPhoneNo"] != DBNull.Value ? row["PersonalPhoneNo"].ToString() : string.Empty,
                FamilyNumber = row["FamilyNumber"] != DBNull.Value ? row["FamilyNumber"].ToString() : string.Empty
            };
            return feeViewDetails;
        }

        public static List<GetConfigureBillAmountModel> GetFeeHeadingDetails(string feeHeadingId)
        {
            try
            {
                List<GetConfigureBillAmountModel> feeDetailsList = new List<GetConfigureBillAmountModel>();
                DataTable resultDT = ChruchServiceDBO.GetFeeHeadingDetails(feeHeadingId, "1");

                if (resultDT != null && resultDT.Rows.Count > 0)
                {
                    foreach (DataRow drow in resultDT.Rows)
                    {
                        GetConfigureBillAmountModel feeDetail = MappingDBTOModelGetFee(drow);
                        feeDetailsList.Add(feeDetail);
                    }
                }

                return feeDetailsList;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new List<GetConfigureBillAmountModel>();
            }
        }

        public static GetConfigureBillAmountModel MappingDBTOModelGetFee(DataRow row)
        {
            return new GetConfigureBillAmountModel
            {
                BillHeading = row["FeeHeading"] != DBNull.Value ? row["FeeHeading"].ToString() : string.Empty,
                IsActive = row["IsActive"] != DBNull.Value ? Convert.ToBoolean(row["IsActive"]) : false,
                Amount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0m,
                Year = row["Year"] != DBNull.Value ? row["Year"].ToString() : string.Empty
            };
        }

        public static List<DetailsBilling> PrintBillReportViewBL(string familyNumber)
        {
            try
            {
                List<DetailsBilling> billingDetailsList = new List<DetailsBilling>();

                DataTable resultDT = ChruchServiceDBO.PrintBillReportView(familyNumber, "1");

                if (resultDT != null && resultDT.Rows.Count > 0)
                {
                    foreach (DataRow row in resultDT.Rows)
                    {
                        DetailsBilling billingDetail = new DetailsBilling
                        {
                            PayId = Convert.ToInt32(row["PayId"]),  // Ensure this column exists
                            FamilyNumber = row["FamilyNumber"].ToString(),
                            TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                            ReceivedAmount = Convert.ToDecimal(row["ReceivedAmount"]),
                            DueAmount = Convert.ToDecimal(row["DueAmount"]),
                            Year = row["Year"].ToString()
                        };
                        billingDetailsList.Add(billingDetail);
                    }
                }

                return billingDetailsList;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new List<DetailsBilling>();
            }
        }


    }

}





