using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class GenerateCOAModel : PageModel
    {
        [TempData]
        public string Warning { get; set; }

        private readonly ReportContext _context;

        // API
        public string getIdentifiedStockSuggestion { get; set; }
        public GenerateCOAModel(ReportContext context)
        {
            _context = context;

        }
        public void OnGet()
        {
            this.getIdentifiedStockSuggestion = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionSuggestion/`";
        }
    }
}
