using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TaxIdnProject.Pages.FinanceModule.ReportFinance
{
    public class ExportFinanceReportModel : PageModel
    {
        // API n URL
        public string GetInvoiceNumbersURL { get; set; }
        public string PostExportRequestURL { get; set; }
        public string PostExportReceiptRequestURL { get; set; }

        public void OnGet()
        {
            this.GetInvoiceNumbersURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/exportinvoicesid/`";
            this.PostExportRequestURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/exportfinancereport/`";
            this.PostExportReceiptRequestURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/exportfinancereportreceipt/`";

        }
    }
}
