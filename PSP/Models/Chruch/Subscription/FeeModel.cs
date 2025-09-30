using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSP.Models.Chruch.Subscription
{
    public class ConfigureBillAmountModel
    {

        [Required]
        [Display(Name = "Name of Church")]
        public string ChurchName { get; set; }

        [Required]
        [Display(Name = "Fee Heading")]
        public string FeeHeading { get; set; }

        [Required]
        [Display(Name = "Active")]
        public bool IsActive { get; set; }

        [Required]
        [Display(Name = "Amount")]
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid amount.")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Year")]
        public string Year { get; set; }
    }
}
