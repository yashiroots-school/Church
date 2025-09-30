using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Marriage
{
    public class MarriageFormModel
    {
       // public string ChruchName { get; set; }
        public string ChurchName { get; set; }
        public string RegistrationNo { get; set; }
        public string PlaceOfMarriage { get; set; }
        public DateTime? DateOfMarriage { get; set; }
        public string MinisterOfMarriage { get; set; }
        public string ChurchOfMarriage { get; set; }
        public string IsReligionConversion { get; set; }
        public string BridegroomBaptismParish { get; set; }
        public string BrideBaptismParish { get; set; }
        public string BridegroomParish { get; set; }
        public string BrideParish { get; set; }
        public string BridegroomName { get; set; }
        public string BrideName { get; set; }
        public string BridegroomSurname { get; set; }
        public string BrideSurname { get; set; }
        public DateTime? BridegroomDOB { get; set; }
        public DateTime? BrideDOB { get; set; }
        public int? BridegroomAge { get; set; }
        public int? BrideAge { get; set; }
        public string BridegroomPOB { get; set; }
        public string BridePOB { get; set; }
        public string BridegroomStatus { get; set; }
        public string BrideStatus { get; set; }
        public DateTime? BridegroomDofBaptism { get; set; }
        public DateTime? BrideDofBaptism { get; set; }
        public string BridegroomCofBaptism { get; set; }
        public string BrideCofBaptism { get; set; }
        public DateTime? BridegroomDofConfirmation { get; set; }
        public DateTime? BrideCofConfirmation { get; set; }
        public string BridegroomPofConfirmation { get; set; }
        public string BridePofConfirmation { get; set; }
        public string BridegroomOccupation { get; set; }
        public string BrideOccupation { get; set; }
        public string BridegroomReAddress { get; set; }
        public string BrideReAddress { get; set; }
        public string BridegroomCountry { get; set; }
        public string BrideCountry { get; set; }
        public string BridegroomFName { get; set; }
        public string BrideFName { get; set; }
        public string BridegroomMName { get; set; }
        public string BrideMName { get; set; }
        public string AttendedCourse { get; set; }
        public string BridegroomWName { get; set; }
        public string BrideWName { get; set; }
        public string BridegroomDomicile { get; set; }
        public string BrideDomicile { get; set; }
        public int? BannLicence { get; set; }   // Id store hoga
        public string  BannLicenceName { get; set; }
        public string Impediments { get; set; }
        public string Notes { get; set; }
        public List<MarriageReport> MarriageReport { get; set; } = new List<MarriageReport>();
    }

    public class MarriageReport
    {
        public DateTime? IssueDate { get; set; }
        public string Remark { get; set; }
    }
}

