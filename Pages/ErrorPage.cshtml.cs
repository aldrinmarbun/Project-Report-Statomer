using Microsoft.AspNetCore.Http.Extensions;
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
            HttpRequest request = HttpContext.Request;
            string _baseURL = $"{request.Scheme}://{request.Host}";
            //_baseURL = request.GetEncodedUrl();
            if (b64Str == null)
            {
                this.CustomException = new CustomException(999, "Default Error Page", "Something went wrong.");
                this.CustomException.backUrl = this.CustomException.backUrl ?? _baseURL;    
            }
            else { 
                this.CustomException = new CustomException($"{b64Str}");
                this.CustomException.backUrl = this.CustomException.backUrl ?? _baseURL;
            }

            this.Title += " - " + this.CustomException.errorCode;
        }
    }
}
