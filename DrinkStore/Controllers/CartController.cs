using DrinkStore.Data;
using DrinkStore.Extensions;
using DrinkStore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller
    {
        private readonly DrinkStoreDb _context;
        private const string CartKey = "Cart";

        private static readonly HashSet<string> AllowedSugarLevels = new(StringComparer.OrdinalIgnoreCase)
        {
            "0%", "30%", "50%", "70%", "100%"
        };

        private static readonly HashSet<string> AllowedIceLevels = new(StringComparer.OrdinalIgnoreCase)
        {
            "Không đá", "Ít đá", "Đá vừa", "Nhiều đá"
        };

        public CartController(DrinkStoreDb context)
        {
            _context = context;
        }

        private List<CartItemViewModel> GetCart()
        {
            var cart = HttpContext.Session.GetObject<List<CartItemViewModel>>(CartKey)
                ?? new List<CartItemViewModel>();
            foreach (var item in cart)
            {
                if (string.IsNullOrWhiteSpace(item.CartItemKey))
                {
                    item.CartItemKey = BuildKey(item.MenuItemId, item.Size, item.SugarLevel, item.IceLevel, item.ToppingIds);
                }
            }
            return cart;
        }

        private void SaveCart(List<CartItemViewModel> cart)
        {
            HttpContext.Session.SetObject(CartKey, cart);
        }

        private static string BuildKey(int menuItemId, string size, string sugar, string ice, IEnumerable<int> toppingIds)
        {
            var sortedToppings = string.Join(",", toppingIds.Distinct().OrderBy(x => x));
            return $"{menuItemId}|{size}|{sugar}|{ice}|{sortedToppings}";
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            int id,
            int quantity = 1,
            string? size = "M",
            string? sugarLevel = "100%",
            string? iceLevel = "Đá vừa",
            int[]? toppingIds = null)
        {
            if (quantity < 1 || quantity > 99)
                return BadRequest("Số lượng không hợp lệ.");

            var product = await _context.MenuItems
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ItemId == id && x.Active);

            if (product == null)
                return NotFound();

            var requestedSize = string.IsNullOrWhiteSpace(size) ? "M" : size.Trim().ToUpperInvariant();
            var sizeEntity = await _context.DrinkSizes
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Code == requestedSize && x.Active);

            var resolvedSize = sizeEntity?.Code ?? "M";
            var sizeAdj = sizeEntity?.PriceAdjustment ?? 0m;

            var resolvedSugar = !string.IsNullOrWhiteSpace(sugarLevel) && AllowedSugarLevels.Contains(sugarLevel.Trim())
                ? sugarLevel.Trim()
                : "100%";

            var resolvedIce = !string.IsNullOrWhiteSpace(iceLevel) && AllowedIceLevels.Contains(iceLevel.Trim())
                ? iceLevel.Trim()
                : "Đá vừa";

            var selectedToppingIds = (toppingIds ?? Array.Empty<int>()).Distinct().ToList();
            var toppings = selectedToppingIds.Count == 0
                ? new List<Models.Topping>()
                : await _context.Toppings
                    .AsNoTracking()
                    .Where(x => selectedToppingIds.Contains(x.ToppingId) && x.Active)
                    .OrderBy(x => x.Name)
                    .ToListAsync();

            var validToppingIds = toppings.Select(t => t.ToppingId).ToList();
            var toppingsSummary = toppings.Count == 0
                ? ""
                : string.Join(", ", toppings.Select(t => $"{t.Name} (+{t.Price:N0} ₫)"));
            var toppingsTotal = toppings.Sum(t => t.Price);

            var key = BuildKey(product.ItemId, resolvedSize, resolvedSugar, resolvedIce, validToppingIds);
            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(x => x.CartItemKey == key);

            if (existingItem != null)
            {
                if (existingItem.Quantity + quantity > 99)
                    return BadRequest("Số lượng tối đa là 99.");

                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    CartItemKey = key,
                    MenuItemId = product.ItemId,
                    Name = product.Name,
                    ImageUrl = product.ImageUrl ?? "",
                    Price = product.BasePrice,
                    Size = resolvedSize,
                    SizePriceAdjustment = sizeAdj,
                    SugarLevel = resolvedSugar,
                    IceLevel = resolvedIce,
                    ToppingIds = validToppingIds,
                    ToppingsSummary = toppingsSummary,
                    ToppingsTotal = toppingsTotal,
                    Quantity = quantity
                });
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(string? key, int? id, int quantity)
        {
            var cart = GetCart();
            var item = !string.IsNullOrWhiteSpace(key)
                ? cart.FirstOrDefault(x => x.CartItemKey == key)
                : cart.FirstOrDefault(x => x.MenuItemId == id);

            if (item == null)
                return NotFound();

            if (quantity <= 0)
            {
                cart.Remove(item);
            }
            else
            {
                if (quantity > 99)
                    return BadRequest("Số lượng tối đa là 99.");

                item.Quantity = quantity;
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(string? key, int? id)
        {
            var cart = GetCart();
            if (!string.IsNullOrWhiteSpace(key))
                cart.RemoveAll(x => x.CartItemKey == key);
            else if (id.HasValue)
                cart.RemoveAll(x => x.MenuItemId == id.Value);

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
