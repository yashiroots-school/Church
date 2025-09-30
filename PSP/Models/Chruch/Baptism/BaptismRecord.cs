using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Baptism
{
    public class BaptismRecord
    {
        public string chruchName { get; set; }
        public string RegBaptismNo { get; set; }
        public string PlaceofBaptism { get; set; }
        public DateTime? DateofBaptism { get; set; }
        public string BaptismCountry { get; set; }
        public string Minister { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DOB { get; set; }
        public int? Age { get; set; }
        public string PlaceOfBirth { get; set; }

        public string Gender { get; set; } // Gender is a comma-separated string

        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string FReligion { get; set; }
        public string MReligion { get; set; }
        public string FDomicile { get; set; }
        public string MDomicile { get; set; }
        public string FOccupation { get; set; }
        public string MOccupation { get; set; }
        public string GodParent1 { get; set; }
        public string GodParent2 { get; set; }
        public string GodParentplace1 { get; set; }
        public string GodParentplace2 { get; set; }
        public string Notes { get; set; }

        public DateTime? ConfirmationDate { get; set; }
        public string ConfirmationRegister { get; set; }
        public string ConfirmationPlace { get; set; }

        public DateTime? FhcDate { get; set; }
        public string FhcRegister { get; set; }
        public string FhcPlace { get; set; }

        public DateTime? MarriageDate { get; set; }
        public bool MarriedInParish { get; set; }
        public string MarriedRegister { get; set; }
        public string MarriagePlace { get; set; }
        public string Spouse { get; set; }

        public DateTime? DeathDate { get; set; }
        public string DeathRegister { get; set; }
        public string DeathPlace { get; set; }

        public string SocialOccupation { get; set; }
        public string Community { get; set; }
        public string Remark1 { get; set; }
        public string Remark2 { get; set; }
    }
}
