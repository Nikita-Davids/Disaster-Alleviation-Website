using System.ComponentModel.DataAnnotations;

namespace APPRPOE.Models
{
    public class ApprAllocateGoods
    {
        [Key]
        // Property representing fields in the apprAllocateGoods table in the database
        //Diplay names correctly in the views table
        [Display(Name = "Allocated Goods ID")]
        public int allocateGoodsID { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Goods allocated for a disaster")]
        public string disasters { get; set; }
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Good's allocated")]
        public string goods { get; set; }
        [Required(ErrorMessage = "This field is required")]

        [Display(Name = "Number of items allocated")]
        public int numberOfGoods { get; set; }
    }
}
