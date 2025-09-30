using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Marriage
{
    public class AddMarriageView
    {
        public int Id { get; set; }

        public string BridegroomFamilyNumber { get; set; }
        public string BrideFamilyNumber { get; set; }

        public string ChruchName { get; set; }
        public string Marriageheldattheparishof { get; set; }
        public string RegisterNo { get; set; }
        public DateTime Dateofmarriage { get; set; }

        public string DateofmarriageStr { get; set; }
        public string Placeofmarriage { get; set; }
        public string BridegroomName { get; set; }
        public string Surname { get; set; }

        public string BSurname { get; set; }
        public string BrideName { get; set; }
        public string BridegroomFatherSurName{ get; set; }
        public string BridegroomFatherName { get; set; }
        public string BridegroomMotherSurName { get; set; }
        public string BridegroomMotherName { get; set; }
        public string BrideFatherSurName { get; set; }
        public string BrideFatherName { get; set; }
        public string BrideMotherSurName { get; set; }
        public string BrideMotherName { get; set; }
        public string BridegroomDOBAge { get; set; }
        public string BridegDOBAge { get; set; }
        public string BridegroomReligion { get; set; }
        public string BrideReligion { get; set; }
        public string BridegroomNationality { get; set; }
        public string BrideNationality { get; set; }
        public string BridegroomDomicile { get; set; }
        public string BrideDomicile { get; set; }
        public string BridegroomOccupation { get; set; }
        public string BrideOccupation { get; set; }
        public string WitnessName1 { get; set; }
        public string WitnessSurName1 { get; set; }
        public string WitnessDomicile1 { get; set; }
        public string WitnessName2{ get; set; }
        public string WitnessSurName2 { get; set; }
        public string WitnessDomicile2 { get; set; }
        public string Minister { get; set; }
        public string Remarks { get; set; }

       

    }
}