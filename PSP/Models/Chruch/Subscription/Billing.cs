using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Subscription
{
    public class Billing
    {
        public int BillingId { get; set; }
        public string MemberId { get; set; }
        public string Heading { get; set; }
        public decimal Amount { get; set; }
        public int Year { get; set; }
    }
}
