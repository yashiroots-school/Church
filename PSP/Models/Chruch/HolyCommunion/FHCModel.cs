using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.HolyCommunion
{
    public  class FHC
    {
        public string ChurchName { get; set; }
        public string RegistrationNumber { get; set; }
        public string Place { get; set; }
        public DateTime DateOfFHC { get; set; }
        public string Minister { get; set; }
        public string Parish { get; set; }
        public string Church { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Dob { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string ParishBaptism { get; set; }
        public string PlaceOfBirth { get; set; }
        public string PlaceOfBaptism { get; set; }
        public DateTime DateOfBaptism { get; set; }
        public string Father { get; set; }
        public string Mother { get; set; }
        public string Notes { get; set; }
        public List<FHCReport> FHCReport { get; set; } 
    }

    public class FHCReport
    {
        public DateTime IssueDate { get; set; }
        public string Remark { get; set; }
    }
}

