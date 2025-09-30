using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Community
{
    public class ViewCommunityModel
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public string CommunityName { get; set; }

        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public string Designation { get; set; }

    }
}