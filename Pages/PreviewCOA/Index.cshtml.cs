using System.Text;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.ProjectModel;
using Report.Data;
using Report.Models;
using TaxIdnProject.Models;
using TaxIdnProject.SSRS;


namespace TaxIdnProject.Pages.PreviewCOA
{
    public class IndexModel : PageModel
    {
        public string Title = "COA Preview";
        public string Base64Str = "";

        //For processing the inputs
        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public IActionResult OnGet(string? b64Str)
        {
            bool isIdentifiedStockValid = true;
            bool isGradeEqual = true;
            CustomException ee = new CustomException();
            ee.errorCode = 899;
            ee.message = "Error : Preview Coa Report";
            if (b64Str == null)
            {
                ee.detail = "Null refference as parameter";
                return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
            }
            else
            {
                string identifiedStoksId = "";
                string coaNumber = "";
                string findingNames = "";


                string firstId = "";
                string secondId = "";

                try
                {

                    string b = Encoding.ASCII.GetString(Convert.FromBase64String(b64Str));
                    JObject jObj = JObject.Parse(b);
                    firstId = jObj.Value<string>("StockId") ?? default;

                    bool isFirstValid = _context.InspectionContext.Any<Inspection>(i => i.IdentifiedStockID == firstId);
                    string firstGrade = isFirstValid ? _context
                                                        .InspectionContext
                                                        .Where<Inspection>(i => i.IdentifiedStockID == firstId)
                                                        .Select(i => i.MaterialID)
                                                        .SingleOrDefault<string>()
                                                      : "None";
                    

                    coaNumber = jObj.Value<string>("COANumber") ?? default;
                    coaNumber = jObj.Value<string>("FindingsName") ?? default;


                    if (jObj.ContainsKey("optionalStockId")) {
                        bool isSecondValid = true;
                        string secondGrade = "None";
                        secondId = jObj.Value<string>("optionalStockId") ?? default;
                        isSecondValid = _context.InspectionContext.Any<Inspection>(i => i.IdentifiedStockID == secondId);
                        secondGrade = isSecondValid ? _context
                                                        .InspectionContext
                                                        .Where<Inspection>(i => i.IdentifiedStockID == secondId)
                                                        .Select(i => i.MaterialID)
                                                        .SingleOrDefault<string>()
                                                      : "None";

                        if ((isSecondValid && isFirstValid) && firstGrade.Equals(secondGrade))
                        {
                            //Tinggal cetakassign  Base64Str
                            this.Base64Str = Convert.ToBase64String(this.GetPDF_Double(firstId +';'+secondId, coaNumber, findingNames));
                            this.Title = "P";
                        }
                        // Error Handling
                        else {
                            if (!(isSecondValid && isFirstValid))
                            {
                                ee.detail = "One of Identified Stock is Not in Database";
                                return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
                            }
                            else if (!firstGrade.Equals(secondGrade))
                            {
                                ee.detail = "The IdentifiedStocks consist of two different material";
                                return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
                            }
                            else {
                                throw new Exception();
                            }
                        }
                    }
                    else
                    {
                        // If Only one key
                        //Tinggal cetakassign  Base64Str
                        this.Base64Str = Convert.ToBase64String(this.GetPDF_Single(identifiedStoksId, coaNumber, findingNames));
                        this.Title = "P";
                    }





                }
                catch (Exception e)
                    when (e is ArgumentException ||
                          e is ArgumentNullException ||
                          e is FormatException ||
                          e is DecoderFallbackException)
                {
                    ee.detail = "Invalid Parameter as Input";

                }
                catch (Exception e)
                    when (e is JsonReaderException)
                {
                    ee.detail = "Invalid Json Object, mallformed inpput";
                }
                catch (Exception e)
                {
                    ee.detail = "Unidentified error have occured";
                    return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
                }



                return null;
            }
        }

        public byte[] GetPDF_Single(string IdentifiedStocks, string coaNumber, string? FindingNames)
        {
            string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_SingleID";
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["COANumber"] = coaNumber;
            param["FindingNames"] = FindingNames;
            param["IdentifiedStockID"] = IdentifiedStocks;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
        public byte[] GetPDF_Double(string IdentifiedStocks, string coaNumber, string? FindingNames)
        {
            string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_TwoID_V3";
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["COANumber"] = coaNumber;
            param["FindingNames"] = FindingNames;
            param["IdentifiedStockID"] = IdentifiedStocks;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    }
}
