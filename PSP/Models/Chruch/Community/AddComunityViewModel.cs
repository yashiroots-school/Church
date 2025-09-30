using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Community
{
    public class AddComunityViewModel
    {
        public int Id { get; set; }
        public string ChruchName { get; set; }
        public string CommunityName { get; set; }
        public string MemberID { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }
        public string FromYearStr { get; set; }
        public DateTime FromYear { get; set; }
        public string ToYearStr { get; set; }
        public DateTime ToYear { get; set; }
        public string Phoneno { get; set; }
        public string Mailid { get; set; }
        public string Designation { get; set; }
        
    }
}