using Microsoft.Ajax.Utilities;
using PSP.BusinessLogic.Chruch;  // Make sure you include your namespaces
using PSP.Models;
using PSP.Models.Chruch;
using PSP.Models.Chruch.Billing;
using PSP.Models.Chruch.DashBoard;
using PSP.Models.Chruch.Marriage;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace PSP.Controllers
{
    public class ReportController : Controller
    {
        public ActionResult ViewDonationReports(DonationReportViewModel donationReportViewModel)
        {
            ReportFilterModel reportFilterModel = new ReportFilterModel();
               reportFilterModel = donationReportViewModel.ReportFilterModel;
            if (reportFilterModel == null || reportFilterModel.FromDate == null )
            {
                reportFilterModel.FromDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy")); //DateTime.Now.ToString("dd/MM/yyyy");
                reportFilterModel.ToDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy"));
            }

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
            ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");
           
            DataTable dt1 = ReportBL.GetChurchDetails("1");
            List<ChurchDetails> churchDetails = new List<ChurchDetails>();
            foreach (DataRow row in dt1.Rows)
            {
                ChurchDetails churchDetail = new ChurchDetails
                {

                    ChurchName = row["ChurchName"].ToString(),
                    Id = Convert.ToInt32(row["Id"]),

                };
                churchDetails.Add(churchDetail);
            }
            if (churchDetails.Count == 1)
            {
                reportFilterModel.ChurchName = churchDetails.First().Id.ToString();  // Auto-select
            }
            ViewBag.ChurchDetails = churchDetails;
            List<DonationMaster> donationMasters = new List<DonationMaster>();
            donationMasters = DashBoardPages.GetAllDeonationDeatils(reportFilterModel.ChurchName, "", "", "", "", "", reportFilterModel.PaymentMode);
            DateTime fromDate = DateTime.ParseExact(reportFilterModel.FromDate,"dd/MM/yyyy",CultureInfo.InvariantCulture);
            DateTime toDate = DateTime.ParseExact(reportFilterModel.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            donationReportViewModel.DonationMasters = donationMasters.Where(x => x.TransactionDate.HasValue && x.TransactionDate.Value.Date >= fromDate.Date &&x.TransactionDate.Value.Date <= toDate.Date).ToList();
            donationReportViewModel.ReportFilterModel = reportFilterModel;
            return View(donationReportViewModel);

        }
        public ActionResult ViewSubscriptionReports(SubscriptionReportViewModel donationReportViewModel)
        {
            ReportFilterModel reportFilterModel = new ReportFilterModel();
            reportFilterModel = donationReportViewModel.ReportFilterModel;
            if (reportFilterModel == null || reportFilterModel.FromDate == null)
            {
                reportFilterModel.FromDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy")); //DateTime.Now.ToString("dd/MM/yyyy");
                reportFilterModel.ToDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy"));
            }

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
            ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");

            DataTable dt1 = ReportBL.GetChurchDetails("1");
            DataTable dt2 = ReportBL.GetFamilyDropDown("1");
            List<ChurchDetails> churchDetails = new List<ChurchDetails>();
            List<FamilyDropDown> familyDropDown = new List<FamilyDropDown>();
            foreach (DataRow row in dt1.Rows)
            {
                ChurchDetails churchDetail = new ChurchDetails
                {

                    ChurchName = row["ChurchName"].ToString(),
                    Id = Convert.ToInt32(row["Id"]),

                };
                churchDetails.Add(churchDetail);
            }
            if (churchDetails.Count == 1)
            {
                reportFilterModel.ChurchName = churchDetails.First().Id.ToString();  // Auto-select
            }
            ViewBag.ChurchDetails = churchDetails;
            foreach (DataRow row in dt2.Rows)
            {
                FamilyDropDown familyDrop = new FamilyDropDown
                {

                    FamilyName = row["HeadName"].ToString(),
                    FamilyId = Convert.ToInt32(row["HeadFamilyId"]),

                };
                familyDropDown.Add(familyDrop);
            }
            ViewBag.FamilyDropDown = familyDropDown;
            donationReportViewModel.ReportFilterModel = reportFilterModel;
            donationReportViewModel.SubscriprtionReportModel = ReportBL.GetSubscriptionReports(reportFilterModel.ChurchName, reportFilterModel.FromDate, reportFilterModel.ToDate, reportFilterModel.PaymentMode,reportFilterModel.Year,reportFilterModel.FamilyNo);


            return View(donationReportViewModel);

        }
        public ActionResult ViewMassBookingReports(MassBookingReportViewModel donationReportViewModel)
        {
            ReportFilterModel reportFilterModel = new ReportFilterModel();
            reportFilterModel = donationReportViewModel.ReportFilterModel;
            if (reportFilterModel == null || reportFilterModel.FromDate == null)
            {
                reportFilterModel.FromDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy")); //DateTime.Now.ToString("dd/MM/yyyy");
                reportFilterModel.ToDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy"));
            }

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
            ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");

            DataTable dt1 = ReportBL.GetChurchDetails("1");
            List<ChurchDetails> churchDetails = new List<ChurchDetails>();
            foreach (DataRow row in dt1.Rows)
            {
                ChurchDetails churchDetail = new ChurchDetails
                {

                    ChurchName = row["ChurchName"].ToString(),
                    Id = Convert.ToInt32(row["Id"]),

                };
                churchDetails.Add(churchDetail);
            }
            if (churchDetails.Count == 1)
            {
                reportFilterModel.ChurchName = churchDetails.First().Id.ToString();  // Auto-select
            }
            ViewBag.ChurchDetails = churchDetails;
            donationReportViewModel.ReportFilterModel = reportFilterModel;
            donationReportViewModel.MassBookingReportModel = ReportBL.GetMassBookingReports(reportFilterModel.ChurchName, reportFilterModel.FromDate, reportFilterModel.ToDate, reportFilterModel.PaymentMode, reportFilterModel.Year);


            return View(donationReportViewModel);

        }
        public ActionResult ViewMarriageReports(MarriageReportViewModel donationReportViewModel)
        {
            ReportFilterModel reportFilterModel = new ReportFilterModel();
            reportFilterModel = donationReportViewModel.ReportFilterModel;
            if (reportFilterModel == null || reportFilterModel.FromDate == null)
            {
                reportFilterModel.FromDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy")); //DateTime.Now.ToString("dd/MM/yyyy");
                reportFilterModel.ToDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy"));
            }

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
            ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");

            DataTable dt1 = ReportBL.GetChurchDetails("1");
            List<ChurchDetails> churchDetails = new List<ChurchDetails>();
            foreach (DataRow row in dt1.Rows)
            {
                ChurchDetails churchDetail = new ChurchDetails
                {

                    ChurchName = row["ChurchName"].ToString(),
                    Id = Convert.ToInt32(row["Id"]),

                };
                churchDetails.Add(churchDetail);
            }
            if (churchDetails.Count == 1)
            {
                reportFilterModel.ChurchName = churchDetails.First().Id.ToString();  // Auto-select
            }
            ViewBag.ChurchDetails = churchDetails;
            donationReportViewModel.ReportFilterModel = reportFilterModel;
            donationReportViewModel.MarriageReportModels = ReportBL.GetMarriageReport(reportFilterModel.ChurchName, reportFilterModel.FromDate, reportFilterModel.ToDate, reportFilterModel.PaymentMode, reportFilterModel.Year);


            return View(donationReportViewModel);

        }
        public ActionResult ViewBaptismReports(BaptismReportViewModel donationReportViewModel)
        {
            ReportFilterModel reportFilterModel = new ReportFilterModel();
            reportFilterModel = donationReportViewModel.ReportFilterModel;
            if (reportFilterModel == null || reportFilterModel.FromDate == null)
            {
                reportFilterModel.FromDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy")); //DateTime.Now.ToString("dd/MM/yyyy");
                reportFilterModel.ToDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy"));
            }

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
            ViewBag.PaymentMode = MastersBL.GetMasteDropDown("1", "PaymentMode");

            DataTable dt1 = ReportBL.GetChurchDetails("1");
            List<ChurchDetails> churchDetails = new List<ChurchDetails>();
            foreach (DataRow row in dt1.Rows)
            {
                ChurchDetails churchDetail = new ChurchDetails
                {

                    ChurchName = row["ChurchName"].ToString(),
                    Id = Convert.ToInt32(row["Id"]),

                };
                churchDetails.Add(churchDetail);
            }
            if (churchDetails.Count == 1)
            {
                reportFilterModel.ChurchName = churchDetails.First().Id.ToString();  // Auto-select
            }
            ViewBag.ChurchDetails = churchDetails;
            donationReportViewModel.ReportFilterModel = reportFilterModel;
            donationReportViewModel.BaptismReportModel = ReportBL.GetBaptimsReports(reportFilterModel.ChurchName, reportFilterModel.FromDate, reportFilterModel.ToDate, reportFilterModel.PaymentMode, reportFilterModel.Year);

            return View(donationReportViewModel);

        }
        public static string ConvertToDDMMYYYY(string inputDate)
        {
            if (string.IsNullOrWhiteSpace(inputDate))
                return DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            string[] formats = new[]
            {
            "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "M/d/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy/MM/dd"
        };

            if (DateTime.TryParseExact(inputDate, formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime parsedDate))
            {
                return parsedDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

            // fallback to current date if parsing fails
            return DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        public  ActionResult ViewStatics(StaticsViewModel staticsViewModel)
        {
            ReportFilterModel reportFilterModel = new ReportFilterModel();
            reportFilterModel = staticsViewModel.ReportFilterModel;
            if (reportFilterModel == null || reportFilterModel.FromDate == null)
            {
                reportFilterModel.FromDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy")); //DateTime.Now.ToString("dd/MM/yyyy");
                reportFilterModel.ToDate = ConvertToDDMMYYYY(DateTime.Now.ToString("dd/MM/yyyy"));
            }
            DataTable dt1 = ReportBL.GetChurchDetails("1");
            List<ChurchDetails> churchDetails = new List<ChurchDetails>();
            foreach (DataRow row in dt1.Rows)
            {
                ChurchDetails churchDetail = new ChurchDetails
                {

                    ChurchName = row["ChurchName"].ToString(),
                    Id = Convert.ToInt32(row["Id"]),

                };
                churchDetails.Add(churchDetail);
            }
            if (churchDetails.Count == 1)
            {
                reportFilterModel.ChurchName = churchDetails.First().Id.ToString();  // Auto-select
            }
            ViewBag.ChurchDetails = churchDetails;
            staticsViewModel.ReportFilterModel = reportFilterModel;
            staticsViewModel.Statics = ReportBL.GetStaticsReport(reportFilterModel.ChurchName, reportFilterModel.FromDate, reportFilterModel.ToDate);
            staticsViewModel.Statics.TotalBaptism= staticsViewModel.Statics.Baptism1Yr+ staticsViewModel.Statics.Baptism1To7Yr+ staticsViewModel.Statics.Baptism1To7plusYr;
            return View(staticsViewModel);
        }

    }
}
