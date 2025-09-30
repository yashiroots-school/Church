using PSP.Models.Chruch.DashBoard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch
{
    public class ReportFilterModel
    {
            public string FromDate { get; set; }
            public string FamilyNo { get; set; }
             public string ToDate { get; set; }
            public string Year { get; set; }
            public string PaymentMode { get; set; }
            public string ChurchName { get; set; }
    }
    public class DonationReportViewModel
    {
        public DonationReportViewModel()
        {
            ReportFilterModel = new ReportFilterModel(); // ✅ ensure not null
        }
        public virtual ReportFilterModel ReportFilterModel { get; set; }
        public virtual List<DonationMaster> DonationMasters { get; set; }
    }
    public class BaptismReportModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public DateTime DateOfBaptism { get; set; }
        public DateTime DeathDate { get; set; }

        public int BillingId { get; set; }
        public DateTime CreatedDate { get; set; }

        public string MemberId { get; set; }  // e.g., "02/1991" — so keep as string
        public int Year { get; set; }

        public string PaymentMode { get; set; }
        public string MainHeading { get; set; }

        public decimal Total { get; set; }
        public decimal BillAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal DueAmount { get; set; }

        public string BillingYear { get; set; } // assuming this is like "2025"
    }
    public class BaptismReportViewModel
    {
        public BaptismReportViewModel()
        {
            ReportFilterModel = new ReportFilterModel();
        }
        public virtual ReportFilterModel ReportFilterModel { get; set; }
        public virtual List<BaptismReportModel> BaptismReportModel { get; set; }
    }
    public class SubscriprtionReportModel
    {
        public int BillingId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string MemberId { get; set; }
        public string HeadName { get; set; }
        public int Year { get; set; }
        public string PaymentMode { get; set; }
        public string MainHeading { get; set; }
        public decimal Total { get; set; }
        public decimal BillAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal DueAmount { get; set; }
        public string SubHeadings { get; set; }
        public string BillingYear { get; set; } // assuming this is like "2025"
    }
    public class SubscriptionReportViewModel
    {
        public SubscriptionReportViewModel()
        {
            ReportFilterModel = new ReportFilterModel();
        }
        public virtual ReportFilterModel ReportFilterModel { get; set; }
        public virtual List<SubscriprtionReportModel> SubscriprtionReportModel { get; set; }
    }
    public class FamilyDropDown
    { 
    
    public long FamilyId { get; set; }
    public string FamilyName { get; set; }
    }
    public class MassBookingReportModel
    {
        public string MassBookingName { get; set; }
        public DateTime MassBookingDate { get; set; }

        public int BillingId { get; set; }
        public string BillingYear { get; set; }

        public DateTime CreatedDate { get; set; }
        public string MemberId { get; set; }

        public int Year { get; set; }
        public string MainHeading { get; set; }

        public decimal Total { get; set; }
        public decimal BillAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal DueAmount { get; set; }

        public string BillHeading { get; set; }
        public string PaymentMode { get; set; }
    }
    public class MassBookingReportViewModel
    {
        public MassBookingReportViewModel()
        {
            ReportFilterModel = new ReportFilterModel();
        }
        public virtual ReportFilterModel ReportFilterModel { get; set; }
        public virtual List<MassBookingReportModel> MassBookingReportModel { get; set; }
    }
    public class MarriageReportModel
    {
        public string RegistrationNo { get; set; }
        public DateTime DateOfMarriage { get; set; }
        public string ChurchOfMarriage { get; set; }
        public string ChurchName { get; set; }

        public int BillingId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string MemberId { get; set; }

        public int Year { get; set; }
        public string PaymentMode { get; set; }
        public string MainHeading { get; set; }

        public decimal Total { get; set; }
        public decimal BillAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal DueAmount { get; set; }

        public string BillingYear { get; set; }
    }

    public class MarriageReportViewModel
    {
        public MarriageReportViewModel()
        {
            ReportFilterModel = new ReportFilterModel();
        }
        public virtual ReportFilterModel ReportFilterModel { get; set; }
        public virtual List<MarriageReportModel> MarriageReportModels { get; set; }
    }
    public class StaticsViewModel
    {
        public StaticsViewModel()
        {
            ReportFilterModel = new ReportFilterModel();
        }
        public virtual ReportFilterModel ReportFilterModel { get; set; }
        public virtual StaticsReportModel Statics { get; set; }
    }
    public class StaticsReportModel
    {
        public string ChurchName { get; set; }
        public long Baptism1Yr { get; set; }


        public long Baptism1To7Yr { get; set; }  // e.g., "02/1991" — so keep as string
        public long Baptism1To7plusYr { get; set; }

        public long TotalBaptism { get; set; }
        public long Confirmation { get; set; }
        public long FHC { get; set; }

        //public decimal Total { get; set; }
        //public decimal BillAmount { get; set; }
        //public decimal PaidAmount { get; set; }
        //public decimal Discount { get; set; }
        //public decimal DueAmount { get; set; }

        public string MainHeading { get; set; } // assuming this is like "2025"
    }

}
