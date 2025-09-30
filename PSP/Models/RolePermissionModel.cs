using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models
{
    public class RolePermissionModel
    {
        public int ID { get; set; }
        public string Role { get; set; }
        public string NameOfTheUser { get; set; }
        public string AvailableModules { get; set; }
    }
}