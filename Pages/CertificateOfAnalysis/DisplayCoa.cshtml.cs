using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.ProjectModel;
using Report.Data;
using Report.Models;
using System.Text;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;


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

                        this.FindingData.Add(new Finding() { 
                                                FindingName=finding.FindingName,
                                                FindingUOM=finding.FindingUOM,
                                                FindingValue="-",
                                                FindingSpesification=finding.FindingSpesification});
                    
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



        // From service, and singleton etc
        private readonly ReportContext _context;
        private readonly COANumberService _coaNum;

        // Constructor
        public DisplayCoaModel(ReportContext context, COANumberService coaNum)
        {
            _context = context;
            _coaNum = coaNum;

        }

        // On url http(s)://*:*/CertificateOfAnalysis/DisplayCoa
        public void OnGet([FromQuery] string? jsonObjectB64) 
        {

            // This deconstruction of JObject
            DateTime COADate ;
            JArray InspectionData;
            List<EtherealInspection> EthInspList = new List<EtherealInspection>();

            // if it null or empty
            // Error
            if (string.IsNullOrEmpty(jsonObjectB64)) {
                throw new Exception("Parameter is empty !!");
            
            }


            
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
                                    " \"testMethod\" : \"{5}\"" +
                                    "}}";


            string tempDouble = "{{\"num\" : \"{0}\"," +
                                    " \"analysisInspection\" : \"{1}\"," +
                                    " \"unit\" : \"{2}\","+
                                    " \"result\" : \"{3}\"," +
                                    " \"result2\" : \"{4}\"," +
                                    " \"specProd\" : \"{5}\"," +
                                    " \"testMethod\" : \"{6}\"" +
                                    "}}";

            bool isSingle = true;
            JArray finalResult = new JArray();

            List<string> tempContainer = new List<string>();
            COADate = jObj.GetValue<DateTime>("COADate");
            InspectionData = jObj.GetValue<JArray>("InspectionData");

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

            // FORMAT ---> IdentifiedStock
            //      242D078(364) --> 242D078(364);242D078(374)
            string IdentfiedPacked = isSingle
                    ? $"{insp1.IdentifiedStockID}({insp1.InspectionID})"
                    : $"{insp1.IdentifiedStockID}({insp1.InspectionID});"
                    + $"{insp2.IdentifiedStockID}({insp2.InspectionID})";

            // materialIdentity
            // (STM-65S)S65S-WVN[1234];(STM-65S)S65S-JMB[8746]
            string materialPacked =isSingle
                    ? $"({insp1.MaterialGroup}){insp1.MaterialID}[{insp1.InspectionID}]"
                    : $"({insp1.MaterialGroup}){insp1.MaterialID}[{insp1.InspectionID}];"
                    + $"({insp2.MaterialGroup}){insp2.MaterialID}[{insp2.InspectionID}]";



            string LotNo = isSingle
                    ? string.Format(tempSingle, "1", "Lot No", "-", insp1.IdentifiedStockID, "-", "-")
                    : string.Format(tempDouble, "1", "Lot No", "-", insp1.IdentifiedStockID, insp2.IdentifiedStockID, "-", "-");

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
                    res = string.Format(tempSingle, "3", currFinding.FindingName.Replace("\"", "\\\""),
                                        currFinding.FindingUOM, currFinding.FindingValue,
                                        currFinding.FindingSpesification, "-");

                    tempContainer.Add(res);
                }
                else { 
                    Finding currFindingIns1 = insp1.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();
                    Finding currFindingIns2 = insp2.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();

                    res = string.Format(tempDouble, "3", currFindingIns1.FindingName.Replace("\"", "\\\""),
                                        currFindingIns1.FindingUOM, currFindingIns1.FindingValue, 
                                        currFindingIns2.FindingValue,
                                        currFindingIns1.FindingSpesification, "-");
                    tempContainer.Add(res);
                }
                
            }

            tempContainer.ForEach((insString) => {
                Console.WriteLine(insString);
                finalResult.Add(JsonConvert.DeserializeObject(insString));
            });


            //Console.WriteLine(finalResult.ToString());
            //COADate

            CertificateOfAnalysisArchive a = GenerateCOA(
                isSingle: isSingle,
                rawInput: jObj,
                jsonInspectionData: finalResult,
                coaDate: COADate,
                packedIdentifiedStock: IdentfiedPacked,
                packedMaterialInfo: materialPacked);

            if (a == null)
            {
                // Not Supposed to happen
                throw new Exception("COA Generation Fault");
            }
            else {
                if (!_context.COAArchieveContext
                        .Any(ca => ca.COAnum.Equals(a.COAnum))) {
                    this.Base64Str = a.pdfData;
                    _context.COAArchieveContext.Add(a);
                    _context.SaveChanges();
                }
            }
            // 
        }


        // Need to return the same format as in DB EFCore
        // Add note too incase generation failed, SSRS unreachable etc.
        // Will return a null in PDFData and Note saying ecountered problem with SSRS
        // Error in parsing before _prvision new COA Number is irrelevant to Archive
        //      Since the rolling number is not affected
        private CertificateOfAnalysisArchive GenerateCOA(
            bool isSingle,
            string packedMaterialInfo,
            string packedIdentifiedStock,
            JObject rawInput,
            JArray jsonInspectionData, 
            DateTime coaDate) {

            /// isSingle                : noting that its a single 
            /// packedMaterialInfo      : packed materialInfo for the db
            /// packedIdentifiedStock   : packed IdentifiedStockID and InspectionID
            ///                           IdentifiedStockID(InspectionID);IdentifiedStockID(InspectionID) 
            ///                           last ; ommited on purpose
            /// rawInput                : JsonObject received from FrontEnd, un-altered for db too
            /// jsonInspectionData      : input for  SP contains JArray in 
            ///                           [{num, analysis, instpection, etc}] a Array that can be easly 
            ///                           have converted to string using ToString()
            /// coaDate                 : COA Date, input date_ for backdateing COA                          


            // For SSRS Paramter
            Dictionary<string, object> reportParameter = new Dictionary<string, object>();
            
            // Contains Info
            CertificateOfAnalysisArchive result = new CertificateOfAnalysisArchive();

            result.inspectionIdentity = packedIdentifiedStock;
            result.materialIdentity = packedMaterialInfo;
            result.COAdate = coaDate;
            result.jsonObject = rawInput.ToString();
            result.fgActive = "y";
            result.COAnum = "SSRS ERROR";

            // Here for hoisting
            string coaNum = "";

            if (jsonInspectionData == null)
            {
                throw new ArgumentNullException(nameof(jsonInspectionData));
            }
            else 
            {

                if (jsonInspectionData.Count < 2) {
                    //throw new Exception("Failure to parse, maybe remove \", \' or ecape character from input.");
                    throw new Exception("Minimum data have not reached.");
                }
                    // FOR COANUM
                    // OnlyTake Last 4 char
                DateTime _generationTimeStamp = DateTime.Now;
                int _provisionCOANumber = this._coaNum.getNewCOANumber(_generationTimeStamp);
                //int _provisionCOANumber = 21;

                string formatedCoaNumber = $"0000000000000{_provisionCOANumber.ToString()}";
                formatedCoaNumber = formatedCoaNumber.Substring(formatedCoaNumber.Length - 4);
                coaNum = $"{formatedCoaNumber}/STM/IC/{_generationTimeStamp.ToString("MMM/yyyy").ToUpper()}";



                reportParameter["IdentifiedStocks"] = packedIdentifiedStock;
                reportParameter["COADate"] = coaDate;
                reportParameter["COANum"] = coaNum;
                reportParameter["jsonInput"] = jsonInspectionData.ToString();

                
                int numberOfCOANumber = isSingle ? 1 : 2;
                byte[] pdfBytes = this.GenerateCOAPDF(numberOfCOANumber, reportParameter);
                rawInput.Add("COANumber", coaNum);
                result.generationTimestamp = _generationTimeStamp;


                // If bytes is Empty
                //  --> then Note an SSRS Error
                if (pdfBytes.Length == 0)
                {
                    result.Note = "SSRS Encountered an Error";
                    result.fgActive = "n";
                }
                else {
                    try
                    {
                        result.pdfData = Convert.ToBase64String(pdfBytes);
                        result.COAnum = coaNum;
                        result.jsonObject = rawInput.ToString();
                    }
                    catch
                    {
                        result.Note = "[x] Failed to Prepare PDF Files";
                        result.fgActive = "n";
                    }                    
                }


                return result;



                //this.COANumber = formatedCoaNumber;

            }

            //if (reportParameter.Keys.Count == 0)
            //{
            //    result.COAnum = coaNum;
            //    result.Note = "Missing Paramter, and COA Number already RolledUp";
            //    result.fgActive = "n";
            //    result.generationTimestamp = DateTime.Now;
            //    return result;
            //}
            //else {


            //   //Actual
            //    return result;
            //}
            //Here is null terminator
            return null;
        
        
        }
        //new Dictionary<string, object>()
        private byte[] GenerateCOAPDF(int coaAmount,Dictionary<string, object> param) {
            // Hardcoded Harus ada format baru
            // Dan SP baru
            string url_Single = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_SingleID_V5";
            string url_Double = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_TwoID_V6";

            string currUrl = coaAmount == 1 ? url_Single : url_Double;

            byte[] resultArray;
            Task<byte[]> a;
            
            try
            {
                if (coaAmount == 1)
                {
                    a = SSRSDownloader.GenerateSSRSReportV2(reportPath: url_Single, parameters: param);
                    a.Wait();
                    resultArray = a.Result;

                }
                else if (coaAmount == 2)
                {
                    a = SSRSDownloader.GenerateSSRSReportV2(reportPath: url_Double, parameters: param);
                    a.Wait();
                    resultArray = a.Result;
                }
                else {
                    resultArray = new byte[] { };
                }
                

            }
            catch 
            {
                // Failure state
                return new byte[] { };
            }



            return resultArray;
        }
    }
}