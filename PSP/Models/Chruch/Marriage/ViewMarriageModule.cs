using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Marriage
{
    public class ViewMarriageModule
    {
        public string RegistrationNo { get; set; }
        public string ChruchName { get; set; }
        public string BridegroomName { get; set; }
        public string BrideName { get; set; }
        public DateTime? DateOfMarriage { get; set; }
        public string PlaceOfMarriage { get; set; }
        public string BillNo { get; set; }
        public int Id { get; set; }

    }
}