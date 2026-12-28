using System.ComponentModel.DataAnnotations;

namespace DrinkStore.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        [MaxLength(100)]
        public string Slug { get; set; } = "";

        [MaxLength(300)]
        public string Description { get; set; } = "";

        public int DisplayOrder { get; set; }

        public bool Active { get; set; } = true;

        public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}
