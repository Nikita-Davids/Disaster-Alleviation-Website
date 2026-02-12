using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace APPRPOE.Models
{
    // Partial class representing the ApprDisaster entity
    //Diplay names correctly in the views table
    //(Troeslen & Japikse, 2021)
    public partial class ApprDisaster
    {
        //property names with required fields
        public int DisasterId { get; set; }
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Start Date of Disaster")]

        [DataType(DataType.Date)] // Use DataType.Date to indicate it's a date field
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "End Date of Disaster")]
        [DataType(DataType.Date)] // Use DataType.Date to indicate it's a date field
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Location of disaster")]
        public string Location { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Description of disaster")]
        public string Description { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Name of disaster")]
        public string nameOfDisaster { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Goods Allocated")]
        public string allocatedGoods { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Money Allocated")]
        public int allocatedMoney { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Status of disaster")]
        public string status { get; set; }


    }
}
