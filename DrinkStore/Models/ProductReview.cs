using System.ComponentModel.DataAnnotations;

namespace DrinkStore.Models
{
    public class ProductReview
    {
        [Key]
        public int ReviewId { get; set; }

        public int MenuItemId { get; set; }

        public MenuItem MenuItem { get; set; } = null!;

        [Required, MaxLength(450)]
        public string IdentityUserId { get; set; } = "";

        [Required, MaxLength(100)]
        public string ReviewerName { get; set; } = "";

        [Range(1, 5)]
        public int Rating { get; set; } = 5;

        [MaxLength(1000)]
        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
