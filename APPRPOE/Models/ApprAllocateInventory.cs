using System.ComponentModel.DataAnnotations;

namespace APPRPOE.Models
{
    public class ApprAllocateInventory
    {
        [Key]
        // Property representing fields in the ApprAllocateInventory table in the database
        //Diplay names correctly in the views table
        //(Troeslen & Japikse, 2021)
        [Display(Name = "Allocated Inventory ID")]
        public int allocateinventoryID { get; set; }
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Inventory allocated")]
        public string goodsInventory { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Inventory alllocated to disaster")]
        public string disasters { get; set;}
        [Display(Name = "Amount allocated (Kg)")]
        public int allocateKg { get; set; }
    }
}
