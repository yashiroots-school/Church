using PSP.BusinessLogic.Chruch;
using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch.Baptism;
using PSP.Models.Chruch.Billing;
using PSP.Models.Chruch.Family;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PSP.Models.Chruch.DashBoard;
using Rotativa;
namespace PSP.Controllers
{
    public class PSPFamilyController : Controller
    {
        // GET: PSPFamily
        public ActionResult AddFamily()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        [HttpPost]
        public JsonResult SaveNewHeadOfFamily(AddFamilyHeadViewModel hofViewModel)
        {
            try
            {
                int result = FamilyBL.AddHOFDetails(hofViewModel);

                return Json(new { message = result });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Head Of Family Data" });
            }

        }

        [HttpPost]
        public JsonResult SaveNewFamilyMember(AddFamilyViewModel fViewModelObj)
        {
            try
            {
                int result = FamilyBL.AddFamilyDetails(fViewModelObj);
                return Json(new { message = "Successs the Of Family Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Head Of Family Data" });
            }

        }

        public ActionResult ViewFamily()
        {
            BillDetailsViweModel billDetailsViweModel = new BillDetailsViweModel();
            if (Request.Cookies["Userid"] != null)
            {
               
                List<ViewYearModel> billingYears = new List<ViewYearModel>();
                string chruchName = "1";
                DataTable dt=new DataTable();
                 dt = BillingBL.GetBillingYear(chruchName);
                foreach (DataRow row in dt.Rows)
                {
                    ViewYearModel billingYear = new ViewYearModel
                    {

                        BillingYear = row["BillingYear"].ToString(),
                        Id = Convert.ToInt32(row["Id"]),

                    };
                    billingYears.Add(billingYear);
                }
                ViewBag.ViewYear = billingYears;
                ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");
                ViewBag.BillHeadings = BillingBL.GetBillHeading("1", "Subscription");
                return View(billDetailsViweModel);
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        public ActionResult EditFamily()
        {
            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }
        public ActionResult BillReceipt(int chruchNo, int BillId)
        {
            if (Request.Cookies["Userid"] != null)
            {
                BillModel billingViewModel =new BillModel();
                billingViewModel = BillingBL.GetBillingWithDetails(BillId, chruchNo);
                // return View(billingViewModel);
                return new ViewAsPdf("ViewReceipt", billingViewModel)
                {
                    PageSize = Rotativa.Options.Size.A5,
                    PageMargins = new Rotativa.Options.Margins(5, 5, 5, 5),
                    //  CustomSwitches = "--orientation Portrait" // Adjust to "Landscape" if needed
                };
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        [HttpPost]
        public JsonResult GetFamilyDetailsByEthnicity(string chruchName, string Name)
        {
            try
            {

                List<ViewFamilyDetailsModel> familyModelList = new List<ViewFamilyDetailsModel>();
                familyModelList = FamilyBL.GetFamilyDetailsListByEthnicity(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }
        }

        [HttpPost]
        public JsonResult GetFamilyDetailsByName(string chruchName, string Name)
        {
            try
            {
                List<ViewFamilyDetailsModel> familyModelList = new List<ViewFamilyDetailsModel>();
                familyModelList = FamilyBL.GetFamilyDetailsListByName(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }
        }

        [HttpPost]
        public JsonResult GetFamilyDetails(string chruchName, string RegistrationNumber, string HeadId)
        {
            try
            {
                HeadFamilyModel fds = FamilyBL.GetFamilyDetails(chruchName, RegistrationNumber);
                //ReportBL reportBL = new ReportBL();
                fds.SubscriprtionReportModel = ReportBL.GetSubscriptionReports(chruchName, "01/01/2005", null, null, null, HeadId);
                return Json(new { message = fds });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Fetching the Family Data" });
            }
        }


        [HttpPost]
        public JsonResult UpdateHeadOfFamily(HeadFamilyModel hofViewModel)
        {
            try
            {

                int result = FamilyBL.UpdateHOFDetails(hofViewModel);

                return Json(new { message = "Successs Update Of Family Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Head Of Family Data" });
            }

        }

        [HttpPost]
        public JsonResult UpdateFamilyMember(AddFamilyViewModel fViewModelObj)
        {
            try
            {
                int result = FamilyBL.UpdateFamilyDetails(fViewModelObj);
                return Json(new { message = "Successs Update Of Family Data" });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Head Of Family Data" });
            }

        }

        public ActionResult FullViewFamily()
        {

            if (Request.Cookies["Userid"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        [HttpPost]
        public JsonResult AddNewHeadFamily(HeadFamilyModel model)
        {
            if (model == null)
            {
                return Json(new { message = "Invalid data" });
            }

            try
            {
                int id=FamilyBL.AddNewHeadFamily(model);
                return Json(new { message = "Success added family data" });
            }
            catch (DuplicateRegistrationException ex)
            {
                return Json(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in saving family data" });
            }
        }


        public class DuplicateRegistrationException : Exception
    {
        public DuplicateRegistrationException() : base() { }

        public DuplicateRegistrationException(string message) : base(message) { }

        public DuplicateRegistrationException(string message, Exception innerException)
            : base(message, innerException) { }
    }


    //[HttpPost]
    //public JsonResult GetAllRecordsBy(string churchName)
    //{
    //    try
    //    {
    //        List<ViewFamilyDetailsModel> familyModelList = FamilyBL.GetAllRecordsDeatils(churchName);
    //        return Json(new { message = familyModelList });
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log the exception if necessary
    //        return Json(new { message = new List<object>() }, JsonRequestBehavior.AllowGet);
    //    }
    //}

        [HttpPost]
        public JsonResult GetAllRecordsBy(string churchName, string nameOfTheFamilyHead, string registrationNumber, string phoneNo, int pageNumber, int pageSize,string ZoneCode,string ZoneName)
        {
            try
            {
                List<ViewFamilyDetailsModel> familyModelList = FamilyBL.GetAllRecordsDeatils(churchName, nameOfTheFamilyHead, registrationNumber, phoneNo, Convert.ToInt32(pageNumber), Convert.ToInt32(pageSize),ZoneCode,ZoneName);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ViewFamilyDetailsModel>() }, JsonRequestBehavior.AllowGet);
            }
        }

       
        public JsonResult GetLastYearDues(string churchName, string HeadFamilyId, string Year, string Heading)
        {
            try
            {
                decimal LastYearDues = 0, CurrentYearDues=0;
                DataTable dt = BillingBL.GetLastYearDues(churchName,Convert.ToInt32(HeadFamilyId), Year, Heading);
                if (dt != null && dt.Rows.Count > 0)
                {
                    LastYearDues = Convert.ToDecimal(dt.Rows[0]["LastYearDues"]);
                    CurrentYearDues = Convert.ToDecimal(dt.Rows[0]["CurrentYearDues"]); // Access the "Dues" column in the first row
                }
                return Json(new { LastYearDues = LastYearDues, CurrentYearDues= CurrentYearDues }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ViewFamilyDetailsModel>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetZoneDetails(string churchName, string Id = null)
        {
            try
            {
                DashBoardPages dashboard = new DashBoardPages();
                List<Zone> zones = new List<Zone>();
                zones = dashboard.GetZoneDetails("1", Id);
                return Json(new { zones }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<Zone>() }, JsonRequestBehavior.AllowGet);
            }
        }



    }

}

public class FamilyDetails
    {
        public AddFamilyHeadViewModel HOF { get; set; }
        public List<AddFamilyViewModel> FD { get; set; }
    }
