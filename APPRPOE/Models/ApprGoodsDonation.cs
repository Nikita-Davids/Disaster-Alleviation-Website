using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace APPRPOE.Models
{

    // Partial class representing the ApprGoodsDonation entity
    //Diplay names correctly in the views table
    //(Troeslen & Japikse, 2021)
    public partial class ApprGoodsDonation
    {
        [Key]
        
        //property names with required fields
        public int GoodsId { get; set; }
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Full Name of Donor")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [DataType(DataType.Date)] // Use DataType.Date to indicate it's a date field
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Name of good's donated")]
        public string nameOfGoods { get; set; }
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Number of items donated")]
        public int NumberOfItems { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string Category { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Description of goods donated")]
        public string Description { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string Username { get; set; }
    }
}
