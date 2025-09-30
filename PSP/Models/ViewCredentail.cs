using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PSP.Models
{
    public class ViewCredentail
    {
        public int ID { get; set; }
        public string UserName { get; set; }

        public string Password { get; set; }
        public string NameOfTheMember { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }

    }
    public class Roles
    {
        public int RoleID { get; set; }
        public string RolesName { get; set; }
        public bool IsActive { get; set; }

    }
}