using System.ComponentModel.DataAnnotations;

namespace APPRPOE.Models
{
    public class ApprAllocateMoney
    {
        [Key]
        // Property representing fields in the ApprAllocateMoney table in the database
        //Diplay names correctly in the views table
        //(Troeslen & Japikse, 2021)

        public int allocateMoneyID { get; set; }

       
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Allocation to Disaster")]
        public string disasters { get; set; }
        [Display(Name = "Amount allocated to disaster")]

        [Required(ErrorMessage = "This field is required")]
        public int amount { get; set; }
    }
}
