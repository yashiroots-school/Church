using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Betrothal
{
    public class AddBetrothalModel
    {
        public int ID { get; set; }
        public DateTime DateOfBetrothal { get; set; }
        public string BGbaptismName { get; set; }
        public string BGSurname { get; set; }


        public string BGAddress { get; set; }
        public string BGParish { get; set; }
        public string BGSuiChurch { get; set; }
        public string BGFather { get; set; }

        public string BGMother { get; set; }
        public string BGParishDio { get; set; }
        public DateTime BGDOBirth { get; set; }
        public DateTime BGDOBaptism { get; set; }
        public string BGPlaceOfBaptism { get; set; }
        public string BBaptismName { get; set; }
        public string BSurname { get; set; }
        public string BAddress { get; set; }
        public string BParish { get; set; }
        public string BSuriChruch { get; set; }
        public string BFather { get; set; }
        public string BMother { get; set; }
        public string BParishDio { get; set; }
        public DateTime BDOBrith { get; set; }
        public DateTime BDOBaptism { get; set; }
        public string BPlaceOfBaptism { get; set; }
        public string SignOfBrideGroom { get; set; }
        public string SignOfBride { get; set; }
        public string Minister { get; set; }
        public string W1Name { get; set; }
        public string W1Parish { get; set; }
        public string W1Sign { get; set; }
        public string W2Name { get; set; }
        public string W2Parish { get; set; }
        public string W2Sign { get; set; }
        public DateTime DOBanns { get; set; }
        public DateTime DOMarriage { get; set; }
        public string PlaceOfMarriage { get; set; }
        public string PermissionObtined { get; set; }
        public string NameAndSignOfPriest { get; set; }
        public string Remarks { get; set; }
        public string DateOfBetrothalStr { get; set; }
        public string BGDOBirthStr { get; set; }
        public string BGDOBaptismStr { get; set; }
        public string BDOBrithStr { get; set; }
        public string BDOBaptismStr { get; set; }
        public string DOBannsStr { get; set; }
        public string DOMarriageStr { get; set; }

    }

}