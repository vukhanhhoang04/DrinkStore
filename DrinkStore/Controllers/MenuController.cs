using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using DrinkStore.Data;
using DrinkStore.Models;
using DrinkStore.ViewModels;

namespace DrinkStore.Controllers
{
    public class MenuController : Controller
    {
        private readonly DrinkStoreDb db;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ILogger<MenuController> logger;

        public MenuController(
            DrinkStoreDb context,
            UserManager<ApplicationUser> userManager,
            ILogger<MenuController> logger)
        {
            db = context;
            this.userManager = userManager;
            this.logger = logger;
        }

        public async Task<IActionResult> Index(int? categoryId = null)
        {
            try
            {
                var categories = await db.Categories
                    .AsNoTracking()
                    .Where(x => x.Active)
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.Name)
                    .ToListAsync();

                var query = db.MenuItems
                    .AsNoTracking()
                    .Include(x => x.Category)
                    .Include(x => x.Reviews)
                    .Where(x => x.Active);

                if (categoryId.HasValue)
                {
                    query = query.Where(x => x.CategoryId == categoryId.Value);
                }

                var menuItems = await query
                    .OrderBy(x => x.Category != null ? x.Category.DisplayOrder : 999)
                    .ThenBy(x => x.Name)
                    .ToListAsync();

                ViewBag.Categories = categories;
                ViewBag.SelectedCategoryId = categoryId;

                return View(menuItems);
            }
            catch (Exception ex) when (ex is SqlException || ex.InnerException is SqlException)
            {
                logger.LogError(ex, "Cannot load the drinks menu from SQL Server.");
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                return View("Unavailable");
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return View("NotFound");
            }

            try
            {
                var item = await db.MenuItems
                    .AsNoTracking()
                    .Include(x => x.Category)
                    .Include(x => x.Reviews)
                    .SingleOrDefaultAsync(x => x.ItemId == id && x.Active);

                if (item == null)
                {
                    Response.StatusCode = StatusCodes.Status404NotFound;
                    return View("NotFound");
                }

                var sizes = await db.DrinkSizes
                    .AsNoTracking()
                    .Where(x => x.Active)
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.PriceAdjustment)
                    .ToListAsync();

                var toppings = await db.Toppings
                    .AsNoTracking()
                    .Where(x => x.Active)
                    .OrderBy(x => x.Name)
                    .ToListAsync();

                var currentUserId = userManager.GetUserId(User);
                var reviews = item.Reviews.OrderByDescending(r => r.CreatedAt).ToList();

                var vm = new MenuDetailViewModel
                {
                    Item = item,
                    Sizes = sizes,
                    Toppings = toppings,
                    Reviews = reviews,
                    MyReview = currentUserId == null
                        ? null
                        : reviews.FirstOrDefault(r => r.IdentityUserId == currentUserId)
                };

                return View(vm);
            }
            catch (Exception ex) when (ex is SqlException || ex.InnerException is SqlException)
            {
                logger.LogError(ex, "Cannot load drink {ItemId} from SQL Server.", id);
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                return View("Unavailable");
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int menuItemId, int rating, string? comment)
        {
            if (rating < 1 || rating > 5)
            {
                TempData["ReviewError"] = "Số sao đánh giá phải từ 1 đến 5.";
                return RedirectToAction(nameof(Details), new { id = menuItemId });
            }

            var itemExists = await db.MenuItems.AnyAsync(x => x.ItemId == menuItemId && x.Active);
            if (!itemExists)
                return NotFound();

            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            var cleanComment = (comment ?? "").Trim();
            if (cleanComment.Length > 1000)
                cleanComment = cleanComment[..1000];

            var existing = await db.ProductReviews
                .FirstOrDefaultAsync(x => x.MenuItemId == menuItemId && x.IdentityUserId == user.Id);

            if (existing == null)
            {
                db.ProductReviews.Add(new ProductReview
                {
                    MenuItemId = menuItemId,
                    IdentityUserId = user.Id,
                    ReviewerName = string.IsNullOrWhiteSpace(user.FullName) ? (user.Email ?? "Khách hàng") : user.FullName,
                    Rating = rating,
                    Comment = cleanComment,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else
            {
                existing.Rating = rating;
                existing.Comment = cleanComment;
                existing.ReviewerName = string.IsNullOrWhiteSpace(user.FullName) ? (user.Email ?? "Khách hàng") : user.FullName;
                existing.CreatedAt = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();
            TempData["ReviewSuccess"] = "Cảm ơn bạn đã gửi đánh giá cho đồ uống này!";
            return RedirectToAction(nameof(Details), new { id = menuItemId });
        }
    }
}
