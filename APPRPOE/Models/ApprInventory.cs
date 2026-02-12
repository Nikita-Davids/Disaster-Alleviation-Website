using System;
using System.ComponentModel.DataAnnotations;

namespace APPRPOE.Models
{
    public class ApprInventory
    {
        // Partial class representing the ApprInventory entity
        //Diplay names correctly in the views table
        //(Troeslen & Japikse, 2021)
        [Key]
        public int inventoryID { get; set; }
        [Display(Name = "Name of Good")]
        public string goodsInventory { get; set; }
        [Required]

        //date field
        [Display(Name = "Purchase date of goods")]
        [DataType(DataType.Date)] // Use DataType.Date to indicate it's a date field
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime date {  get; set; }

        [Display(Name = "Weight of goods(Kg) purchased")]
        public int kg {  get; set; }
        [Required]
        [Display(Name = "Purchased amount")]
        public int purchaseAmount { get; set; }
    }
}
