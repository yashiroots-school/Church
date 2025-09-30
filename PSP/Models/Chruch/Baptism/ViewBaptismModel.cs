using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Baptism
{
    public class ViewBaptismModel
    {
        public string ChruchName { get; set; }
        public string RegBaptismNo { get; set; }
        public string PlaceofBaptism { get; set; }
        public DateTime? DateofBaptism { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Sex { get; set; }
        public string BillId {  get; set; } 

    }
}