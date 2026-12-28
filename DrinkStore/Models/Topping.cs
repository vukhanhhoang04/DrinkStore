using System.ComponentModel.DataAnnotations;

namespace DrinkStore.Models
{
    public class Topping
    {
        [Key]
        public int ToppingId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        public decimal Price { get; set; }

        public bool Active { get; set; } = true;
    }
}
