using DrinkStore.Models;

namespace DrinkStore.Areas.Admin.Models
{
    public class OptionsIndexViewModel
    {
        public List<DrinkSize> Sizes { get; set; } = new();
        public List<Topping> Toppings { get; set; } = new();
    }

    public class AccountRowViewModel
    {
        public string Id { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public List<string> Roles { get; set; } = new();
        public bool IsLockedOut { get; set; }
    }

    public class EditAccountRolesViewModel
    {
        public string UserId { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public List<string> AllRoles { get; set; } = new();
        public List<string> SelectedRoles { get; set; } = new();
    }

    public class StaffRowViewModel
    {
        public string UserId { get; set; } = "";
        public int? ProfileId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string ShiftSchedule { get; set; } = "";
        public List<string> Roles { get; set; } = new();
        public bool IsLockedOut { get; set; }
    }

    public class CreateStaffViewModel
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Password { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string ShiftSchedule { get; set; } = "Ca sáng (07:00 - 15:00)";
        public string Role { get; set; } = "Staff";
    }

    public class EditStaffViewModel
    {
        public string UserId { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string ShiftSchedule { get; set; } = "";
        public string Role { get; set; } = "Staff";
    }
}
