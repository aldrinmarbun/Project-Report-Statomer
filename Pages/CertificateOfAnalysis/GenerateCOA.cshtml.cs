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

        // API n URL
        public string getIdentifiedStockSuggestion { get; set; }
        public string getMaterialGroupAPI {  get; set; }
        public string getInspectionFindingsAPI { get; set; }

        public string displayCOAURL { get; set; }


        // LIST
        public List<(string findingCode, string FindingName, string FindingUOM)> findingCodeName { get; set; }
        public Dictionary<string, List<string>> SpesificationSuggestion { get; set; }

        public GenerateCOAModel(ReportContext context)
        {
            _context = context;

        }
        public void OnGet()
        {
            this.SpesificationSuggestion = this.SpesificationSuggestion == null ? new Dictionary<string, List<string>>() : this.SpesificationSuggestion;
            this.findingCodeName = this.findingCodeName == null ? new List<(string findingCode, string FindingName, string FindingUOM)>() : this.findingCodeName;

            this.getIdentifiedStockSuggestion = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionSuggestion/`";
            this.getMaterialGroupAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupByInspection/`";
            this.getInspectionFindingsAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionFindingsByInsID/`";

            this.displayCOAURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/CertificateOfAnalysis/DisplayCoa/`";


            foreach (tbInspectionMaster a in _context.InspectionMasterContext.AsEnumerable<tbInspectionMaster>().DistinctBy(a => a.FindingName).ToList())
            {
                findingCodeName.Add((a.FindingCode, a.FindingName,a.FindingUOM ?? "-"));

            }

            foreach ((string findingCode, string FindingName, string FindingUOM) f in this.findingCodeName) {
                List<string> specList = this._context.InspectionMasterContext
                                        .Where<tbInspectionMaster>(im => im.FindingName.Equals(f.FindingName))
                                        .Select(im => string.IsNullOrEmpty(im.FindingSpecification) ? "-" : im.FindingSpecification)
                                        .Distinct()
                                        .ToList();

                if (SpesificationSuggestion.ContainsKey(f.FindingName))
                {
                    SpesificationSuggestion[f.FindingName] = specList;
                }
                else { 
                    SpesificationSuggestion.Add(f.FindingName, specList);   
                }
                
            }

            
        }
    }
}
