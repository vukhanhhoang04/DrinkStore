using DrinkStore.Models;

namespace DrinkStore.ViewModels
{
    public class MenuDetailViewModel
    {
        public MenuItem Item { get; set; } = null!;

        public List<DrinkSize> Sizes { get; set; } = new();

        public List<Topping> Toppings { get; set; } = new();

        public List<ProductReview> Reviews { get; set; } = new();

        public double AverageRating => Reviews.Count == 0 ? 0 : Math.Round(Reviews.Average(r => r.Rating), 1);

        public int ReviewCount => Reviews.Count;

        public ProductReview? MyReview { get; set; }
    }
}
