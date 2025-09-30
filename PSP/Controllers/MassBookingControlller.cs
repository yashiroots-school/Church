using PSP.BusinessLogic.Chruch;  // Make sure you include your namespaces
using PSP.Models;
using PSP.Models.Chruch.Marriage;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using System.Web.DynamicData;
using PSP.Models.Chruch.Family;
using PSP.Models.Chruch.Billing;
using PSP.DataBaseLogic.Chruch;
using Rotativa;
//using Microsoft.AspNetCore.Mvc; // Required for IActionResult
//using Rotativa.AspNetCore;

namespace PSP.Controllers
{
    public class MassBookingController : Controller
    {
        DataAccessLayer dal = new DataAccessLayer();
        public ActionResult ViewMassBooking()
        {
           
            
            return View();
        }
        public ActionResult ViewReceipt(int Id, string churchName)
        {
            MassBookingView massBookingView = new MassBookingView();
            massBookingView = MassBookingBL.GetMassBookingsReceipt(Id, churchName);
            return new ViewAsPdf("ViewReceipt",massBookingView)
            {
                PageSize = Rotativa.Options.Size.A5,
                PageMargins = new Rotativa.Options.Margins(5, 5, 5, 5),
              //  CustomSwitches = "--orientation Portrait" // Adjust to "Landscape" if needed
            };
        }
        public ActionResult AddMassBooking()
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
            ViewBag.MassTiming = MastersBL.GetMasteDropDown("1", "MassTiming");
            ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");
            ViewBag.MassBooking = BillingBL.GetBillHeading("1", "MassBooking");
            MassBooking massBooking=new MassBooking();
            return View(massBooking);
        }

        [HttpPost]
        public ActionResult AddMassBooking(MassBooking massBooking)
        {
            try
            {
                if (massBooking.PaymentMode == 0 || massBooking.MassBookingOffer == 0 || massBooking.MassBookingTime == 0)
                {
                    return View(massBooking);
                }
                else
                {

                    MassBookingView massBookingView = new MassBookingView();
                    massBookingView.billDetailsViweModel.CreatedDate = DateTime.Now;
                    massBookingView.billDetailsViweModel.BillGeneratedBy = Request.Cookies["Userid"].Value.ToString();
                    massBookingView.billDetailsViweModel.CreatedBy = Request.Cookies["Userid"].Value.ToString();
                    massBookingView.billDetailsViweModel.BillHeading = 1.ToString();
                    massBookingView.massBooking = massBooking;
                    massBookingView.billDetailsViweModel.BillHeading = massBooking.MassBookingOffer.ToString();
                    massBookingView.billDetailsViweModel.BillId = 0;
                    massBookingView.billDetailsViweModel.FamilyId = 0;
                    massBookingView.billDetailsViweModel.ToPayAmount = massBooking.PaymentAmount;
                    massBookingView.billDetailsViweModel.TotalAmount = massBooking.PaymentAmount;
                    massBookingView.billDetailsViweModel.PaidAmount = massBooking.PaymentAmount;
                    int i = ChruchServiceDBO.SaveupdateMassBookingBill(massBookingView, "1");
                    if (i == 0)
                    {
                        return RedirectToAction("ViewMassBooking", "MassBooking");
                        // return Json(new { success = false, message = "An error occurred: " });
                    }
                    else
                    {
                        return RedirectToAction("ViewMassBooking", "MassBooking");
                        //return Json(new { success = true, message="Subscription Successfully !" });
                    }
                    return View(new MassBooking());
                }
            }

            catch (Exception ex)
            {
                return RedirectToAction("ViewMassBooking", "MassBooking");
            }
            
        }
        [HttpPost]
        public JsonResult GetMassBookingRecords(string churchName, string name, string MassBookigOffer, string bookingDate, int pageNumber, int pageSize,string PaymentMode)
        {
            try
            {
                List<MassBooking> massBookings = MassBookingBL.GetAllMassBooking(churchName, name, MassBookigOffer, bookingDate, pageNumber, pageSize, PaymentMode);
                return Json(new { message = massBookings }, JsonRequestBehavior.AllowGet);
                //return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<ViewFamilyDetailsModel>() }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult DeleteMassBooking(string churchName, string MassBookingId)
        {
            int i = 0; 
            try
            {
                i  = MassBookingBL.DeleteMassBookng(churchName, MassBookingId);
                if (i != 0)
                {
                    return Json(new { success = true }, JsonRequestBehavior.AllowGet);
                }
                else {
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);

                }
               
            }
            catch (Exception ex)
            {
                return Json(new { success = false });
            }
        }

    }
}

