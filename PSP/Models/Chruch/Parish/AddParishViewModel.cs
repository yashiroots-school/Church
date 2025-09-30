using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.Parish
{
    public class AddParishViewModel
    {
        public int ID { get; set; }
        public string ChurchName { get; set; }
        public string Address{ get; set; }
        public string Contact{ get; set; }
        public string EmailId { get; set; }
        public string  Logo{ get; set; }
        public string CopyRight { get; set; }
        public string Status { get; set; }


    }
}
