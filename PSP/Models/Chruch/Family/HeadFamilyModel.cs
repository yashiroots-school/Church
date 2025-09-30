using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Family
{
    public class FamilyMember
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Relationship { get; set; }
        public bool IsFamilyHead { get; set; }
    }

    public class HeadFamilyModel
    {
        public string ChurchName { get; set; }
        public string RegistrationNumber { get; set; }
        public string HeadName { get; set; }
        public string PhoneNumber { get; set; }
        public string PersonalEmail { get; set; }
        public DateTime DateOfRegistration { get; set; }
        public DateTime? DateOfLeaving { get; set; }
        public string HeadNativeParish { get; set; }
        public string PreviousParish { get; set; }
        public string Ethnicity { get; set; }
        public string Residence { get; set; }
        public string LanguageCommunity { get; set; }
        public string Zone { get; set; }
        public string ZoneCode { get; set; }
        public string ZonePatron { get; set; }
        public string DoorNo { get; set; }
        public string Street { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
        public string ZoneBcc { get; set; }
        public string PermanentDoorNo { get; set; }
        public string PermanentStreet { get; set; }
        public string PermanentState { get; set; }
        public string PermanentPin { get; set; }
        public string PermanentZoneBcc { get; set; }
        public string Notes { get; set; }
        public int? ZoneId { get; set; }
        public List<FamilyMember> FamilyMembers { get; set; }
        public virtual List<SubscriprtionReportModel> SubscriprtionReportModel { get; set; }
    }
}
