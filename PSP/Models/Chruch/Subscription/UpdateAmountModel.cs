using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Subscription
{
    public class UpdateAmountModel
    {
        public string Year { get; set; }
        public List<BillDetail> BillDetails { get; set; }
    }

    public class BillDetail
    {
        public string BillHeading { get; set; }
        public decimal Amount { get; set; }
    }
}
