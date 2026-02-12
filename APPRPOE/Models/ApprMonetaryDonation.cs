using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace APPRPOE.Models
{
    // Partial class representing the ApprMonetaryDonation entity
    //Diplay names correctly in the views table
    //(Troeslen & Japikse, 2021)
    public partial class ApprMonetaryDonation
    {
        [Key]
        //property names with required fields
        public int DonationId { get; set; }
        [Required(ErrorMessage = "This field is required")]
        //

        [Display(Name = "Full Name of Donor")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [DataType(DataType.Date)] // Use DataType.Date to indicate it's a date field
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Amount Donated")]
        public int Amount { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Allocation to Disaster")]
        public int totalmonetary { get; set; }
    }
}
