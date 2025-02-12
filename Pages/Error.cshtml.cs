using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;
using TaxIdnProject.Models;
using static System.Net.WebRequestMethods;
using Report.Miscs;
using TaxIdnProject.Data;

namespace Report.Pages
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public class ErrorModel : PageModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        //public bool ShowRequestId = true;

        public string HomeUrl = "";
        private readonly ILogger<ErrorModel> _logger;

        //public string ExceptionMessage { get; set; }

        // Custom ExceptionContainer
        public CustomException? Cex { get; set; }

        public string? auth = "";

        public ErrorModel(ILogger<ErrorModel> logger)
        {
            _logger = logger;

        }

        public void OnGet()
        {

            // Get values from query parameters
            string? errorCode = Request.Query["errorCode"];

            Parameters p = new Parameters();
            this.auth = p.Credential;


            if (string.IsNullOrWhiteSpace(errorCode)) {
                this.Cex = new CustomException();

                this.Cex.errorCode = 999;
                this.Cex.message = "Error";
                this.Cex.detail = "Unidentified Error Happend";
                this.Cex.backUrl= $"{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}";

                this.Cex.requestId = null;
            }
            else
            {
                errorCode = B64Manipulation.DecodeB64URLToB64Base(errorCode);
                this.Cex= new CustomException(errorCode);
                this.Cex.backUrl = this.Cex.backUrl ?? $"{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}";
                this.Cex.backUrl = this.Cex.backUrl.Replace("//", "/").Replace(":/", "://");

                //string tempBack = this.Cex.backUrl.Replace($"{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}", "");
                //// --> [/Page/param]
                //// --> remove /Param

                //if (!string.IsNullOrWhiteSpace(tempBack)) { 
                //    tempBack = tempBack.LastIndexOf('/') == -1 
                //             ? tempBack 
                //             : tempBack.Substring(0, tempBack.LastIndexOf("/"));

                //    this.Cex.backUrl = $"{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}{tempBack}";
                //}

                
            }

            this.RequestId = this.Cex.requestId;
            this.HomeUrl = $"{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}";

            //RequestId = Request.Query["requestId"];
            //ExceptionMessage = Request.Query["exceptionMessage"];
        }
    }
}