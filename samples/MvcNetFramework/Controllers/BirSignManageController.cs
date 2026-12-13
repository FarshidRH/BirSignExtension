using MapIdeaHub.BirSign.SharedKernel.Dtos;
using MapIdeaHub.BirSign.SharedKernel.Services;
using Microsoft.AspNet.Identity.Owin;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MvcNetFramework.Controllers
{
    public class BirSignManageController : Controller
    {
        private readonly IdsService _idsService;
        private ApplicationRoleManager _roleManager;

        public ApplicationRoleManager RoleManager
        {
            get => _roleManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationRoleManager>();
            private set => _roleManager = value;
        }

        public BirSignManageController()
        {
            _idsService = new IdsService(
                ConfigurationManager.AppSettings["BirSign:Authority"],
                ConfigurationManager.AppSettings["BirSign:ApiUri"],
                ConfigurationManager.AppSettings["BirSign:ClientId"],
                ConfigurationManager.AppSettings["BirSign:ClientSecret"]);
        }

        public BirSignManageController(
            ApplicationRoleManager roleManager) : this()
        {
            RoleManager = roleManager;
        }

        public async Task<ActionResult> SendRoles()
        {
            var roles = await RoleManager.Roles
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
                new ClaimInfo
                {
                    ClaimType = "AllowedLocations",
                    Description = "سالن‌های مجاز دسترسی",
                    ValueType = ClaimValueType.PredefinedList,
                    PredefinedValues = new List<string> {"salon1", "salon2"},
                    DependentRoles = new List<string> {"User"}
                },
                new ClaimInfo
                {
                    ClaimType = "IsVIPChecker",
                    Description = "آیا کاربر ارشد بررسی بلیط است؟",
                    ValueType = ClaimValueType.Boolean
                }
            };

            var result = await _idsService.SendRolesAsync(new RoleRequest { Roles = roles, Claims = claims });
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // Register only one new local role. Use an authenticated admin POST with antiforgery.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddRole(string id)
        {
            var role = await RoleManager.Roles.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            if (role == null)
                return HttpNotFound();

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
        public async Task<ActionResult> GetSoftwareRoles(int page = 1, string search = null)
        {
            var result = await _idsService.GetSoftwareRolesAsync(page, search);
            return Json(result, JsonRequestBehavior.AllowGet);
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
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_roleManager != null)
                {
                    _roleManager.Dispose();
                    _roleManager = null;
                }

                base.Dispose(disposing);
            }
        }
    }
}