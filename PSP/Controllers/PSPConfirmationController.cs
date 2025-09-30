using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using PSP.Models.Chruch.Confirmation;
using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Billing;
using PSP.Models.Chruch.Subscription;
using System.Data;
using PSP.DataBaseLogic.Chruch;

namespace PSP.Controllers
{
    public class PSPConfirmationController : Controller
    {
        // GET: PSPConfirmation
        public ActionResult AddConfirmation()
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

        public ActionResult ViewConfirmation()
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
                ViewBag.BillHeadings = BillingBL.GetBillHeading("1", "Confirmation");
                BillDetailsViweModel billDetailsViweModel = new BillDetailsViweModel();
                return View(billDetailsViweModel);
                //return View();
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }


        public ActionResult FullViewConfirmation()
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

        public ActionResult ViewCertConfirmation()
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

        public ActionResult EditConfirmation()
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
        public JsonResult SaveNewConfirmation(ConfirmationModel holyCommunionmViewModel)
        {
            try
            {
                int i = ConfirmationBL.AddConfirmationDetails(holyCommunionmViewModel);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Confirmation Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Confirmation Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Burial Data" });
            }
        }


        [HttpPost]
        public JsonResult GetConfirmationModuleByName(string chruchName, string Name)
        {
            try
            {
                List<ConfirmationModel> familyModelList = new List<ConfirmationModel>();
                familyModelList = ConfirmationBL.GetConfirmationBYName(chruchName, Name);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Getting the Confirmation Data" });
            }

        }
        [HttpPost]
        public JsonResult GetConfirmationModuleBy(string chruchName)
        {
            try
            {
                List<ConfirmationModel> familyModelList = new List<ConfirmationModel>();
                familyModelList = ConfirmationBL.GetConfirmationBY(chruchName);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Getting the Confirmation Data" });
            }

        }

        [HttpPost]
        public JsonResult GetConfirmationDetailsByID(string chruchName, string Id)
        {
            try
            {
                ConfirmationModel familyModelList = new ConfirmationModel();
                int idval = Convert.ToInt32(Id);
                familyModelList = ConfirmationBL.GetConfirmationModelByID(chruchName, idval);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Getting the Village Data" });
            }

        }

        [HttpPost]
        public JsonResult UpdateConfirmation(ConfirmationModel villageInfo)
        {
            try
            {
                int i = ConfirmationBL.UpdateConfirmationDetails(villageInfo);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Updated Confirmation Data." });
                }
                else
                {
                    return Json(new { message = "Error in Updating the Confirmation Data" });
                }

            }
            catch (Exception ex)
            {
                return Json(new { message = "Error in Updating the Confirmation Data" });
            }
        }


        [HttpPost]
        public JsonResult DeleteConfirmationDetailsByID(string chruchName, string id)
        {
            try
            {
                int ID = Convert.ToInt32(id);
                List<ConfirmationModel> familyModelList = new List<ConfirmationModel>();
                familyModelList = ConfirmationBL.DeleteConfirmationById(chruchName, ID);
                return Json(new { message = familyModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Deleting the Confirmation Data" });
            }

        }
        public ActionResult ViewPreCertificates()
        {
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"].ToString();
            }
            return View();
        }
        public ActionResult PayCertificateBill(BillDetailsViweModel model)
        {
            try
            {
                model.CreatedDate = DateTime.Now;
                model.BillGeneratedBy = Request.Cookies["Userid"].Value.ToString();
                model.CreatedBy = Request.Cookies["Userid"].Value.ToString();
                model.BillHeading = 1.ToString();
                int i = ChruchServiceDBO.SaveupdateConfirmationBill(model, "1");
                if (i == 0)
                {
                    ViewBag.Message = "An error occurred";
                    return RedirectToAction("ViewConfirmation", "PSPConfirmation");
                    // return Json(new { success = false, message = "An error occurred: " });
                }
                else
                {
                    TempData["Message"] = "Payment Successful !";
                    ViewBag.Message = "Payment Successful !";
                    string url = Url.Action("ViewCertConfirmation", "PSPConfirmation") + $"?Id={model.StringIdForOtherTypeBil}&C={model.ChurchName}";
                    return Redirect(url);
                    //return RedirectToAction("ViewCertConfirmation", new { RegHolytismNo = model.StringIdForOtherTypeBil, ChurchName = model.ChurchName });

                    //return RedirectToAction("ViewHolyCommunion", "PSPHolyCommunion");
                    //return Json(new { success = true, message="Subscription Successfully !" });
                }
            }
            catch (Exception ex)
            {
                // return Json(new { success = false, message = "An error occurred: " + ex.Message });
                return RedirectToAction("ViewConfirmation", "PSPConfirmation");
            }
        }

    }
}