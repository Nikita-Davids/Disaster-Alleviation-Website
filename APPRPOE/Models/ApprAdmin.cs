using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace APPRPOE.Models
{
    // Partial class representing the ApprAdmin entity
    //(Troeslen & Japikse, 2021)
    public partial class ApprAdmin
    {
       

        // Property representing the Username field with required validation
        [Required(ErrorMessage = "This field is required")]
        public string Username { get; set; }

        // Property representing the Password field with required validation
        [Required(ErrorMessage = "This field is required")]
        public string Password { get; set; }
    }
}
