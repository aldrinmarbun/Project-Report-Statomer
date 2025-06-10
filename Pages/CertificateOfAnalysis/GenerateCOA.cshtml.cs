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
        public string getMatSpecAPI { get; set; }

        public string displayCOAURL { get; set; }
        public string postGenerateCOAPDF { get; set; }


        // LIST
        public List<(string findingCode, string FindingName, string FindingUOM)> findingCodeName { get; set; }
        public Dictionary<string, List<string>> SpesificationSuggestion { get; set; }

        public GenerateCOAModel(ReportContext context)
        {
            _context = context;

        }
        public void OnGet()
        {
            // Initiate List 
            this.SpesificationSuggestion = this.SpesificationSuggestion == null ? new Dictionary<string, List<string>>() : this.SpesificationSuggestion;
            this.findingCodeName = this.findingCodeName == null ? new List<(string findingCode, string FindingName, string FindingUOM)>() : this.findingCodeName;

            // Generate API and URL based on Request
            this.getIdentifiedStockSuggestion = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionSuggestion/`";
            this.getMaterialGroupAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupByInspection/`";
            this.getInspectionFindingsAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionFindingsByInsID/`";
            this.getMatSpecAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupSpesification/`";
            this.displayCOAURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/CertificateOfAnalysis/PreviewCOA/`";
          
            this.postGenerateCOAPDF = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/inspectiondata/v2/GenerateNewCOAReport`";

            // Implement check  for active Inspection Master
            foreach (tbInspectionMaster inspectionMaster in
                    _context.InspectionMasterContext
                             .Where(imc => imc.fgActive.ToUpper().Equals("y".ToUpper()))
                             .AsEnumerable<tbInspectionMaster>()
                             .DistinctBy(a => a.FindingName).ToList())
            {
                findingCodeName.Add(
                    (inspectionMaster.FindingCode ?? "-",
                     inspectionMaster.FindingName,
                     inspectionMaster.FindingUOM ?? "-")
                );

            }




            // Create a tuple from this.findingCodeName
            // For Select input in FrontEnd
            foreach ((string findingCode, string FindingName, string FindingUOM) f in this.findingCodeName) {
                List<string> specList = this._context.InspectionMasterContext
                                        .Where<tbInspectionMaster>(im => im.FindingName.Equals(f.FindingName))
                                        .Select(im => string.IsNullOrEmpty(im.FindingSpecification) ? "-" : im.FindingSpecification)
                                        .Distinct()
                                        .ToList();

                // 
                if (SpesificationSuggestion.ContainsKey(f.FindingName))
                {
                    SpesificationSuggestion[f.FindingName] = specList;
                }
                else { 
                    SpesificationSuggestion.Add(f.FindingName, specList);   
                }
                
            }
            // Custom Order
            Func<string, int> sortingOrder = (inp) => {
                //K - Value
                //Volatile Matter
                //Bulk Density
                //42 Mesh Pass
                //Residual VCM
                int orderValue = 99999999;

                switch (inp)
                {
                    case "K-Value":
                        orderValue = 0;
                        break;
                    case "Volatile Matter":
                        orderValue = 1;
                        break;
                    case "Bulk Density":
                        orderValue = 2;
                        break;
                    case "40 Mesh Pass":
                        orderValue = 3;
                        break;
                    case "42 Mesh Pass":
                        orderValue = 4;
                        break;
                    case "Residual VCM":
                        orderValue = 5;
                        break;
                    default:
                        break;
                }

                return orderValue;
            };
            // Actual List Sorting
            this.findingCodeName = this.findingCodeName.OrderBy(fcm => sortingOrder(fcm.FindingName)).ToList();

            // Slice the Sorted Part
            // then Concat it to the rest that have been ordered by FindingName
            this.findingCodeName = this.findingCodeName.GetRange(0, 6)
                                       .Concat(this.findingCodeName.GetRange(6, this.findingCodeName.Count - 6)
                                                                   .OrderBy(ff => ff.FindingName)).ToList();




        }
    }
}
