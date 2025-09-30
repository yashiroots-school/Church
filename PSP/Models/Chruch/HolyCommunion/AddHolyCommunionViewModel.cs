using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.HolyCommunion
{
    public class AddHolyCommunionViewModel
    {

        public int ID { get; set; }
        public string ChruchName { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string DateoffirstCommunionStr { get; set; }
        public DateTime DateoffirstCommunion { get; set; }
        public string PlaceoffirstCommunion { get; set; }
        public string NameSurnameoffather { get; set; }
        public string NameSurnamofMother { get; set; }
        public string Residence { get; set; }
        public string Minister { get; set; }
        public string Remark { get; set; }

        public string No { get; set; }
    }
}