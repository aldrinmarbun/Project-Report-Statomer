using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class GenerateCOAModel : PageModel
    {
        [TempData]
        public string Warning { get; set; }

        private readonly ReportContext _context;

        // API
        public string getIdentifiedStockSuggestion { get; set; }
        public string getMaterialGroupAPI {  get; set; }


        // LIST
        public List<(string findingCode, string FindingName, string FindingUOM)> findingCodeName { get; set; }

        public GenerateCOAModel(ReportContext context)
        {
            _context = context;

        }
        public void OnGet()
        {
            this.findingCodeName = this.findingCodeName == null ? new List<(string findingCode, string FindingName, string FindingUOM)>() : this.findingCodeName;

            this.getIdentifiedStockSuggestion = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionSuggestion/`";
            this.getMaterialGroupAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupByInspection/`";


            
            foreach (tbInspectionMaster a in _context.InspectionMasterContext.AsEnumerable<tbInspectionMaster>().DistinctBy(a => a.FindingName).ToList())
            {
                findingCodeName.Add((a.FindingCode, a.FindingName,a.FindingUOM ?? "-"));

            }
        }
    }
}
