using DrinkStore.Data;
using DrinkStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ShiftManager")]
    public class CategoriesController(DrinkStoreDb db) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var items = await db.Categories.AsNoTracking()
                .Include(x => x.MenuItems)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToListAsync();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create() => View(new Category { Active = true, DisplayOrder = 10 });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Slug,Description,DisplayOrder,Active")] Category input)
        {
            input.Name = (input.Name ?? "").Trim();
            input.Slug = string.IsNullOrWhiteSpace(input.Slug)
                ? input.Name.ToLowerInvariant().Replace(" ", "-")
                : input.Slug.Trim();
            input.Description = (input.Description ?? "").Trim();

            if (string.IsNullOrWhiteSpace(input.Name))
                ModelState.AddModelError(nameof(input.Name), "Vui lòng nhập tên danh mục.");
            if (ModelState.IsValid && await db.Categories.AnyAsync(x => x.Name == input.Name))
                ModelState.AddModelError(nameof(input.Name), "Tên danh mục đã tồn tại.");
            if (!ModelState.IsValid) return View(input);

            db.Categories.Add(input);
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã thêm danh mục mới.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.CategoryId == id);
            return item is null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name,Slug,Description,DisplayOrder,Active")] Category input)
        {
            if (id != input.CategoryId) return NotFound();
            input.Name = (input.Name ?? "").Trim();
            input.Slug = (input.Slug ?? "").Trim();
            input.Description = (input.Description ?? "").Trim();

            if (string.IsNullOrWhiteSpace(input.Name))
                ModelState.AddModelError(nameof(input.Name), "Vui lòng nhập tên danh mục.");
            if (ModelState.IsValid && await db.Categories.AnyAsync(x => x.Name == input.Name && x.CategoryId != id))
                ModelState.AddModelError(nameof(input.Name), "Tên danh mục đã tồn tại.");
            if (!ModelState.IsValid) return View(input);

            var item = await db.Categories.FindAsync(id);
            if (item is null) return NotFound();

            item.Name = input.Name;
            item.Slug = input.Slug;
            item.Description = input.Description;
            item.DisplayOrder = input.DisplayOrder;
            item.Active = input.Active;

            await db.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật danh mục.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var item = await db.Categories.FindAsync(id);
            if (item is null) return NotFound();

            item.Active = !item.Active;
            await db.SaveChangesAsync();
            TempData["Success"] = item.Active ? "Đã bật hiển thị danh mục." : "Đã ẩn danh mục.";
            return RedirectToAction(nameof(Index));
        }
    }
}
