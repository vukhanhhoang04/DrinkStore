using DrinkStore.Areas.Admin.Models;
using DrinkStore.Data;
using DrinkStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ShiftManager")]
    public class OptionsController(DrinkStoreDb db) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var vm = new OptionsIndexViewModel
            {
                Sizes = await db.DrinkSizes.AsNoTracking()
                    .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Code).ToListAsync(),
                Toppings = await db.Toppings.AsNoTracking()
                    .OrderBy(x => x.Name).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSize(string code, string name, decimal priceAdjustment, decimal recipeMultiplier = 1.0m, int displayOrder = 10)
        {
            code = (code ?? "").Trim().ToUpperInvariant();
            name = (name ?? "").Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || recipeMultiplier <= 0)
            {
                TempData["Error"] = "Thông tin Size không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }
            if (await db.DrinkSizes.AnyAsync(x => x.Code == code))
            {
                TempData["Error"] = $"Mã Size '{code}' đã tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            db.DrinkSizes.Add(new DrinkSize
            {
                Code = code,
                Name = name,
                PriceAdjustment = priceAdjustment,
                RecipeMultiplier = recipeMultiplier,
                DisplayOrder = displayOrder,
                Active = true
            });
            await db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm Size {code}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditSize(int id)
        {
            var item = await db.DrinkSizes.AsNoTracking().FirstOrDefaultAsync(x => x.SizeId == id);
            return item is null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSize(int id, [Bind("SizeId,Code,Name,PriceAdjustment,RecipeMultiplier,DisplayOrder,Active")] DrinkSize input)
        {
            if (id != input.SizeId) return NotFound();
            input.Code = (input.Code ?? "").Trim().ToUpperInvariant();
            input.Name = (input.Name ?? "").Trim();
            if (input.RecipeMultiplier <= 0)
                ModelState.AddModelError(nameof(input.RecipeMultiplier), "Hệ số định lượng phải lớn hơn 0.");
            if (!ModelState.IsValid) return View(input);

            var item = await db.DrinkSizes.FindAsync(id);
            if (item is null) return NotFound();

            item.Code = input.Code;
            item.Name = input.Name;
            item.PriceAdjustment = input.PriceAdjustment;
            item.RecipeMultiplier = input.RecipeMultiplier;
            item.DisplayOrder = input.DisplayOrder;
            item.Active = input.Active;
            await db.SaveChangesAsync();

            TempData["Success"] = "Đã cập nhật Size.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSize(int id)
        {
            var item = await db.DrinkSizes.FindAsync(id);
            if (item is null) return NotFound();
            item.Active = !item.Active;
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã đổi trạng thái Size.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTopping(string name, decimal price)
        {
            name = (name ?? "").Trim();
            if (string.IsNullOrWhiteSpace(name) || price < 0)
            {
                TempData["Error"] = "Thông tin Topping không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }
            if (await db.Toppings.AnyAsync(x => x.Name == name))
            {
                TempData["Error"] = $"Topping '{name}' đã tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            db.Toppings.Add(new Topping { Name = name, Price = price, Active = true });
            await db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm Topping '{name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditTopping(int id)
        {
            var item = await db.Toppings.AsNoTracking().FirstOrDefaultAsync(x => x.ToppingId == id);
            return item is null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTopping(int id, [Bind("ToppingId,Name,Price,Active")] Topping input)
        {
            if (id != input.ToppingId) return NotFound();
            input.Name = (input.Name ?? "").Trim();
            if (input.Price < 0)
                ModelState.AddModelError(nameof(input.Price), "Giá topping không được âm.");
            if (!ModelState.IsValid) return View(input);

            var item = await db.Toppings.FindAsync(id);
            if (item is null) return NotFound();

            item.Name = input.Name;
            item.Price = input.Price;
            item.Active = input.Active;
            await db.SaveChangesAsync();

            TempData["Success"] = "Đã cập nhật Topping.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleTopping(int id)
        {
            var item = await db.Toppings.FindAsync(id);
            if (item is null) return NotFound();
            item.Active = !item.Active;
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã đổi trạng thái Topping.";
            return RedirectToAction(nameof(Index));
        }
    }
}
