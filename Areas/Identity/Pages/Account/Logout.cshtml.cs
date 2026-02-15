// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace TaxIdnProject.Areas.Identity.Pages.Account
{   

    [Authorize]  // Only authenticated user can access this function
    public class LogoutModel : PageModel {
        private readonly SignInManager<ApplicationUser> _signInManager;
        // private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LoginModel> _logger;

        public LogoutModel( SignInManager<ApplicationUser> signInManager,
                         // UserManager<ApplicationUser> userManager, 
                            ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            // _userManager = userManager;
            _logger = logger;
        }


        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();  // Clear session data on logout

            // string username = User.Identity?.Name ?? "Unknown User";
            _logger.LogInformation($"User logged out.");


            if (returnUrl != null)
            {
                return LocalRedirect("~/");
            }
            else
            {
                return RedirectToPage('/');
            }
        }

    }
    
}