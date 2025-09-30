using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PSP.Models.Chruch.MassBooking
{
public class AddMassBooking
    {
        [Key]
        public int MassBookingID { get; set; }
        public string MassBookingName { get; set; }
        public DateTime MassBookingDate { get; set;}
        public TimeSpan MassBookingTime { get; set;}
        public int MassBookingoffer {  get; set;}   
        public int PaymentMode { get; set;} 
    }
}