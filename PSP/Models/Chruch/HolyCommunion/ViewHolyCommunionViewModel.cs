using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.HolyCommunion
{
    public class ViewHolyCommunionViewModel
    {
        public string RegistrationNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Place { get; set; }
        public DateTime Dob { get; set; }
        public int TotalRecords { get; set; }
        public string BillId {  get; set; }
        public int ID { get; set; }
    }
}