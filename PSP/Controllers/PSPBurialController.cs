using PSP.BusinessLogic.Chruch;
using PSP.DataBaseLogic.Chruch;
using PSP.Models.Chruch.Billing;
using PSP.Models.Chruch.Burial;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class PSPBurialController : Controller
    {
        // GET: PSPBurial
        public ActionResult AddBurial()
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
        public JsonResult SaveNewBurial(AddBurialViewModel burialViewModel)
        {
            try
            {
                int i = BurialBL.AddBurialDetails(burialViewModel);
                if (i <= 0)
                {
                    return Json(new { message = "Successfully Saved Burial Data." });
                }
                else
                {
                    return Json(new { message = "Error in Saving the Burial Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Burial Data" });
            }
        }

        public ActionResult ViewDetails()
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
                ViewBag.BillHeadings = BillingBL.GetBillHeading("1", "Burial");
                BillDetailsViweModel billDetailsViweModel = new BillDetailsViweModel();
                return View(billDetailsViweModel);
            }
            else
            {
                return RedirectToAction("Login", "PSP");
            }
        }


        [HttpPost]
        public JsonResult GetChruchDetailsByNo(string chruchName, string No)
        {
            try
            {

                List<ViewBurialModel> burialModelList = new List<ViewBurialModel>();
                burialModelList = BurialBL.GetBurialDetailsListByNo(chruchName, No);
                return Json(new { message = burialModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Burial Data" });
            }
        }


        [HttpPost]
        public JsonResult GetChruchDetailsByName(string chruchName, string Name)
        {
            try
            {

                List<ViewBurialModel> baptismModelList = new List<ViewBurialModel>();
                baptismModelList = BurialBL.GetBurialDetailsListByName(chruchName, Name);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Burial Data" });
            }
        }
        
        [HttpPost]
        public JsonResult GetAllBurialDetails(string chruchName, string Name, string placeofBirth, string DateofBurial, string DateofDeath, string placeofBurial)
        {
            try
            {

                List<ViewBurialModel> baptismModelList = new List<ViewBurialModel>();
                baptismModelList = BurialBL.GetAllBurialDetails(chruchName, Name, placeofBirth, DateofBurial, DateofDeath, placeofBurial);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Burial Data" });
            }
        }

        public ActionResult EditBurial()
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
        public JsonResult GetBurialDetails(string chruchName, string id)
        {

            try
            {
                int idval = Convert.ToInt32(id);
                AddBurialViewModel baptismModel = new AddBurialViewModel();
                baptismModel = BurialBL.GetBurialByID(chruchName, idval);
                return Json(new { message = baptismModel });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Fetch the Burial Data" });
            }

        }



        [HttpPost]
        public JsonResult UpdateBurial(AddBurialViewModel burialViewModel)
        {
            try
            {
                int i = BurialBL.UpdateBurialDetails(burialViewModel, burialViewModel.ID);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Updated Burial Data." });
                }
                else
                {
                    return Json(new { message = "Error in Updating the Burial Data" });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Updating the Burial Data" });
            }
        }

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
        public ActionResult FullViewBurial()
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
        public JsonResult DeleteBurialDetailsById(string chruchName, string id)
        {

            try
            {
                int Id = Convert.ToInt32(id);
                List<ViewBurialModel> baptismModelList = new List<ViewBurialModel>();
                baptismModelList = BurialBL.DeleteBurialBuID(chruchName, Id);
                return Json(new { message = baptismModelList });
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
                int i = ChruchServiceDBO.SaveupdateBurialBill(model, "1");
                if (i == 0)
                {
                    ViewBag.Message = "An error occurred";
                    return RedirectToAction("ViewDetails", "PSPBurial");
                    // return Json(new { success = false, message = "An error occurred: " });
                }
                else
                {
                    TempData["Message"] = "Payment Successful !";
                    ViewBag.Message = "Payment Successful !";
                    // return RedirectToAction("ViewDetails", "PSPBurial");
                    string url = Url.Action("ViewCertificates", "PSPBurial") + $"?Id={model.FamilyId}&C={model.ChurchName}";
                    return Redirect(url);
                    // return RedirectToAction("ViewCertificates", new { Id = model.FamilyId, C = model.ChurchName });
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message.ToString();
                ViewBag.Message = ex.Message.ToString();
                // return Json(new { success = false, message = "An error occurred: " + ex.Message });
                return RedirectToAction("ViewDetails", "PSPBurial");
            }
        }

    }
}