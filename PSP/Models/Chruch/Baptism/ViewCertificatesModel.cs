using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Baptism
{
    public class ViewCertificatesModel
    {
        public string ChruchName { get; set; }
        public DateTime DOBaptism { get; set; }
        public DateTime DOB { get; set; }
        public string No { get; set; }
        public string Age { get; set; }
        public string PlaceOfBirth { get; set; }
        public string Name { get; set; }
        public string MotherTongue { get; set; }
        public string Sex { get; set; }
        public string FatherName { get; set; }
        public string Sakrament { get; set; }
        public string MotherName { get; set; }
        public string MotherSurName { get; set; }
        public string Nationality { get; set; }
        public string Domicile { get; set; }
        public string Occupation { get; set; }
        public string FOccupation { get; set; }
        public string GodFather { get; set; }
        public string GodMother { get; set; }
        public string PlaceofBaptism { get; set; }
        public string Minister { get; set; }
        public string Remark1 { get; set; }
        public string BaptimalName { get; set; }
        public string GodMotherParish { get; set; }
        public string GodFatherParish { get; set; }
        public string NameOfParishPrisest { get; set; }
        public string SignOfPrisest { get; set; }
        public string DOBStr { get; set; }
        public string DOBaptismStr { get; set; }
        public string ID { get; set; }
        public string Spouse { get; set; }
        public DateTime? MarriageDate { get; set; }
        public string MarriagePlace { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public string ConfirmationPlace { get; set; }
        // agar DB column ka naam FOccupation hai
        public string MarriageDateStr { get; set; }
        public string ConfirmationDateStr { get; set; }
    }
}
