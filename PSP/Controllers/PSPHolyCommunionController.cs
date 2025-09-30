using PSP.BusinessLogic.Chruch;
using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Billing;
using PSP.Models.Chruch.HolyCommunion;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPHolyCommunionController : Controller
    {
        // GET: PSPHolyCommunion
        public ActionResult AddHolyCommunion()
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

        public ActionResult ViewHolyCommunion()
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
                ViewBag.BillHeadings = BillingBL.GetBillHeading("1", "HolyCommunion");
                BillDetailsViweModel billDetailsViweModel = new BillDetailsViweModel();
                return View(billDetailsViweModel);
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }

        [HttpPost]
        public JsonResult SaveHolyCommunion(FHC holyCommunionmViewModel)
        {
            try
            {
                int i = BusinessLogic.Chruch.HolyCommunionBL.AddHolyCommunionDetails(holyCommunionmViewModel);
                if (i > 0 || i == -1)
                {
                    return Json(new { message = "Successfully Saved Holy Communion Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Holy Communion Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Holy Communion Data" });
            }
        }

        [HttpPost] 
        public JsonResult GetHolyDetailsByName(string chruchName, string Name)
        {
            try
            {

                List<ViewHolyCommunionViewModel> familyModelList = new List<ViewHolyCommunionViewModel>();
                familyModelList = BusinessLogic.Chruch.HolyCommunionBL.GetHolyDetailsListByName(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        public ActionResult EditHolyCommunion()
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
        public JsonResult GetHolyDetails(string churchName, string regNo, string name, string dateOfBirth)
        {
            try
            {
                DateTime? dtdateOfBirth = !string.IsNullOrEmpty(dateOfBirth) ? Convert.ToDateTime(dateOfBirth) : (DateTime?)null; 
                var holyDetailsList = BusinessLogic.Chruch.HolyCommunionBL.GetHolyByID(churchName,  regNo, name, dtdateOfBirth);
                return Json(new { message = holyDetailsList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Fetch the Burial Data" });
            }
        }


        [HttpPost]
        public JsonResult GetAllHolyDetails(string chruchName, string RegistrationNo)
            {
            try
            {
                FHC fds = BusinessLogic.Chruch.HolyCommunionBL.GetHolyDetails(chruchName, RegistrationNo);
                return Json(new { message = fds });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Fetch the Burial Data" });
            }
        }

        [HttpPost]
        public JsonResult UpdateHolyCommunion(FHC holyCommunionmViewModel)
        {
            try
            {
                int i = BusinessLogic.Chruch.HolyCommunionBL.UpdateHolyCommunionDetails(holyCommunionmViewModel);
                if (i > 0 || i == -1)
                {
                    return Json(new { message = "Successfully Updated Holy Communion Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Holy Communion Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Holy Communion Data" });
            }
        }


        public ActionResult ViewCommunity()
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

        public ActionResult ViewCertificates()
        {
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"].ToString();
            }
            return View();
        }
        public ActionResult ViewPreCertificates()
        {
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"].ToString();
            }
            return View();
        }

        public ActionResult FullViewHoly()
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
        public JsonResult DeleteHolyByID(string chruchName, string RegistrationNumber)
        {
            try
            {
                List<ViewHolyCommunionViewModel> familyModelList = new List<ViewHolyCommunionViewModel>();
                familyModelList = BusinessLogic.Chruch.HolyCommunionBL.DeleteHolyByID(chruchName, RegistrationNumber);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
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
                int i = ChruchServiceDBO.SaveupdateHolyCommunionBill(model, "1");
                if (i == 0)
                {
                    ViewBag.Message = "An error occurred";
                    return RedirectToAction("ViewHolyCommunion", "PSPHolyCommunion");
                    // return Json(new { success = false, message = "An error occurred: " });
                }
                else
                {
                    TempData["Message"] = "Payment Successful !";
                    ViewBag.Message = "Payment Successful !";
                    return RedirectToAction("ViewCertificates", new { RegHolytismNo = model.StringIdForOtherTypeBil, ChurchName = model.ChurchName });

                    //return RedirectToAction("ViewHolyCommunion", "PSPHolyCommunion");
                    //return Json(new { success = true, message="Subscription Successfully !" });
                }
            }
            catch (Exception ex)
            {
                // return Json(new { success = false, message = "An error occurred: " + ex.Message });
                return RedirectToAction("ViewHolyCommunion", "PSPHolyCommunion");
            }
        }

    }
}