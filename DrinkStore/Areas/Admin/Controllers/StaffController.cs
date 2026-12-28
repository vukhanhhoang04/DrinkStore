using DrinkStore.Areas.Admin.Models;
using DrinkStore.Data;
using DrinkStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,ShiftManager")]
    public class StaffController(DrinkStoreDb db, UserManager<ApplicationUser> userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var staffUsers = await userManager.GetUsersInRoleAsync("Staff");
            var managerUsers = await userManager.GetUsersInRoleAsync("ShiftManager");
            var combined = staffUsers.Concat(managerUsers)
                .GroupBy(u => u.Id)
                .Select(g => g.First())
                .OrderBy(u => u.FullName)
                .ToList();

            var profiles = await db.ShiftManagers.AsNoTracking()
                .ToDictionaryAsync(x => x.Email.ToLower());

            var rows = new List<StaffRowViewModel>();
            foreach (var u in combined)
            {
                var roles = (await userManager.GetRolesAsync(u)).ToList();
                profiles.TryGetValue((u.Email ?? "").ToLower(), out var profile);
                rows.Add(new StaffRowViewModel
                {
                    UserId = u.Id,
                    ProfileId = profile?.Id,
                    FullName = string.IsNullOrWhiteSpace(u.FullName) ? (profile?.Name ?? u.Email ?? "") : u.FullName,
                    Email = u.Email ?? "",
                    Phone = profile?.Phone ?? u.PhoneNumber ?? "",
                    EmployeeCode = profile?.EmployeeCode ?? "Chưa gán",
                    ShiftSchedule = profile?.ShiftSchedule ?? "Chưa phân ca",
                    Roles = roles,
                    IsLockedOut = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow
                });
            }

            return View(rows);
        }

        [HttpGet]
        public IActionResult Create() => View(new CreateStaffViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStaffViewModel input)
        {
            input.Email = (input.Email ?? "").Trim();
            input.FullName = (input.FullName ?? "").Trim();
            input.Phone = (input.Phone ?? "").Trim();
            input.EmployeeCode = (input.EmployeeCode ?? "").Trim();
            input.ShiftSchedule = (input.ShiftSchedule ?? "").Trim();
            var targetRole = input.Role == "ShiftManager" ? "ShiftManager" : "Staff";

            if (string.IsNullOrWhiteSpace(input.FullName))
                ModelState.AddModelError(nameof(input.FullName), "Vui lòng nhập họ tên nhân viên.");
            if (string.IsNullOrWhiteSpace(input.Email))
                ModelState.AddModelError(nameof(input.Email), "Vui lòng nhập email đăng nhập.");
            if (string.IsNullOrWhiteSpace(input.Password))
                ModelState.AddModelError(nameof(input.Password), "Vui lòng nhập mật khẩu.");

            if (!ModelState.IsValid) return View(input);

            var user = new ApplicationUser
            {
                UserName = input.Email,
                Email = input.Email,
                EmailConfirmed = true,
                FullName = input.FullName,
                PhoneNumber = input.Phone
            };

            var createResult = await userManager.CreateAsync(user, input.Password);
            if (!createResult.Succeeded)
            {
                foreach (var err in createResult.Errors)
                    ModelState.AddModelError("", err.Description);
                return View(input);
            }

            await userManager.AddToRoleAsync(user, targetRole);

            var existingProfile = await db.ShiftManagers.FirstOrDefaultAsync(x => x.Email == input.Email);
            if (existingProfile == null)
            {
                db.ShiftManagers.Add(new ShiftManager
                {
                    Name = input.FullName,
                    Email = input.Email,
                    Phone = input.Phone,
                    EmployeeCode = string.IsNullOrWhiteSpace(input.EmployeeCode) ? $"NV{DateTime.UtcNow:HHmmss}" : input.EmployeeCode,
                    ShiftSchedule = string.IsNullOrWhiteSpace(input.ShiftSchedule) ? "Ca linh hoạt" : input.ShiftSchedule
                });
                await db.SaveChangesAsync();
            }

            TempData["Success"] = $"Đã thêm nhân viên {input.FullName} ({targetRole}).";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var profile = await db.ShiftManagers.AsNoTracking().FirstOrDefaultAsync(x => x.Email == user.Email);
            var roles = await userManager.GetRolesAsync(user);

            var vm = new EditStaffViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                Phone = profile?.Phone ?? user.PhoneNumber ?? "",
                EmployeeCode = profile?.EmployeeCode ?? "",
                ShiftSchedule = profile?.ShiftSchedule ?? "",
                Role = roles.Contains("ShiftManager") ? "ShiftManager" : "Staff"
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditStaffViewModel input)
        {
            var user = await userManager.FindByIdAsync(input.UserId);
            if (user == null) return NotFound();

            user.FullName = (input.FullName ?? "").Trim();
            user.PhoneNumber = (input.Phone ?? "").Trim();
            await userManager.UpdateAsync(user);

            var targetRole = input.Role == "ShiftManager" ? "ShiftManager" : "Staff";
            var otherRole = targetRole == "ShiftManager" ? "Staff" : "ShiftManager";
            if (!await userManager.IsInRoleAsync(user, targetRole))
                await userManager.AddToRoleAsync(user, targetRole);
            if (await userManager.IsInRoleAsync(user, otherRole))
                await userManager.RemoveFromRoleAsync(user, otherRole);

            var profile = await db.ShiftManagers.FirstOrDefaultAsync(x => x.Email == user.Email);
            if (profile == null)
            {
                db.ShiftManagers.Add(new ShiftManager
                {
                    Name = user.FullName,
                    Email = user.Email ?? "",
                    Phone = user.PhoneNumber ?? "",
                    EmployeeCode = (input.EmployeeCode ?? "").Trim(),
                    ShiftSchedule = (input.ShiftSchedule ?? "").Trim()
                });
            }
            else
            {
                profile.Name = user.FullName;
                profile.Phone = user.PhoneNumber ?? "";
                profile.EmployeeCode = (input.EmployeeCode ?? "").Trim();
                profile.ShiftSchedule = (input.ShiftSchedule ?? "").Trim();
            }
            await db.SaveChangesAsync();

            TempData["Success"] = "Đã cập nhật thông tin nhân viên.";
            return RedirectToAction(nameof(Index));
        }
    }
}
