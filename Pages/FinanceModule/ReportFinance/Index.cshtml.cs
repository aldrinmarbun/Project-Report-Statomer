using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;

namespace TaxIdnProject.Pages.FinanceModule.ReportFinance
{
    public class IndexModel : PageModel
    {

        private readonly ReportContext _context;

        // API n URL
        public string GetDeliveryNoteURL { get; set; }
        public string PatchDeliveryNoteURL { get; set; }

        public string GetInvoiceURL { get; set; }
        public string PatchInvoiceURL { get; set; }

        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public void OnGet()
        {

            // Generate API and URL based on Request
            this.GetDeliveryNoteURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/deliverynotes/`";
            this.PatchDeliveryNoteURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/deliverynotes/`";
            
            this.GetInvoiceURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/invoices/`";
            this.PatchInvoiceURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/invoices/`";
        }
    }
}
