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
using Microsoft.EntityFrameworkCore;

namespace TaxIdnProject.API
{   
    [Authorize(Roles = "Admin")]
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

        [HttpGet("get-available-roles")]
        public async Task<IActionResult> GetAvailableRoles()
        {
            List<UserRoleDto> messages = _roleManager.Roles
                    .Where(role => role.Name != "Admin" && role.Name != "User") // Exclude Admin role from the list
                    .Select(role => new UserRoleDto
                    {
                        RoleId = role.Id,
                        RoleName = role.Name
                    })
                    .ToList();
            // List of bestowable roles
            return Ok(messages);
        }

        [HttpPost("get-current-user-roles")]
        public async Task<IActionResult> GetUserRoles(UserRoleRequest request)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(request.UserId);

            if (user == null)
            {
                return NotFound("User not found");
            }
                

            List<UserRoleDto> Roles = (await _userManager.GetRolesAsync(user)).Select(roleName => new UserRoleDto
                    {
                        RoleId = _roleManager.Roles.FirstOrDefault(r => r.Name == roleName)?.Id ?? "",
                        RoleName = roleName
                    }).ToList();

            // List of bestowable roles
            return Ok(Roles);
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


        // POST DATA CHANGE
        [HttpPost("update-user-roles")]
        public async Task<IActionResult> UpdateUserRoles(UserRoleUpdateRequest request)
        {

            HashSet<string> protectedRoles = new HashSet<string> { "Admin", "User" };
            ApplicationUser user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            // Get the current roles of the user
            List<string> currentRoles = (await _userManager.GetRolesAsync(user)).ToList();

            // Get all roles in the system (optional optimization)
            List<IdentityRole> allRoles = await _roleManager.Roles.ToListAsync();

            // Convert request.RoleIds to role names
            List<string> requestedRoleNames = new List<string>();


            foreach (string roleId in request.RoleIds)
            {
                IdentityRole? role = await _roleManager.FindByIdAsync(roleId);
                if (role != null)
                    requestedRoleNames.Add(role.Name);
            }

            // 1️⃣ Add missing roles
            foreach (string roleName in requestedRoleNames)
            {
                if (!currentRoles.Contains(roleName))
                {
                    await _userManager.AddToRoleAsync(user, roleName);
                }
            }

            // 2️⃣ Remove roles that are not in the request
            foreach (string roleName in currentRoles)
            {
                if (!requestedRoleNames.Contains(roleName) && !protectedRoles.Contains(roleName)) // Prevent removing Admin role
                {
                    await _userManager.RemoveFromRoleAsync(user, roleName);
                }
            }

            return Ok( new { message = $"User roles for {user.UserName} is updated successfully"});
        }

        [Authorize]
        [HttpPost("reset-user-password")]
        public async Task<IActionResult> ResetUserPassword(UserPasswordResetRequest request)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)         {
                return NotFound(new { message = "User not found" });
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new { message = "New password and confirm password do not match" });
            }

            string resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            IdentityResult result = await _userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);


            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Password reset failed", errors = result.Errors });
            }

            return Ok(new { message = $"Password for user with ID {request.UserId} is reset successfully" });
        }


        [HttpPost("delete-user")]
        public async Task<IActionResult> DeleteUser(UserDeletionRequest request)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            // Verify admin password
            ApplicationUser adminUser = await _userManager.GetUserAsync(User);
            if (adminUser == null || !await _userManager.CheckPasswordAsync(adminUser, request.AdminPassword))
            {
                return Unauthorized(new { message = "Invalid admin password" });
            }

            // ❗ Prevent deleting yourself
            if (user.Id == adminUser.Id)
            {
                return BadRequest(new { message = "You cannot delete your own account." });
            }


            IdentityResult result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "User deletion failed", errors = result.Errors });
            }

            return Ok(new { message = $"User with ID {request.UserId} is deleted successfully" });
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

        public class UserRoleUpdateRequest
        {
            public string UserId { get; set; } = null!;

            // If not alredy present added to user, 
            // if present alread but not in list removed from user, if present and in list no change
            public List<string> RoleIds { get; set; } = new List<string>();
        }


        public class UserPasswordResetRequest
        {
            public string UserId { get; set; } = null!;
            public string NewPassword { get; set; } = null!;
            public string ConfirmPassword { get; set; } = null!;
        }


        public class UserDeletionRequest
        {
            public string UserId { get; set; } = null!;
            public string AdminPassword { get; set; } = null!;    
        }


    }
}
