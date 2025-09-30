using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Family
{
    public class AddFamilyViewModel
    {

        public string CertificatesNo { get; set; }
        public string ChruchName { get; set; }
        public string Name { get; set; }
        public DateTime DateofBirth { get; set; }

        public string DateofBirthStr { get; set; }
        public string Country { get; set; }
        public string Place { get; set; }
        public DateTime DateofBaptism { get; set; }
        public string DateofBaptismStr { get; set; }
        public string PBChruchName { get; set; }
        public string PBChruchPlace { get; set; }
        public string Sex { get; set; }
        public string GodFather { get; set; }
        public string GodMother { get; set; }
        public DateTime DateofConfirmation { get; set; }
        public string DateofConfirmationStr { get; set; }
        public string PCChruchName { get; set; }
        public string PCChruchPlace { get; set; }
        public string PCChruchPristName { get; set; }
        public DateTime Dateoffirstcommunion { get; set; }
        public string DateoffirstcommunionStr { get; set; }

        public string PCOChruchName { get; set; }
        public string PCOChruchPlace { get; set; }
        public string Nameoftheschools { get; set; }

        public string Placeoftheschools { get; set; }
        public string Qualification { get; set; }
        public string Occupation { get; set; }

        public DateTime DateofMarriage { get; set; }
        public string DateofMarriageStr { get; set; }
        public string PMChruchName { get; set; }
        public string PMChruchPlace { get; set; }
        public string MassPreferance { get; set; }
        public string ChurchActivities { get; set; }
        public DateTime DateofAnointment { get; set; }
        public string DateofAnointmentStr { get; set; }
        public string PlaceofAnointment { get; set; }
        public DateTime DateofDeath { get; set; }

        public string DateofDeathStr { get; set; }
        public string Cemetary { get; set; }
        public string OtherDetails { get; set; }

        public string FamilyMemberType { get; set; }

    }
}