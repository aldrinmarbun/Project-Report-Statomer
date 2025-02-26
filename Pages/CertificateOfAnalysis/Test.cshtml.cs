using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Bson;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class TestModel : PageModel
    {
        public List<Report.Models.Inspection> inspectdata { get; set; }
        public List<string> materialSuggestion { get; set; }
        public string getIdentifiedStockbyMatURL { get; set; }

        private readonly ReportContext _context;

        public TestModel(ReportContext context)
        {
            _context = context;

        }
        public void OnGet() {
            this.getIdentifiedStockbyMatURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetIDbyMaterial/`";
            this.materialSuggestion = this._context.InspectionContext.Select(ii => ii.MaterialID).Distinct().OrderBy(x => x).ToList();

        }
        public JsonResult OnGetInspect(string material)
        {

            inspectdata = _context.InspectionContext.Where(a => a.Description.Contains(material)).ToList();

            return new JsonResult(inspectdata);
        }
    }
}
