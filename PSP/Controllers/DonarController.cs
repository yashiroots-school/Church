using PSP.BusinessLogic.Chruch;  // Make sure you include your namespaces
using PSP.Models;
using PSP.Models.Chruch.DashBoard;
using PSP.Models.Chruch.Marriage;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class DonarController : Controller
    {
        public ActionResult ViewDonar()
        {
            ViewBag.Message = TempData["Message"];
            return View();
           
        }

        public ActionResult DonarReceipt(int Id = 0, string churchName = null)
        {
            DonationMaster donationMaster = new DonationMaster();
            if (Id == 0)
            {
                donationMaster = new DonationMaster();
                donationMaster.DonationId = 0;
                donationMaster.DonarCountry = "India";
            }
            else
            {
                List<DonationMaster> donationMasters = new List<DonationMaster>();
                DashBoardPages dashboard = new DashBoardPages();
                donationMasters = GetDonationDetails(churchName, "", "", "", "", "", "", Id.ToString());
                donationMaster = donationMasters.FirstOrDefault();
            }
            ViewBag.CountryList = new List<SelectListItem>
            {
                new SelectListItem { Text = "-Select Country-", Value = "" },
                new SelectListItem { Text = "Canada", Value = "Canada" },
                new SelectListItem { Text = "United Kingdom", Value = "United Kingdom" },
                new SelectListItem { Text = "India", Value = "India" },
                new SelectListItem { Text = "Australia", Value = "Australia" },
                new SelectListItem { Text = "Germany", Value = "Germany" },
                new SelectListItem { Text = "France", Value = "France" },
                new SelectListItem { Text = "Japan", Value = "Japan" },
                new SelectListItem { Text = "China", Value = "China" },
                new SelectListItem { Text = "Brazil", Value = "Brazil" }
            };
            return View(donationMaster);
            
        }
        //public ActionResult ViewReceipt()
        //{
        //    return View();
        //}
        public ActionResult RegistrationPage(int Id = 0, string churchName = null)
        {
            DonationMaster donationMaster = new DonationMaster();
            if (Id == 0)
            {
                donationMaster = new DonationMaster();
                donationMaster.DonationId = 0;
                donationMaster.DonarCountry = "India";
            }
            else
            {
                List<DonationMaster> donationMasters= new List<DonationMaster>();
                DashBoardPages dashboard = new DashBoardPages();
                donationMasters = GetDonationDetails(churchName,  "", "", "", "", "",  "",  Id.ToString());
                donationMaster = donationMasters.FirstOrDefault();
            }
            ViewBag.CountryList = new List<SelectListItem>
            {
                new SelectListItem { Text = "-Select Country-", Value = "" },
                new SelectListItem { Text = "Canada", Value = "Canada" },
                new SelectListItem { Text = "United Kingdom", Value = "United Kingdom" },
                new SelectListItem { Text = "India", Value = "India" },
                new SelectListItem { Text = "Australia", Value = "Australia" },
                new SelectListItem { Text = "Germany", Value = "Germany" },
                new SelectListItem { Text = "France", Value = "France" },
                new SelectListItem { Text = "Japan", Value = "Japan" },
                new SelectListItem { Text = "China", Value = "China" },
                new SelectListItem { Text = "Brazil", Value = "Brazil" }
            };
            return View(donationMaster);

        }
        [HttpPost]
        public ActionResult RegistrationPage(DonationMaster donationMaster)
        {

            try
            {
                if (donationMaster.TransactionDate == null)
                {
                    donationMaster.TransactionDate=DateTime.Now;
                }
                int result = DashBoardPages.AddUpdateDonation(donationMaster);
                if (result != 0)
                {
                    ViewBag.Message = "Successfully Saved Parish data";
                    return RedirectToAction("ViewZones");
                }
                else
                {
                    ViewBag.Message = "Error in Saving Data";
                    ViewBag.CountryList = new List<SelectListItem>
                    {
                        new SelectListItem { Text = "-Select Country-", Value = "" },
                        new SelectListItem { Text = "Canada", Value = "Canada" },
                        new SelectListItem { Text = "United Kingdom", Value = "United Kingdom" },
                        new SelectListItem { Text = "India", Value = "India" },
                        new SelectListItem { Text = "Australia", Value = "Australia" },
                        new SelectListItem { Text = "Germany", Value = "Germany" },
                        new SelectListItem { Text = "France", Value = "France" },
                        new SelectListItem { Text = "Japan", Value = "Japan" },
                        new SelectListItem { Text = "China", Value = "China" },
                        new SelectListItem { Text = "Brazil", Value = "Brazil" }
                    };
                    return View("RegistrationPage", donationMaster);
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                ViewBag.Message = "Error in Saving Data";
                ViewBag.CountryList = new List<SelectListItem>
            {
                new SelectListItem { Text = "-Select Country-", Value = "" },
                new SelectListItem { Text = "Canada", Value = "Canada" },
                new SelectListItem { Text = "United Kingdom", Value = "United Kingdom" },
                new SelectListItem { Text = "India", Value = "India" },
                new SelectListItem { Text = "Australia", Value = "Australia" },
                new SelectListItem { Text = "Germany", Value = "Germany" },
                new SelectListItem { Text = "France", Value = "France" },
                new SelectListItem { Text = "Japan", Value = "Japan" },
                new SelectListItem { Text = "China", Value = "China" },
                new SelectListItem { Text = "Brazil", Value = "Brazil" }
            };
                return View("RegistrationPage", donationMaster);
                // return Json(new { message = "Error in Saving Data" });
            }
        }
        [HttpPost]
   
        public JsonResult GetAllDenationRecordsBy(string churchName, string DonarName, string DonarContact, string DonarEmail, string DonarAddress, string PaidAmount, string PaymentMode, string Id = null)
        {
            try
            {
                List<DonationMaster> familyModelList = GetDonationDetails(churchName, DonarName, DonarContact, DonarEmail, DonarAddress, PaidAmount, PaymentMode, Id);
                return Json(new { message = familyModelList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = new List<DonationMaster>() }, JsonRequestBehavior.AllowGet);
            }
        }
        public List<DonationMaster> GetDonationDetails(string churchName, string DonarName, string DonarContact, string DonarEmail, string DonarAddress, string PaidAmount, string PaymentMode, string Id = null)
        {

            List<DonationMaster> familyModelList = DashBoardPages.GetAllDeonationDeatils(churchName, DonarName, DonarContact, DonarEmail, DonarAddress, PaidAmount, PaymentMode, Id);
            if (familyModelList != null)
                return familyModelList;
            else
                return new List<DonationMaster>();
        }
    }
}
