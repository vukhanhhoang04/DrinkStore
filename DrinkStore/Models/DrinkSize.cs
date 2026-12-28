using System.ComponentModel.DataAnnotations;

namespace DrinkStore.Models
{
    public class DrinkSize
    {
        [Key]
        public int SizeId { get; set; }

        [Required, MaxLength(10)]
        public string Code { get; set; } = "";

        [Required, MaxLength(50)]
        public string Name { get; set; } = "";

        public decimal PriceAdjustment { get; set; }

        public decimal RecipeMultiplier { get; set; } = 1.0m;

        public int DisplayOrder { get; set; }

        public bool Active { get; set; } = true;
    }
}
