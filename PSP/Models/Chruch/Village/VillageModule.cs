using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Village
{
    public class VillageModule
    {

        public int Id { get; set; }
        public string ChruchName { get; set; }
        public string VillageName { get; set; }
        public string MotherName { get; set; }
        public string Idno { get; set; }
        public string Sex { get; set; }
        public string CatGroup { get; set; }
        public string NoofMaleChildren { get; set; }
        public string Headoffamilyname { get; set; }
        public string NoofFemaleChildren { get; set; }
        public string FatherName { get; set; }
        public string OtherMembers { get; set; }
    }
}