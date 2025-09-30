using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Subscription
{
    public class ViewFeeDetailsModel
    {
        public string FamilyNumber { get; set; }
        public string Name { get; set; }
        public string PersonalPhoneNo { get; set; }
    }

    public class BillDetailsViweModel
    {
        [Key]
        public int BillDetailId { get; set; } = 0;
        public int BillId { get; set; } = 0;
        public List<int> SelectedBillHeadings { get; set; } = new List<int>();
        public string BillHeading { get; set; }
        public string SubHeading { get; set; }
        public int FamilyRegistrationNo { get; set; } = 0;
        public int FamilyId { get; set; }
        public string Year { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal ToPayAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }
        public string PaymentMode { get; set; }
        public DateTime PaidDate { get; set; }
        public string BillGeneratedBy { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string StringIdForOtherTypeBil { get; set; }
        public string RegisterId {  get; set; } 
        public string ChurchName {  get; set; } 
    }

    public enum PaymentMode
    {
        Cash = 1,
        Online = 2,
        Cheque= 3
    }
}
