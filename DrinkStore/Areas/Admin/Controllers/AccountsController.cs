using DrinkStore.Areas.Admin.Models;
using DrinkStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ShiftManager")]
    public class AccountsController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager) : Controller
    {
        public async Task<IActionResult> Index(string? search, string? role)
        {
            var users = await userManager.Users.AsNoTracking()
                .OrderBy(u => u.Email)
                .ToListAsync();

            var rows = new List<AccountRowViewModel>();
            foreach (var u in users)
            {
                var roles = (await userManager.GetRolesAsync(u)).OrderBy(r => r).ToList();
                if (!string.IsNullOrWhiteSpace(role) && !roles.Contains(role, StringComparer.OrdinalIgnoreCase))
                    continue;
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var q = search.Trim();
                    if (!(u.Email?.Contains(q, StringComparison.OrdinalIgnoreCase) == true ||
                          u.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)))
                        continue;
                }

                rows.Add(new AccountRowViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email ?? "",
                    Phone = u.PhoneNumber ?? "",
                    Roles = roles,
                    IsLockedOut = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow
                });
            }

            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewBag.AllRoles = await roleManager.Roles.AsNoTracking()
                .Select(r => r.Name!)
                .OrderBy(n => n)
                .ToListAsync();

            return View(rows);
        }

        [HttpGet]
        public async Task<IActionResult> EditRoles(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var allRoles = await roleManager.Roles.AsNoTracking()
                .Select(r => r.Name!)
                .OrderBy(n => n)
                .ToListAsync();
            var userRoles = (await userManager.GetRolesAsync(user)).ToList();

            return View(new EditAccountRolesViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                AllRoles = allRoles,
                SelectedRoles = userRoles
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRoles(string userId, string[]? selectedRoles)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var validRoles = await roleManager.Roles.AsNoTracking()
                .Select(r => r.Name!)
                .ToHashSetAsync(StringComparer.OrdinalIgnoreCase);

            var desired = (selectedRoles ?? Array.Empty<string>())
                .Where(r => validRoles.Contains(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (desired.Count == 0)
            {
                TempData["Error"] = "Mỗi tài khoản cần có ít nhất 1 vai trò.";
                return RedirectToAction(nameof(EditRoles), new { id = userId });
            }

            // Ngăn Admin tự gỡ quyền quản trị của chính mình
            var currentUserId = userManager.GetUserId(User);
            if (currentUserId == user.Id &&
                !desired.Contains("Admin", StringComparer.OrdinalIgnoreCase) &&
                !desired.Contains("ShiftManager", StringComparer.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Không thể tự gỡ quyền quản trị của chính tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(EditRoles), new { id = userId });
            }

            var currentRoles = await userManager.GetRolesAsync(user);
            var toAdd = desired.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();
            var toRemove = currentRoles.Except(desired, StringComparer.OrdinalIgnoreCase).ToList();

            if (toAdd.Count > 0) await userManager.AddToRolesAsync(user, toAdd);
            if (toRemove.Count > 0) await userManager.RemoveFromRolesAsync(user, toRemove);

            TempData["Success"] = $"Đã cập nhật phân quyền cho {user.Email}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (userManager.GetUserId(User) == user.Id)
            {
                TempData["Error"] = "Không thể tự khóa tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var isLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;
            await userManager.SetLockoutEnabledAsync(user, true);
            await userManager.SetLockoutEndDateAsync(user, isLocked ? null : DateTimeOffset.UtcNow.AddYears(10));

            TempData["Success"] = isLocked
                ? $"Đã mở khóa tài khoản {user.Email}."
                : $"Đã khóa tài khoản {user.Email}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
