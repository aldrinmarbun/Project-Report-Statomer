using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Report.Data;
using static TaxIdnProject.API.Admin;

namespace TaxIdnProject.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAPI : ControllerBase
    {
        // Set DB Context
        private readonly ReportContext _context;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;


        public UserAPI(ReportContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager)
        {
            this._context = context;
            this._userManager = userManager;
            this._roleManager = roleManager;
            this._signInManager = signInManager;
        }

        [Authorize]
        [HttpPost("reset-user-password")]
        public async Task<IActionResult> ResetUserPassword(UserPasswordResetRequest request)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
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
    }
}
