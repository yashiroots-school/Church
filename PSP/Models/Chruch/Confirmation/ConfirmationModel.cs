using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Confirmation
{
    public class ConfirmationModel
    {

        public int ID { get; set; }
        public string ChruchName { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string gender { get; set; }
        public string FatherName { get; set; }

        public string MotherName { get; set; }
        public DateTime DateofBaptism { get; set; }
        public string DateofBaptismStr { get; set; }
        public string PlaceofBaptism { get; set; }
        public string Residence { get; set; }

        public string GodFather { get; set; }
        public string GodMother { get; set; }

        public DateTime DateofConfirmation { get; set; }
        public string DateofConfirmationStr { get; set; }
        public string PlaceofConfirmation { get; set; }
        public string MinisterofConfirmation { get; set; }

        public string No { get; set; }

    }
}