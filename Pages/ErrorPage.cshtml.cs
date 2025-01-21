using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaxIdnProject.Models;

namespace TaxIdnProject.Pages
{
    public class ErrorPageModel : PageModel
    {
        public CustomException CustomException { get; set; }
        public string Title = "Error Page";
        public void OnGet(string? b64Str)
        {
            if (b64Str == null)
            {
                this.CustomException = new CustomException(999, "Default Error Page", "Something went wrong.");
            }
            else { 
                this.CustomException = new CustomException($"{b64Str}");
            }
        }
    }
}
