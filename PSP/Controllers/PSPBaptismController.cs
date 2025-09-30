using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PSP.Models.Chruch.Baptism;
using PSP.BusinessLogic.Chruch;
using PSP.Models.Chruch.Subscription;
using PSP.DataBaseLogic.Chruch;
using System.Data;
using PSP.Models.Chruch.Billing;

namespace PSP.Controllers
{
    public class PSPBaptismController : Controller
    {
        // GET: PSPBaptism
        public ActionResult AddBaptism()
        {
            if (Request.Cookies["Userid"] != null)
            {
                List<AddBaptismfamilyNumberModel> familyNumbers = GetFamilyNumber();
                return View(familyNumbers);
            }
            else
            {
                return RedirectToAction("Login","PSP");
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
        [HttpPost]
        public JsonResult GetFamDetailsByFamilyNumber(string FamilyNumber, string chruchName)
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

        [HttpPost]
        public JsonResult SaveNewBaptism(AddBaptismViewModel baptismViewModel)
        {
            try
            {
                int i = BaptismBL.AddBaptismDetails(baptismViewModel);
                if (i > 0 || i == -1)
                {
                    return Json(new { message = "Successfully Saved Baptism Data." });
                }
                else
                {
                    return Json(new { message = "Not Register, You have to enter all field's " });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Not Register, You have to enter all field's" });
            }
        }

        public ActionResult ViewDetails()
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
            ViewBag.BillHeadings = BillingBL.GetBillHeading("1", "Baptism");
            BillDetailsViweModel billDetailsViweModel = new BillDetailsViweModel();
            return View(billDetailsViweModel);
        }

        [HttpPost]
        public JsonResult GetChruchDetailsByNo(string chruchName, string No)
        {
            try
            {

                List<ViewBaptismModel> baptismModelList = new List<ViewBaptismModel>();
                baptismModelList = BaptismBL.GetBaptismDetailsListByNo(chruchName, No);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }
        }


        [HttpPost]
        public JsonResult GetChruchDetailsByName(string chruchName, string FamilyNumber)
        {
            try
            {

                List<ViewBaptismModel> baptismModelList = new List<ViewBaptismModel>();
                baptismModelList = BaptismBL.GetBaptismDetailsListByName(chruchName, FamilyNumber);

                return Json(new { Message = baptismModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Message = "Error in Saving the Baptism Data" });
            }
        }

        [HttpPost]
        public JsonResult GetChruchDetailsByID(string chruchName, string RegBaptismNo)
        {
            try
            {

                List<ViewBaptismModel> baptismModelList = new List<ViewBaptismModel>();
                baptismModelList = BaptismBL.GetBaptismDetailsListByID(chruchName, RegBaptismNo);

                return Json(new { Message = baptismModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { Message = "Error in Saving the Baptism Data" });
            }
        }

        public ActionResult EditBaptism()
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
            ViewBag.BillHeadings = BillingBL.GetBillHeading("1", "Baptism");
            BillDetailsViweModel billDetailsViweModel = new BillDetailsViweModel();

            return View(billDetailsViweModel);
        }

        [HttpPost]
        public JsonResult GetBaptismDetails(string chruchName, string id)
        {
            try
            {
                int idval = Convert.ToInt32(id);
                AddBaptismViewModel baptismModel = new AddBaptismViewModel();
                baptismModel = BaptismBL.GetBaptismByID(chruchName, idval);
                return Json(new { message = baptismModel });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        [HttpPost]
        public JsonResult DeleteBaptismDetails(string chruchName, string RegBaptismNo)
        {

            try
            {
                List<ViewBaptismModel> baptismModelList = new List<ViewBaptismModel>();
                baptismModelList = BaptismBL.DeleteBaptismByID(chruchName, RegBaptismNo);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Saving the Baptism Data" });
            }

        }

        [HttpPost]
        public JsonResult UpdateBaptism(BaptismRecord baptismViewModel)
        {
            try
            {
                int i = BaptismBL.UpdateBaptismDetails(baptismViewModel, baptismViewModel.RegBaptismNo);
                if (i > 0 || i == -1)
                {
                    return Json(new { message = "Successfully Updated Baptism Data." });
                }
                else
                {
                    return Json(new { message = "Not Updated Baptism Data." });
                }

            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error in Updating the Baptism Data" });
            }
        }

        //public ActionResult ViewCertificates(int id, string chruchName)
        //{
        //    List<ViewCertificatesModel> Certificates = GetViewCertificates(id.ToString(), chruchName);

        //    var s = Certificates;
        //    //ViewBag.ViewCertificatesModel = Certificates;


        //    return View(Certificates);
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
        [HttpPost]
        public static List<ViewCertificatesModel> GetViewCertificates(string id, string chruchName)
        {
            List<ViewCertificatesModel> baptismModelList = new List<ViewCertificatesModel>();
            baptismModelList = BaptismBL.GetBaptismDetailsList(id, chruchName);
            return baptismModelList;
        }

        public ActionResult FullViewBaptism()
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

        [HttpPost]
        public JsonResult SaveBaptism(BaptismRecord BaptismData)
        {
            try
            {
                int i = BaptismBL.NewBaptismDetails(BaptismData);
                if (i > 0)
                {
                    return Json(new { message = "Successfully Saved Baptism Data." });
                }
                else
                {
                    return Json(new { message = "Not Registered, You have to enter all fields" });
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Not Registered, An error occurred while saving data." });
            }
        }

        [HttpPost]
        public JsonResult GetBaptismRecordsByChurch(string chruchName, string baptismNumber, string name, string dateOfBaptism, int pageNumber, int pageSize)
        {
            try
            {
                DateTime? dtDateOfBaptism = !string.IsNullOrEmpty(dateOfBaptism) ? Convert.ToDateTime(dateOfBaptism) : (DateTime?)null;
                List<ViewBaptismModel> baptismModelList = BaptismBL.GetBaptismAllDeatils(chruchName, baptismNumber, name, dtDateOfBaptism, pageNumber, pageSize);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<object>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetBaptismCertificateRecordsByChurch(string chruchName, string baptismNumber)
        {
            try
            {

                List<ViewCertificatesModel> baptismModelList = BaptismBL.GetBaptismDetailsList(baptismNumber, chruchName);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<object>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetBaptismPreCertificateRecordsByChurch(string chruchName, string baptismNumber)
        {
            try
            {

                List<ViewCertificatesModel> baptismModelList = BaptismBL.GetPreBaptismDetailsList(baptismNumber, chruchName);
                return Json(new { message = baptismModelList });
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<object>() }, JsonRequestBehavior.AllowGet);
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
                int i = ChruchServiceDBO.SaveupdateBaptismBill(model, "1");
                if (i == 0)
                {
                    ViewBag.Message = "An error occurred";
                    return RedirectToAction("ViewDetails", "PSPBaptism");
                    // return Json(new { success = false, message = "An error occurred: " });
                }
                else
                {
                    TempData["Message"] = "Payment Successful !";
                    ViewBag.Message = "Payment Successful !";
                    return RedirectToAction("ViewCertificates", new { RegBaptismNo = model.StringIdForOtherTypeBil, C = model.ChurchName });
                    //return RedirectToAction("ViewDetails", "PSPBaptism");
                    //return Json(new { success = true, message="Subscription Successfully !" });
                }
            }
            catch (Exception ex)
            {
                // return Json(new { success = false, message = "An error occurred: " + ex.Message });
                ViewBag.Message = ex.Message.ToString();
                return RedirectToAction("ViewDetails", "PSPBaptism");
            }
        }
        [HttpPost]
        public JsonResult GetBaptismRecord(string chruchName, string RegBaptismNo)
        {
            try
            {
                BaptismRecord baptismModel = BaptismBL.GetBaptismRecordList(chruchName, RegBaptismNo);
                if (baptismModel == null)
                {
                    return Json(new { message = "No record found." });
                }
                return Json(new { message = baptismModel });
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return Json(new { message = "Error retrieving the baptism data." });
            }
        }

    }
}