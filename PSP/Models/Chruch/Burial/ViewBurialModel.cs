using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Burial
{
    public class ViewBurialModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string DateOfDeath { get; set; }

        public string DateOfBurial { get; set; }
        public string Sex { get; set; }

        public string PlaceOfBirth { get; set; }
        public string PlaceOfBurial { get; set; }
        public string BillId {  get; set; }
        public string No { get; set; }

    }
}