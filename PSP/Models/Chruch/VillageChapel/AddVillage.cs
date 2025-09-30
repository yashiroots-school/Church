using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.VillageChapel
{
    public class AddVillageChapel
    {
        public int ID { get; set; }
        public string ChruchName { get; set; }

        public string VillageName { get; set; }

        public string ChapelName { get; set; }

        public string Year { get; set; }

        public string Capacity { get; set; }

        public string Historyofthechapel { get; set; }

    }
}