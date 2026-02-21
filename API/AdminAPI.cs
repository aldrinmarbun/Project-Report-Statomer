using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Models;
using System.Linq;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.InternalService;
using TaxIdnProject.Models;
using TaxIdnProject.SSRS;
using PdfSharp.Pdf.IO;
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.AspNetCore.Authorization;

namespace TaxIdnProject.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class Admin : ControllerBase
    {

        // Set DB Context
        private readonly ReportContext _context;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;


        public Admin(ReportContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager)
        {
            this._context = context;
            this._userManager = userManager;
            this._roleManager = roleManager;
            this._signInManager = signInManager;
        }

        [HttpGet("get-available-role")]
        public async Task<IActionResult> GetAvailableRole()
        {
            List<string> messages = _roleManager.Roles
                    .Select(r => r.Name)
                    .ToList();
            // List of bestowable roles
            return Ok(messages);
        }

        [HttpPost("get-current-user-role")]
        public async Task<IActionResult> GetUserRoles(UserRoleRequest request)
        {
            // List of bestowable roles
            return Ok("help me god");
        }

        [HttpPost("get-all-user-data")]
        public async Task<IActionResult> GetAllUserData ()
        {
            List<ApplicationUser> users = _userManager.Users.ToList();
            List<UserDataResponse> response = new List<UserDataResponse>();

            foreach (ApplicationUser user in users)
            {
                UserDataResponse userData = new UserDataResponse
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = (await _userManager.GetRolesAsync(user)).Select(roleName => new UserRoleDto
                    {
                        RoleId = _roleManager.Roles.FirstOrDefault(r => r.Name == roleName)?.Id ?? "",
                        RoleName = roleName
                    }).ToList()
                };

                response.Add(userData);
            }

            // List of bestowable roles
            return Ok(response);
        }


        // LOGIN API for TESTING PURPOSE ONLY
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            ApplicationUser user = await _userManager.FindByEmailAsync(request.Email);
            Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(
                user.UserName,
                request.Password,
                isPersistent: true,
                lockoutOnFailure: false);

            if (result.Succeeded)
                return Ok(new { message = "Login successful" });

            if (result.IsLockedOut)
                return Forbid("User account locked out");

            return Unauthorized(new { message = "Invalid Email or Password" });
        } 





        // DTO for Role Management
        public class UserRoleRequest
        {
            public string? UserId { get; set; }
        }


        public class UserDataResponse
        {
            public string UserId { get; set; } = null!;
            public string UserName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public List<UserRoleDto> Roles { get; set; } = new List<UserRoleDto>();
        }

        // Custom Used for UserDataResponse
        public class UserRoleDto
        {
            public string RoleId { get; set; } = null!;
            public string RoleName { get; set; } = null!;
        }


        public class LoginRequest
        {
            public string Email { get; set; } = null!;
            public string Password { get; set; } = null!;
        }


    }
}
