// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace TaxIdnProject.Areas.Identity.Pages.Account
{
    //[AllowAnonymous] // Will need to be confirmed manually by admin, so only admin can access this page 
    [Authorize(Roles = "Admin")]    // If its admin roles so assume admin already managing the new user (TRUSTED)
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        // private readonly IEmailSender _emailSender;

        private readonly RoleManager<IdentityRole> _roleManager; // Add RoleManager

        public List<SelectListItem> RoleList { get; set; } = new();

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            // IEmailSender emailSender
            RoleManager<IdentityRole> roleManager
            )
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            // _emailSender = emailSender;
            _roleManager = roleManager;

            this.RoleList = _roleManager.Roles
                .Where(r => r.Name != "Admin")
                .Select(r => new SelectListItem
                {
                    Value = r.Name!,
                    Text = r.Name!,
                    Selected = r.Name == "User"
                }).ToList(); 
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }


            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
            [Display(Name = "Username")]
            public string Username { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            [Required]
            [Display(Name = "Role")]
            public string SelectedRole { get; set; } = "User"; // Default role is User




        }


        public async Task OnGetAsync(string returnUrl = null)
        {

            // if (User.Identity.IsAuthenticated) {
            //     // Redirect logged-in users away from Register page
            //     Response.Redirect("/Index"); // ✅ manually redirect
            //     return; // exit method
            // }

            ReturnUrl = returnUrl;
            // ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            // Do it first, can make it as attributes but not sure how to make it work with async method, so do it manually here
            // Validation to check if username or email already exist before create user
            List<string> errors = new List<string>();
            string InputUsername = Input.Username;
            string InputEmail = Input.Email;

            bool isFieldEmpty = String.IsNullOrEmpty(InputUsername) || String.IsNullOrEmpty(InputEmail);

            // Check if username or email already exist

            if (isFieldEmpty)
            {
                errors.Add("Username and Email are required.");
            }
            else
            {
                if (await _userManager.FindByNameAsync(InputUsername) != null)
                {
                    errors.Add("Username already exists.");

                }

                if (await _userManager.FindByEmailAsync(InputEmail) != null)
                {
                    errors.Add("Email already exists.");
                }


            }



            // Error Exist, return to page with error message
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return Page();
            }



            // ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                ApplicationUser user = CreateUser();


                // ✅ Set IsApproved to true
                // Since this register page is only for admin
                user.IsApproved = true;  




                await _userStore.SetUserNameAsync(user, Input.Username, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                IdentityResult result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    var userId = await _userManager.GetUserIdAsync(user);
                    
                    


                    // ✅ Add the role selected by dropdown here
                    // Consideration Admin Role cant be created by other admin,
                    // Only made by manually in database
                    string selectedRole = Input.SelectedRole ?? "User"; // Default to User if null
                    if (selectedRole != "User") // Avoid adding User role twice
                    {
                        // Might fail so make sure the role exist before add to user
                        if (!await _roleManager.RoleExistsAsync(selectedRole)) {
                            ModelState.AddModelError(string.Empty, $"The role '{selectedRole}' does not exist.");
                            return Page();
                        }
                        await _userManager.AddToRoleAsync(user, selectedRole);
                    } 

                    // ✅ Assign default role
                    await _userManager.AddToRoleAsync(user, "User");


                    
                    // var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);



                    // code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    // var callbackUrl = Url.Page(
                    //     "/Account/ConfirmEmail",
                    //     pageHandler: null,
                    //     values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                    //     protocol: Request.Scheme);

                    // await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    //     $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");



                    // Since this register page is only for admin, so we assume the new user is already managed by admin (TRUSTED)
                    // await _signInManager.SignInAsync(user, isPersistent: false);

                    return LocalRedirect("/"); // ✅ redirect to home page after registration
                    // return RedirectToPage("/Account/Login", new { area = "Identity" });
                    // return LocalRedirect(returnUrl);

                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private ApplicationUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ApplicationUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                    $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }
    }
}
