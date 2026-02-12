using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace APPRPOE.Models
{
    // Partial class representing the ApprCategory entity
    //Diplay names correctly in the views table
    //(Troeslen & Japikse, 2021)
    public partial class ApprCategory
    {
        //property name with required fields
        public int CategoriesId { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Category Names")]
        public string CategoryNames { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Username")]
        public string Username { get; set; }
    }
}
