using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Linq;
using PSP.BusinessLogic.Chruch;
using PSP.DataBaseLogic.Chruch;

using PSP.Models.Chruch.Subscription;

using PSP.Models.Chruch.Billing;
using PSP.Models;
using System.Web.Services.Description;


namespace PSP.Controllers
{
    public class PSPSubscriptionController : Controller
    {
        public ActionResult AddHeading()
        {
            if (Request.Cookies["Userid"] != null)
            {
                List<BillHeadingModel> feeHeadings = GetFeeHeadings();
                List<ViewYearModel> viewYear = GetBillingYear();

                ViewBag.FeeHeadings = feeHeadings;
                ViewBag.ViewYear = viewYear;
                return View();
            }
           else
            {
                return RedirectToAction("Login","PSP");
            }
        }
        public static List<ViewYearModel> GetBillingYear()
        {
            try
            {
                List<ViewYearModel> viewYearModels = new List<ViewYearModel>();
                DataTable resultDt = ChruchServiceDBO.GetBillingYear("1"); 
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    foreach (DataRow row in resultDt.Rows)
                    {
                        var viewYearModel = new ViewYearModel
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            BillingYear = row["BillingYear"].ToString()
                        };
                        viewYearModels.Add(viewYearModel);
                    }
                }

                return viewYearModels;
            }
            catch (Exception ex)
            {
                // Log the exception
                ErrorLogException.LogError(ex);
                return new List<ViewYearModel>();
            }
        }

        public static List<BillHeadingModel> GetFeeHeadings()
        {
            try
            {
                List<BillHeadingModel> feeHeadingModels = new List<BillHeadingModel>();

                DataTable resultDt = ChruchServiceDBO.GetHeadingfromFeeHeading("1");
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    foreach (DataRow row in resultDt.Rows)
                    {
                        var feeHeadingModel = new BillHeadingModel
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            BillHeading = row["BillHeading"].ToString()
                        };
                        feeHeadingModels.Add(feeHeadingModel);
                    }
                }

                return feeHeadingModels;

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new List<BillHeadingModel>();
            }
        }

        [HttpPost]
        public JsonResult SubmitHeading(ConfigureBillAmount model)
        {
            try
            {
                var Year = model.Year;
                var FeeHeading = model.BillHeading;

                bool exists = SubscriptionBL.FeeHeadingExists(Year, FeeHeading);
                if (exists)
                {
                    return Json(new { success = false, message = "A record with the same Fee Heading and Year already exists." });
                }

                if (ModelState.IsValid)
                {
                    int i = SubscriptionBL.AddHeading(model);
                    return Json(new { message = "Successfully Saved!" });
                }
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, message = "Validation failed.", errors = errors });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SaveDetailsBilling(DetailsBilling detailsBilling)
        {
            try
            {
                if (detailsBilling == null)
                {
                    return Json(new { success = false, message = "Invalid data received." });
                }

                if (string.IsNullOrEmpty(detailsBilling.FamilyNumber))
                {
                    return Json(new { success = false, message = "Family Number is required." });
                }

                int i = SubscriptionBL.SaveDetailsBillingBL(detailsBilling);

                return Json(new { success = true, message = "Data saved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetFeeDetailsByFamilyNumber(string FamilyNumber, string chruchName)
        {
            try
            {
                List<ViewFeeDetailsModel> feeDetails = SubscriptionBL.GetFeeDetailsByFamilyNumber(FamilyNumber, chruchName);
                return Json(new { Message = feeDetails });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in retrieving fee details" });
            }
        }

        public ActionResult ViewFeeHeading()
        {
            if (Request.Cookies["Userid"] != null)
            {
                List<ViewYearModel> viewYear = GetBillingYear();
                ViewBag.ViewYear = viewYear;
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        [HttpPost]
        public ActionResult ViewFeeHeading(string feeHeadingId)
        {
            if (Request.Cookies["Userid"] != null)
            {
                try
                {
                    var feeHeadingDetails = SubscriptionBL.GetFeeHeadingDetails(feeHeadingId);
                    ViewFeeHeading();

                    return View(feeHeadingDetails);
                }
                catch (Exception ex)
                {
                    ErrorLogException.LogError(ex);
                    return View(new FeeHeadingViewModel());
                }
            }else
            {
                return RedirectToAction("Login","PSP");
            }
        }

        [HttpPost]
        public JsonResult GetFeeHeadingDetails(string feeHeadingId)
        {
            try
            {
                List<GetConfigureBillAmountModel> feeHeadingDetails = SubscriptionBL.GetFeeHeadingDetails(feeHeadingId);
                return Json(new { Message = feeHeadingDetails });
                //return View(feeHeadingDetails);
            }
            catch (Exception ex)
            {

                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in retrieving fee heading details" });
            }
        }

        [HttpPost]
        public JsonResult UpdateAmountDetails(BillDetail model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    

                    return Json(new { success = true, message = "Amounts updated successfully." });
                }
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, message = "Validation failed.", errors = errors });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }
        public ActionResult InsertSubsciptionBill(BillDetailsViweModel model)
        {
            try
            {
                model.CreatedDate = DateTime.Now;
                model.BillGeneratedBy = Request.Cookies["Userid"].Value.ToString();
                model.CreatedBy = Request.Cookies["Userid"].Value.ToString();
                model.BillHeading = 1.ToString();
                int i = ChruchServiceDBO.SaveupdateSubscriptionBill(model, "1");
                if (i == 0)
                {
                    return RedirectToAction("ViewFamily", "PSPFamily");
                   // return Json(new { success = false, message = "An error occurred: " });
                }
                else
                {
                    return RedirectToAction("ViewFamily", "PSPFamily");
                    //return Json(new { success = true, message="Subscription Successfully !" });
                }
            }
            catch (Exception ex)
            {
                // return Json(new { success = false, message = "An error occurred: " + ex.Message });
                return RedirectToAction("ViewFamily", "PSPFamily");
            }
        }

        public JsonResult PrintBillReportView(string id, decimal amount)
        {
            try
            {
                List<DetailsBilling> reportData = SubscriptionBL.PrintBillReportViewBL(id);

                var matchingItem = reportData.FirstOrDefault(item => item.ReceivedAmount == amount);

                if (matchingItem == null)
                {
                    return Json(new { success = false, message = "Data not found" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, data = matchingItem }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Success()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login","PSP");
            }
        }

        public ActionResult SubscriptionView()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login","PSP");
            }
        }
        public JsonResult GetBillCalculationByBillHedings(string Headings,string Year)//Heading Will comma Sepreated like"1,2,3"
        {
            try 
            {
                decimal TotalBillAmount = 0;
                DataTable dt=  new DataTable();
                dt= ChruchServiceDBO.GetBillTotalByBillHeading("1", Headings, Year);
                if (dt != null && dt.Rows.Count > 0)
                {
                    TotalBillAmount = Convert.ToDecimal(dt.Rows[0]["TotalBillAmount"]);
                }
                return Json(new { TotalBillAmount = TotalBillAmount });
            }
            catch (Exception ex)
            {

                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in retrieving fee heading details" });
            }

        }



    }
}