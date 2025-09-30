using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Subscription
{
    public class DetailBilling
    {
       
        public int PayId { get; set; }  

        public string FamilyNumber { get; set; } 

        public decimal TotalAmount { get; set; } 

        public decimal ReceivedAmount { get; set; }  

        public decimal DueAmount { get; set; } 

        public string Year { get; set; }
    }
}
