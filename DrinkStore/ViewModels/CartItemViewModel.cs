namespace DrinkStore.ViewModels
{
    public class CartItemViewModel
    {
        public string CartItemKey { get; set; } = "";

        public int MenuItemId { get; set; }

        public string Name { get; set; } = "";

        public string ImageUrl { get; set; } = "";

        public decimal Price { get; set; }

        public string Size { get; set; } = "M";

        public decimal SizePriceAdjustment { get; set; }

        public string SugarLevel { get; set; } = "100%";

        public string IceLevel { get; set; } = "Đá vừa";

        public List<int> ToppingIds { get; set; } = new();

        public string ToppingsSummary { get; set; } = "";

        public decimal ToppingsTotal { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice => Math.Max(0, Price + SizePriceAdjustment) + ToppingsTotal;

        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
