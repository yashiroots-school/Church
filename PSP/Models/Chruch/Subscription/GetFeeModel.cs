using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Subscription
{
    public class GetConfigureBillAmountModel
    {
        public string BillHeading { get; set; }
        public bool IsActive { get; set; }
        public decimal Amount { get; set; }
        public string Year { get; set; }
    }
}
