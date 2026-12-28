using DrinkStore.Data;
using DrinkStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ShiftManager")]
    public class MenuController : Controller
    {
        private readonly DrinkStoreDb _context;

        public MenuController(DrinkStoreDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId = null)
        {
            var categories = await _context.Categories.AsNoTracking()
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name).ToListAsync();

            var query = _context.MenuItems.AsNoTracking()
                .Include(x => x.Category)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId;

            var items = await query.OrderBy(x => x.Name).ToListAsync();
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.AsNoTracking()
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name).ToListAsync();

            return View(new MenuItem { Active = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Description,BasePrice,Active,ImageUrl,CategoryId")]
            MenuItem item)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories.AsNoTracking()
                    .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name).ToListAsync();
                return View(item);
            }

            _context.MenuItems.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();

            ViewBag.Categories = await _context.Categories.AsNoTracking()
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name).ToListAsync();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ItemId,Name,Description,BasePrice,Active,ImageUrl,CategoryId")]
            MenuItem input)
        {
            if (id != input.ItemId) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories.AsNoTracking()
                    .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name).ToListAsync();
                return View(input);
            }

            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();

            item.Name = input.Name;
            item.Description = input.Description;
            item.BasePrice = input.BasePrice;
            item.Active = input.Active;
            item.ImageUrl = input.ImageUrl;
            item.CategoryId = input.CategoryId;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.MenuItems.AsNoTracking()
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.ItemId == id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();

            item.Active = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.MenuItems.AsNoTracking()
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.ItemId == id);
            return item == null ? NotFound() : View(item);
        }
    }
}
