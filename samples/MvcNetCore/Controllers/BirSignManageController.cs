using MapIdeaHub.BirSign.SharedKernel.Dtos;
using MapIdeaHub.BirSign.SharedKernel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MvcNetCore.Controllers
{
    public class BirSignManageController(
        IdsService idsService,
        RoleManager<IdentityRole> roleManager) : Controller
    {
        private readonly IdsService _idsService = idsService;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;

        public async Task<ActionResult> SendRoles()
        {
            var roles = await _roleManager.Roles
                .AsNoTracking()
                .Select(x => new RoleInfo
                {
                    Name = x.Name,
                    SourcePrimaryKey = x.Id,
                })
                .ToListAsync();

            foreach (var role in roles)
            {
                switch (role.Name)
                {
                    case "Admin":
                        role.IsPublicForAll = false;
                        role.IsPublicForOrganUsers = false;
                        role.Description = "دسترسی ادمین برای مدیریت کامل سیستم";
                        break;
                    case "User":
                        role.IsPublicForAll = false;
                        role.IsPublicForOrganUsers = false;
                        role.Description = "دسترسی برای کاربران عادی سامانه";
                        break;
                    default:
                        throw new NotImplementedException($"The role of '{role.Name}' is not defined in the system.");
                }
            }

            var claims = new List<ClaimInfo>
            {
                new()
                {
                    ClaimType = "AllowedLocations",
                    Description = "سالن‌های مجاز دسترسی",
                    ValueType = ClaimValueType.PredefinedList,
                    PredefinedValues = ["salon1", "salon2"],
                    DependentRoles = ["User"]
                },
                new()
                {
                    ClaimType = "IsVIPChecker",
                    Description = "آیا کاربر ارشد بررسی بلیط است؟",
                    ValueType = ClaimValueType.Boolean,
                }
            };

            var result = await _idsService.SendRolesAsync(new RoleRequest { Roles = roles, Claims = claims });
            return Json(result);
        }

        // Register only one new local role. Use an authenticated admin POST with antiforgery.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddRole(string id)
        {
            var role = await _roleManager.Roles.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            if (role == null)
                return NotFound();

            var result = await _idsService.AddRolesAsync(new AddSoftwareRolesRequest
            {
                Roles = new List<NewSoftwareRole>
                {
                    new NewSoftwareRole { SourcePrimaryKey = role.Id, Name = role.Name }
                }
            });
            return Json(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult> GetSoftwareRoles(int page = 1, string? search = null)
        {
            var result = await _idsService.GetSoftwareRolesAsync(page, search);
            return Json(result);
        }

        public async Task<ActionResult> SendUsers()
        {
            var userRequest = new UserRequest
            {
                NationalCode = "1234567890",
                BirthDate = "1234/56/78",
                PhoneNumber = "091234567890",
                Email = "user@example.com",
                ActiveDirectoryUser = null,
            };

            var result = await _idsService.SendUsersAsync(userRequest);
            return Json(result);
        }
    }
}