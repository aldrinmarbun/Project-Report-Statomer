using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.ProjectModel;
using Report.Data;
using System.Text;
using TaxIdnProject.Data;


namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class DisplayCoaModel : PageModel
    {
        // Declaring Variable
        public string Title = "Report COA";
        public string Base64Str = "";
        private string? COANumber = null;


        private class EtherealInspection {


            public string IdentifiedStockID { get; set; }
            public string InspectionID { get; set; }
            public string MaterialGroup { get; set; }
            public string MaterialID { get; set; }
            public List<Finding> FindingData { get; set; }

            

            public void complementFinding(EtherealInspection other) {

                // From this to Other
                foreach (Finding finding in other.FindingData) {
                    if (!this.FindingData.Any(ff => ff.FindingName.Equals(finding.FindingName))) {
                        this.FindingData.Add(
                             other.FindingData
                                  .Where(ff => ff.FindingName.Equals(finding.FindingName))
                                  .Single()
                        );
                    
                    }

                }

                this.distinctFindings();
            
            }

            public void distinctFindings() {
                this.FindingData = this.FindingData.DistinctBy(ff => ff.FindingName).ToList();
            }


        }

        private class Finding
        {
            public string FindingName { get; set; }
            public string FindingUOM { get; set; }
            public string FindingValue { get; set; }
            
            public string FindingSpesification { get; set; }

        }
        private string b64JsonObject { get; set; }




        private readonly ReportContext _context;
        private readonly COANumberService _coaNum;

        public DisplayCoaModel(ReportContext context, COANumberService coaNum)
        {
            _context = context;
            _coaNum = coaNum;

        }
        public void OnGet([FromQuery] string? jsonObjectB64) 
        {




            // This deconstruction of JObject
            string COADate ;
            JArray InspectionData;
            int InspectionDataSize;
            List<EtherealInspection> EthInspList = new List<EtherealInspection>();

            if (!string.IsNullOrEmpty(jsonObjectB64)) {

                this.b64JsonObject = jsonObjectB64;
                string b64Str = this.b64JsonObject;

                
                // Convert B64URL to B64
                b64Str = B64Manipulation.DecodeB64URLToB64Base(b64Str);

                // Try to parse the intpu @b64Str
                string b = Encoding.ASCII.GetString(Convert.FromBase64String(b64Str));
                JObject jObj = JObject.Parse(b);


                string tempSingle = "{{\"num\" : \"{0}\"," +
                                    " \"analysisInspection\" : \"{1}\"," +
                                    " \"unit\" : \"{2}\"," +
                                    " \"result\" : \"{3}\"," +
                                    " \"specProd\" : \"{4}\"," +
                                    " \"testMethod\" : \"{5}\"," +
                    "}}";


                string tempDouble = "{{\"num\" : \"{0}\"," +
                                    " \"analysisInspection\" : \"{1}\"," +
                                    " \"unit\" : \"{2}\","+
                                    " \"result\" : \"{3}\"," +
                                    " \"result2\" : \"{4}\"," +
                                    " \"specProd\" : \"{5}\"," +
                                    " \"testMethod\" : \"{6}\"," +
                    "}}";

                bool isSingle = true;
                JArray finalResult = new JArray();

                List<string> tempContainer = new List<string>();
                COADate = jObj.GetValue<string>("COADate");
                InspectionData = jObj.GetValue<JArray>("InspectionData");
                InspectionDataSize = InspectionData.Count;

                foreach (JObject inspectionDataObject in InspectionData) {
                    EthInspList.Add(JsonConvert.DeserializeObject<EtherealInspection>(inspectionDataObject.ToString()));
                }

                if (EthInspList.Count == 2)
                {
                    EthInspList[0].distinctFindings();
                    EthInspList[1].distinctFindings();

                    EthInspList[0].complementFinding(EthInspList[1]);
                    EthInspList[1].complementFinding(EthInspList[0]);
                    isSingle = false;
                }

                else if (EthInspList.Count > 2 || EthInspList.Count < 1)
                {
                    throw new Exception("Invalid Identified Stock Input");
                }

                EthInspList = EthInspList.OrderByDescending(eInsp => eInsp.IdentifiedStockID).ToList();
                EtherealInspection insp1 = EthInspList[0];
                EtherealInspection insp2 = null;

                if (!isSingle)
                {
                    insp2 = EthInspList[1];
                }


                string LotNo = isSingle
                    ? string.Format(tempSingle, "1", "Lot No.", "-", insp1.IdentifiedStockID, "-", "-")
                    : string.Format(tempDouble, "1", "Lot No.", "-", insp1.IdentifiedStockID, insp2.IdentifiedStockID, "-", "-");

                string Grade = isSingle
                    ? string.Format(tempSingle, "2", "Grade", "-", insp1.MaterialGroup, "-", "-")
                    : string.Format(tempDouble, "2", "Grade", "-", insp1.MaterialGroup, insp2.MaterialGroup, "-", "-");

                tempContainer.Add(LotNo);
                tempContainer.Add(Grade);


                List<string> FindingString = new List<string>();
                foreach (string findingName in insp1.FindingData.Select(fd => fd.FindingName).ToList()) {
                    string res = "";
                    if (isSingle)
                    {
                        Finding currFinding = insp1.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();
                        res = string.Format(tempSingle, "3", currFinding.FindingName,
                                            currFinding.FindingUOM, currFinding.FindingValue,
                                            currFinding.FindingSpesification, "-");

                        tempContainer.Add(res);
                    }
                    else { 
                        Finding currFindingIns1 = insp1.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();
                        Finding currFindingIns2 = insp2.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();

                        res = string.Format(tempDouble, "3", currFindingIns1.FindingName,
                                            currFindingIns1.FindingUOM, currFindingIns1.FindingValue, 
                                            currFindingIns2.FindingValue,
                                            currFindingIns1.FindingSpesification, "-");
                    }
                
                }

                tempContainer.ForEach((insString) => {
                    Console.WriteLine(insString);
                    finalResult.Add(JsonConvert.DeserializeObject(insString));
                });


                //Console.WriteLine(finalResult.ToString());
                //COADate
            }


        }


        // Need to return the same format as in DB EFCore
        // Add note too incase generation failed, SSRS unreachable etc.
        // Will return a null in PDFData and Note saying ecountered problem with SSRS
        // Error in parsing before _prvision new COA Number is irrelevant to Archive
        //      Since the rolling number is not affected
        private void generateCOA(JArray jsonInspectionData, DateTime coaDate) {
            // Hardcoded Harus ada format baru
            // Dan SP baru
            string url_Single = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_SingleID_V4P";
            string url_Double = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_TwoID_V5P";

            if (jsonInspectionData == null)
            {
                throw new ArgumentNullException(nameof(jsonInspectionData));
            }
            else {

                if (jsonInspectionData.Count < 2) {
                    //throw new Exception("Failure to parse, maybe remove \", \' or ecape character from input.");
                    throw new Exception("Minimum data have not reached.");
                }
                string jsonReps = jsonInspectionData.ToString();



                // FOR COANUM
                // OnlyTake Last 4 char
                DateTime _generationTimeStamp = DateTime.Now;
                int _provisionCOANumber = this._coaNum.getNewCOANumber(_generationTimeStamp);
                string formatedCoaNumber = $"0000000000000{_provisionCOANumber.ToString()}";
                formatedCoaNumber = formatedCoaNumber.Substring(formatedCoaNumber.Length - 4);


                this.COANumber = formatedCoaNumber;

            }
        
        
        }
    }
}