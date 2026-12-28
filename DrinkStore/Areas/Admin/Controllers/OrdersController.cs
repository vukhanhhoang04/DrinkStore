using System.Data;
using DrinkStore.Data;
using DrinkStore.Models;
using DrinkStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ShiftManager,Staff")]
    public class OrdersController : Controller
    {
        private readonly DrinkStoreDb _context;
        public OrdersController(DrinkStoreDb context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Index(string? search, OrderStatus? status, bool inProgress = false)
        {
            var query = _context.Orders.AsNoTracking()
                .Include(x => x.Customer)
                .Include(x => x.Payments)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                if (int.TryParse(search, out var id))
                    query = query.Where(x => x.OrderId == id || x.Customer.Name.Contains(search) || x.Customer.Phone.Contains(search));
                else
                    query = query.Where(x => x.Customer.Name.Contains(search) || x.Customer.Phone.Contains(search));
            }

            if (inProgress)
            {
                query = query.Where(x =>
                    x.Status == OrderStatus.Pending ||
                    x.Status == OrderStatus.Confirmed ||
                    x.Status == OrderStatus.Preparing);
            }
            else if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewBag.InProgress = inProgress;
            ViewBag.InProgressCount = await _context.Orders.CountAsync(x =>
                x.Status == OrderStatus.Pending ||
                x.Status == OrderStatus.Confirmed ||
                x.Status == OrderStatus.Preparing);

            return View(await query.OrderByDescending(x => x.OrderDate)
                .ThenByDescending(x => x.OrderId).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders.AsNoTracking()
                .Include(x => x.Customer)
                .Include(x => x.Payments)
                .Include(x => x.OrderItems).ThenInclude(x => x.MenuItem)
                .FirstOrDefaultAsync(x => x.OrderId == id);
            return order == null ? NotFound() : View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), newStatus))
                return BadRequest("Trạng thái không hợp lệ.");

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var current = await _context.Orders.AsNoTracking()
                    .Where(x => x.OrderId == id)
                    .Select(x => (OrderStatus?)x.Status)
                    .FirstOrDefaultAsync();
                if (current == null) return NotFound();

                bool allowed = current.Value switch
                {
                    OrderStatus.Pending => newStatus == OrderStatus.Confirmed || newStatus == OrderStatus.Cancelled,
                    OrderStatus.Confirmed => newStatus == OrderStatus.Preparing || newStatus == OrderStatus.Cancelled,
                    OrderStatus.Preparing => newStatus == OrderStatus.Completed,
                    _ => false
                };
                if (!allowed)
                {
                    TempData["Error"] = "Không thể chuyển sang trạng thái này.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                var changed = await _context.Orders
                    .Where(x => x.OrderId == id && x.Status == current.Value)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, newStatus));
                if (changed != 1)
                {
                    TempData["Error"] = "Đơn hàng vừa được cập nhật. Hãy tải lại trang.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                if (current == OrderStatus.Confirmed && newStatus == OrderStatus.Preparing)
                {
                    var inventory = new InventoryService(_context);
                    var result = await inventory.DeductForOrderAsync(id);
                    if (!result.Success)
                    {
                        await transaction.RollbackAsync();
                        TempData["Error"] = result.Error;
                        return RedirectToAction(nameof(Details), new { id });
                    }
                }

                if (newStatus == OrderStatus.Completed)
                {
                    await _context.Payments
                        .Where(p => p.OrderId == id && p.Status == PaymentStatus.Pending)
                        .ExecuteUpdateAsync(s => s.SetProperty(p => p.Status, PaymentStatus.Success));
                }

                await transaction.CommitAsync();
                TempData["Success"] = "Cập nhật trạng thái đơn hàng thành công.";
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Không thể cập nhật đơn hàng hoặc kho. Vui lòng thử lại.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
