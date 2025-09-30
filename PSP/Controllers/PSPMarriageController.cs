using PSP.BusinessLogic.Chruch;
using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Baptism;
using PSP.Models.Chruch.Billing;
using PSP.Models.Chruch.Family;
using PSP.Models.Chruch.Marriage;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPMarriageController : Controller
    {
        // GET: PSPMarriage

        public ActionResult AddMarriage()
        {
            if (Request.Cookies["Userid"] != null)
            {
                List<AddBaptismfamilyNumberModel> familyNumbers = GetFamilyNumber();
                ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "NatureOfMarriage");
                return View(familyNumbers);
                
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        public List<AddBaptismfamilyNumberModel> GetFamilyNumber()
        {
            List<AddBaptismfamilyNumberModel> familyNumbers = new List<AddBaptismfamilyNumberModel>();
            DataTable resultDt = ChruchServiceDBO.GetFamilyNumbersByChurchName("1");

            if (resultDt != null && resultDt.Rows.Count > 0)
            {
                foreach (DataRow row in resultDt.Rows)
                {
                    var familyNumberModel = new AddBaptismfamilyNumberModel
                    {
                        FamilyNumber = row["FamilyNumber"].ToString()
                    };
                    familyNumbers.Add(familyNumberModel);
                }
            }

            return familyNumbers;
        }


        //[HttpPost]
        //public JsonResult SaveNewMarriage(AddMarriageView holyCommunionmViewModel)
        //{
        //    try
        //    {
        //        int i = MarriageBL.AddMarriageDetails(holyCommunionmViewModel);
        //        if (i > 0)
        //        {
        //            return Json(new { message = "Successfully Saved Marriage Data." });
        //        }
        //        else
        //        {
        //            return Json(new { message = "Error in Saving the Marriage Data" });
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return Json(new { message = "Error in Saving the Holy marriage Data" });
        //    }
        //}

        [HttpPost]
        public JsonResult SaveNewMarriageOn(MarriageFormModel MarriageViewModel)
        {
            try
            {
                int i = MarriageBL.AddMarriageDetails(MarriageViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Marriage Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Marriage Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Holy marriage Data" });
            }
        }
        [HttpPost]
        public JsonResult UpdateMarriageDetails(MarriageFormModel holyCommunionmViewModel)
        {
            try
            {
                int i = MarriageBL.UpdateMarriageDetails(holyCommunionmViewModel);
                if (i > 0 || i == -1)
                {
                    return Json(new { message = "Successfully Saved Marriage Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Marriage Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Holy Communion Data" });
            }
        }
        public ActionResult ViewMarriage()
        {
            if (Request.Cookies["Userid"] != null)
            {
                List<ViewYearModel> billingYears = new List<ViewYearModel>();
                string chruchName = "1";
                DataTable dt = new DataTable();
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
                //ViewBag.MassTiming = MastersBL.GetMasteDropDown("1", "MassTiming");
                ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");
                ViewBag.BillHeadings = BillingBL.GetBillHeading("1", "Marriage");
                BillDetailsViweModel billDetailsViweModel = new BillDetailsViweModel();
                 return View(billDetailsViweModel);
            }
            else
            {
                return RedirectToAction("Login","PSP");
            }
        }

        [HttpPost]
        public JsonResult GetMarriageDetailsByBridGroomName(string chruchName, string Name)
        {
            try
            {
                List<ViewMarriageModule> familyModelList = new List<ViewMarriageModule>();
                familyModelList = MarriageBL.GetMarriageListByBrideGroomname(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        [HttpPost]
        public JsonResult GetMarriageDetailsByBridName(string chruchName, string Name)
        {
            try
            {
                List<ViewMarriageModule> familyModelList = new List<ViewMarriageModule>();
                familyModelList = MarriageBL.GetMarriageListByBridename(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        public ActionResult EditMarriage()
        {
            if (Request.Cookies["Userid"] != null)
            {
                ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "NatureOfMarriage");
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        [HttpPost]
        public JsonResult GetmarriageDetails(string RegistrationNo, string ChurchName)
        {
            try
            {
                MarriageFormModel fds = MarriageBL.GetMarriageByID(RegistrationNo, ChurchName);
                return Json(new { message = fds });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Fetch the Marriage Data" });
            }
        }
        [HttpPost]
        public JsonResult GetmarriageCertificateDetails(string RegistrationNo, string ChurchName)
        {
            try
            {
                MarriageFormModel fds = MarriageBL.GetMarriageCertificateByID(RegistrationNo, ChurchName);
                return Json(new { message = fds });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Fetch the Marriage Data" });
            }
        }
        [HttpPost]
        public JsonResult GetPremarriageCertificateDetails(string RegistrationNo, string ChurchName)
        {
            try
            {
                MarriageFormModel fds = MarriageBL.GetPreMarriageCertificateByID(RegistrationNo, ChurchName);
                return Json(new { message = fds });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Fetch the Marriage Data" });
            }
        }

        //[HttpPost]
        //public JsonResult UpdateMarriage(MarriageFormModel holyCommunionmViewModel)
        //{
        //    try
        //    {
        //        int i = MarriageBL.UpdateMarriageDetails(holyCommunionmViewModel);
        //        if (i > 0)
        //        {
        //            return Json(new { message = "Successfully Saved Marriage Data." });
        //        }
        //        else
        //        {
        //            return Json(new { message = "Error in Saving the Marriage Data" });
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return Json(new { message = "Error in Saving the Holy Communion Data" });
        //    }
        //}

       

        public ActionResult ViewCertificates()
        {
            if (Request.Cookies["Userid"] != null)
            {
                if (TempData["Message"] != null)
                {
                    ViewBag.Message = TempData["Message"].ToString();
                }
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }
        public ActionResult ViewPreCertificates()
        {
            if (Request.Cookies["Userid"] != null)
            {
                if (TempData["Message"] != null)
                {
                    ViewBag.Message = TempData["Message"].ToString();
                }
                return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }
        public ActionResult FullViewMarriage()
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
        public JsonResult DeleteMarriageById(string chruchName, string RegistrationNo)
        {
            try
            {
              
                List<ViewMarriageModule> familyModelList = new List<ViewMarriageModule>();
                familyModelList = MarriageBL.DeleteMarriageById(chruchName, RegistrationNo);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Deleting the Marriage Data" });
            }
        }
        public ActionResult PayCertificateBill(BillDetailsViweModel model)
        {
            try
            {
                model.CreatedDate = DateTime.Now;
                model.BillGeneratedBy = Request.Cookies["Userid"].Value.ToString();
                model.CreatedBy = Request.Cookies["Userid"].Value.ToString();
                model.BillHeading = 1.ToString();
                int i = ChruchServiceDBO.SaveupdateMarriageBill(model, "1");
                if (i == 0)
                {
                    ViewBag.Message = "An error occurred";
                    return RedirectToAction("ViewMarriage", "PSPMarriage");
                    // return Json(new { success = false, message = "An error occurred: " });
                }
                else
                {
                    TempData["Message"] = "Payment Successful !";
                    ViewBag.Message = "Payment Successful !";
                    return RedirectToAction("ViewCertificates", new { RegistrationNo = model.StringIdForOtherTypeBil, ChurchName = model.ChurchName });
                    // return RedirectToAction("ViewMarriage", "PSPMarriage");
                    //return Json(new { success = true, message="Subscription Successfully !" });
                }
            }
            catch (Exception ex)
            {
                // return Json(new { success = false, message = "An error occurred: " + ex.Message });
                TempData["Message"] = ex.Message.ToString();
                ViewBag.Message = ex.Message.ToString();
                return RedirectToAction("ViewMarriage", "PSPMarriage");
            }
        }


        [HttpPost]
        public JsonResult GetMarriageData(string churchName, string registrationNo, string bridegroomName, string brideName, string dateOfMarriage, int pageNumber, int pageSize)
        {
            try
            {
                DateTime? dtDateOfMarriage = !string.IsNullOrEmpty(dateOfMarriage) ? Convert.ToDateTime(dateOfMarriage) : (DateTime?)null;
                List<ViewMarriageModule> familyModelList = MarriageBL.GetAllRecordsDeatils(churchName, registrationNo, bridegroomName, brideName, dtDateOfMarriage, pageNumber, pageSize);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return Json(new { message = new List<object>() }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}