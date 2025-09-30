using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Family
{
    public class AddFamilyHeadViewModel
    {

        public int ID { get; set; }
        public string ChruchName { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Ethnicity { get; set; }
        public string OfficePhoneNo { get; set; }
        public string PersonalPhoneNo { get; set; }
        public string DoorNo { get; set; }
        public string StreetNo { get; set; }
        public string State { get; set; }
        public string Zone { get; set; }
        public string OfficeEmail { get; set; }
        public string PersonalEmail { get; set; }
        public string DocAttached { get; set; }
        public string AddtionalInfo { get; set; }
        public string ExtraordinaryPersons { get; set; }
        public string Residence { get; set; }
        public string FormerParishBook { get; set; }
        public DateTime YearofjoiningOLSHParish { get; set; }
        public string Status { get; set; }
        public string OtherDetails { get; set; }
        public string YearofjoiningOLSHParishStr { get; set; }
        public string FamilyNumber { get; set; }
        public string ZoneName { get; set; }
        public string ZoneCode { get; set; }
        public string ZonePatron { get; set; }
    }
}