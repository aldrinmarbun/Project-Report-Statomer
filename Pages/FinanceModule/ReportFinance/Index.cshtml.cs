using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;

namespace TaxIdnProject.Pages.FinanceModule.ReportFinance
{
    public class IndexModel : PageModel
    {

        private readonly ReportContext _context;

        // API n URL
        public string GetDeliveryNoteURL { get; set; }
        public string getMaterialGroupAPI { get; set; }
        public string getInspectionFindingsAPI { get; set; }
        public string getMatSpecAPI { get; set; }

        public string displayCOAURL { get; set; }

        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public void OnGet()
        {

            // Generate API and URL based on Request
            this.GetDeliveryNoteURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/v2/finance/deliverynotes/`";
            //this.getMaterialGroupAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupByInspection/`";
            //this.getInspectionFindingsAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionFindingsByInsID/`";
            //this.getMatSpecAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupSpesification/`";
            //this.displayCOAURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/CertificateOfAnalysis/DisplayCOA`";
        }
    }
}
