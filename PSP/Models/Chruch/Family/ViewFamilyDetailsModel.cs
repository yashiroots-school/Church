using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PSP.Models.Chruch.DashBoard;

namespace PSP.Models.Chruch.Family
{
    public class ViewFamilyDetailsModel
    {
        public int HeadFamilyId {  get; set; }  
        public string RegistrationNumber { get; set; }
        public string HeadName { get; set; }
        public string Ethnicity { get; set; }
        public string PhoneNumber { get; set; }
        public string Zone { get; set; }
        public string ZoneCode { get; set; }
    }
    public class ViewFamilyAndZonalDetailsModel
    {
        public virtual ViewFamilyDetailsModel family { get; set; }
        public virtual Zone zone { get; set; }
    }
}