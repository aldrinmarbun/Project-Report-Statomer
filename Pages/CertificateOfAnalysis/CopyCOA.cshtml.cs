using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.ProjectModel;
using Report.Data;
using Report.Models;
using System.Linq;
using System.Text;
using TaxIdnProject.API;
using TaxIdnProject.Data;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class CopyCOAModel : PageModel
    {

        /// <summary>
        /// 
        /// </summary>
        /// 
        /// PRIVCLS
        /// 
        public class EtherealInspection
        {


            public string IdentifiedStockID { get; set; }
            public string InspectionID { get; set; }
            public string MaterialGroup { get; set; }
            public string MaterialID { get; set; }
            public List<Finding> FindingData { get; set; }



            public string getInspectionIdentity() {
                // 246D241(1194)
                return $"{this.IdentifiedStockID}({this.InspectionID})";
            }
            public string getMaterialIdentity()
            {
                //(STM - 65S)S65S - JMB
                return $"({this.MaterialGroup}){this.MaterialID}";
            }

            public string getFindingValue(string findingName) {

                return this.FindingData.Where<Finding>(ff => ff.FindingName.Equals(findingName)).FirstOrDefault()?.FindingValue ?? "";
            
            }
            public void complementFinding(EtherealInspection other)
            {

                // From this to Other
                foreach (Finding finding in other.FindingData)
                {
                    if (!this.FindingData.Any(ff => ff.FindingName.Equals(finding.FindingName)))
                    {

                        this.FindingData.Add(new Finding()
                        {
                            FindingName = finding.FindingName,
                            FindingUOM = finding.FindingUOM,
                            FindingValue = "-",
                            FindingSpesification = finding.FindingSpesification
                        });

                    }

                }

                this.distinctFindings();

            }

            public void distinctFindings()
            {
                this.FindingData = this.FindingData.DistinctBy(ff => ff.FindingName).ToList();
            }


        }

        public class Finding
        {
            public string FindingName { get; set; }
            public string FindingUOM { get; set; }
            public string FindingValue { get; set; }

            public string FindingSpesification { get; set; }

        }
        /// END PRIVCLS

        [ViewData]
        public string? nullInputWarning { get; set; }

        private readonly ReportContext _context;

        // API n URL
        public string getIdentifiedStockSuggestion { get; set; }
        public string getMaterialGroupAPI { get; set; }
        public string getInspectionFindingsAPI { get; set; }
        public string getMatSpecAPI { get; set; }
        public string displayCOAURL { get; set; }


        // LIST
        public List<(string findingCode, string FindingName, string FindingUOM)> findingCodeName { get; set; }
        public Dictionary<string, List<string>> SpesificationSuggestion { get; set; }

        // 
        public EtherealInspection? InspectionData { get; set; }

        public CopyCOAModel(ReportContext context)
        {
            _context = context;

        }

        public void OnGet([FromQuery] string? b64CNum)
        {

            // Declaration
            string coaNum = "";
            bool isCoaNumValid = false;
            bool isCoaFound = false;
            CertificateOfAnalysisArchive? cc = null;

            // For Parsing
            JArray InspectionData;
            List<EtherealInspection> EthInspList = new List<EtherealInspection>();

            List<tbInspectionMaster> insMasterList = _context.InspectionMasterContext
                         .Where(imc => imc.fgActive.ToUpper().Equals("y".ToUpper()))
                         .AsEnumerable<tbInspectionMaster>()
                         .DistinctBy(a => a.FindingName).ToList();

            // Initiate List 
            this.SpesificationSuggestion = this.SpesificationSuggestion == null ? new Dictionary<string, List<string>>() : this.SpesificationSuggestion;
            this.findingCodeName = this.findingCodeName == null ? new List<(string findingCode, string FindingName, string FindingUOM)>() : this.findingCodeName;

            // Generate API and URL based on Request
            this.getIdentifiedStockSuggestion = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionSuggestion/`";
            this.getMaterialGroupAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupByInspection/`";
            this.getInspectionFindingsAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionFindingsByInsID/`";
            this.getMatSpecAPI = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetMaterialGroupSpesification/`";
            this.displayCOAURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/CertificateOfAnalysis/DisplayCOA`";



            // Implement check  for active Inspection Master
            foreach (tbInspectionMaster inspectionMaster in insMasterList)
            {
                findingCodeName.Add(
                    (inspectionMaster.FindingCode ?? "-",
                     inspectionMaster.FindingName,
                     inspectionMaster.FindingUOM ?? "-")
                );

            }




            // Create a tuple from this.findingCodeName
            // For Select input in FrontEnd
            foreach ((string findingCode, string FindingName, string FindingUOM) f in this.findingCodeName)
            {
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
                else
                {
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

            if (!string.IsNullOrEmpty(b64CNum)) {
                b64CNum = B64Manipulation.DecodeB64URLToB64Base(b64CNum);
                try
                {
                    coaNum = Encoding.ASCII.GetString(Convert.FromBase64String(b64CNum));
                    isCoaNumValid = this._context.COAArchieveContext.Any(cc => cc.COAnum.Equals(coaNum));
                }
                catch 
                {
                    nullInputWarning = "Copy COA, decoding error";    
                }
            }

            if (isCoaNumValid)
            {
                
                try
                {
                    cc = this._context
                            .COAArchieveContext
                            .SingleOrDefault(cc => cc.COAnum.Equals(coaNum));
                    isCoaFound = cc != null ? true : false;
                }
                catch (InvalidOperationException ee)
                {
                    nullInputWarning = "Multiple COA Number on COA Archive";
                }
                catch { }

                if (isCoaFound)
                {
                    // Properly now
                    JObject jObj = JObject.Parse(cc.jsonObject);
                    InspectionData = jObj.GetValue<JArray>("InspectionData");

                    if (InspectionData.Count != 1)
                    {
                        nullInputWarning = "Selected COA have invalid data";
                    }
                    else {
                        foreach (JObject inspectionDataObject in InspectionData)
                        {
                            EthInspList.Add(JsonConvert.DeserializeObject<EtherealInspection>(inspectionDataObject.ToString()));
                        }

                        this.InspectionData = EthInspList.First();
                    }

                }
                else {
                    nullInputWarning = "COA not Found";
                }


            }
            else {
                nullInputWarning = "Invalid COA Number in CopyCOA";
            }


        }
    }
}
