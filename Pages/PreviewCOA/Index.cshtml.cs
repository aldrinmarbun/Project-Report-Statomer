using System.Text;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.ProjectModel;
using PdfSharp.Pdf.Content.Objects;
using PdfSharp.Pdf.IO;
using Report.Data;
using Report.Models;
using TaxIdnProject.Data;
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
        private readonly COANumberService _coaNum;

        public List<Report.Models.CertificateOfAnalysis> COA { get; set; }

        public IndexModel(ReportContext context, COANumberService coaNum)
		{
			_context = context;
            _coaNum = coaNum;

        }

        private string? SwitchCode2Name(string? codeName) {

            if (codeName == null)
            {
                return null;

            }
            else if (string.IsNullOrEmpty(codeName))
            {
                return codeName;
            }
            else {
                string tempCode = "";
                while (codeName.Contains(';')) {

                    int indexMark = codeName.IndexOf(";");
                    string singleCode = codeName.Substring(0, indexMark);

                    tempCode += this._context.InspectionMasterContext.Where<tbInspectionMaster>(a => a.FindingCode == singleCode)
                                             .Single<tbInspectionMaster>().FindingName + ';';

                    codeName = codeName.Substring(indexMark + 1);
                }

                return tempCode;
            
            }


            return null;
        }

		public IActionResult OnGet(string? b64Str) {
			// @param for ssrs report
			// ~IdentifiedStock
			// ~CoaNumber
			// ~FindingNames
            
            // ~TimeStamp ---> now

			string	IdentifiedStock_Param	= "";
			string	CoaNumber_Param			= "";
			string? FindingNames_Param		= null;

            DateTime _TimeStamp = DateTime.Now;

            // Get Identified Stock
            // Inspection ID		as key
            // Identified Stock ID	as value
            Dictionary<string, string> inspectionDictionary = new Dictionary<string, string>();

			// List of IdentifiedStockIDs
			List<string> identifiedStockIDList = new List<string>();


            if (string.IsNullOrEmpty(b64Str)) {
                throw new Exception("Empty parameter for COA Preview");
            }

            // Convert B64URL to B64
            b64Str = B64Manipulation.DecodeB64URLToB64Base(b64Str);


            // Try to parse the intpu @b64Str
            string b = Encoding.ASCII.GetString(Convert.FromBase64String(b64Str));
            JObject jObj = JObject.Parse(b);

            string firstID = jObj.ContainsKey("StockId")
                            ? jObj.Value<string>("StockId") ?? ""
                            : "";

			string secondID = jObj.ContainsKey("optionalStockId") 
							? jObj.Value<string>("optionalStockId") ?? ""
							: "";

			string coaNumber = jObj.ContainsKey("COANumber")
							 ? jObj.Value<string>("COANumber") ?? ""
							 : "";

			FindingNames_Param =    this.SwitchCode2Name((jObj.Value<string>("FindingsName") ?? default));




            // "S57_1;S57_10;S57_2;S57_3;S57_4;S57_5;S57_6;S57_7;S57_8;S57_9;57_7;57_8;CA_43;CA_44;CA_45;"

            // First Error Condition
            if (string.IsNullOrWhiteSpace(coaNumber)) {

                throw new Exception("Invalid : COA Number is empty");
            }



            //IdentifiedStockID Trimming
            int index1 = firstID.IndexOf(")");
            int index2 = secondID.IndexOf(")");  
            string firstIDtrim = "";
            string firstInspectID = "";
            string? secondIDtrim = "";
            string? secondInspectID = "";

            if (index1 >= 0)
            {
                firstIDtrim = firstID.Substring(index1 + 1);
                firstInspectID = firstID.Substring(1, index1 - 1);
            }


            if (index2 >= 0)
            {
                secondIDtrim = secondID.Substring(index2 + 1);
                secondInspectID = secondID.Substring(1, index2 -1);
            }

            // Identified Stock List
            if (this._context.InspectionContext
					.Any<Inspection>(ii => ii.IdentifiedStockID == firstIDtrim) 
				&& !string.IsNullOrEmpty(firstIDtrim))
			{
				identifiedStockIDList.Add(firstID);
			}

			if (this._context.InspectionContext
					.Any<Inspection>(ii => ii.IdentifiedStockID == secondIDtrim) 
				&& !string.IsNullOrEmpty(secondIDtrim)) 
			{
				identifiedStockIDList.Add(secondID);
            }

			if (identifiedStockIDList.Count == 0)
			{
				throw new Exception("Invalid : IdentifiedStock ID is(are) invalid");
			}
			else {
				foreach (string identifiedID in identifiedStockIDList.Distinct()) {
                    int currIndex = identifiedID.IndexOf(")");
                    string currStockID = identifiedID.Substring(index1 + 1);
                    string currInspectID = identifiedID.Substring(1, currIndex - 1);
                    string fomatedInspectID = currStockID + "(" + currInspectID + ")";
                    List<string> inspectionIDList = this._context.InspectionContext
													    .Where(ii => ii.IdentifiedStockID.Equals(currStockID) && ii.InspectionID.Equals(currInspectID))
														.Select(ii => ii.InspectionID)
														.ToList<string>();
					foreach (string inspectionID in inspectionIDList) {
						inspectionDictionary.Add(inspectionID, fomatedInspectID);

                    }
				}
			}

			// Is Dictionary Empty
			if (inspectionDictionary.Count == 0)    
			{
				throw new Exception("Invalid : Identified Stock ID is not In Database");

			}

			string currInspectionID = "";
			bool isGradeValid = true;
 
            foreach (string inspectionID in inspectionDictionary.Keys.ToList<string>())
			{
				if (string.IsNullOrEmpty(currInspectionID))
				{
					currInspectionID = inspectionID;
				}
				else {
                    string item1MaterialGroup = this._context.InspectionContext.Where<Inspection>(ii => ii.InspectionID == currInspectionID)?.Single<Inspection>()?.MaterialGroup ?? "a";
                    string item2MaterialGroup = this._context.InspectionContext.Where<Inspection>(ii => ii.InspectionID == inspectionID)?.Single<Inspection>()?.MaterialGroup ?? "b";
                    isGradeValid = isGradeValid && (item2MaterialGroup.Equals(item1MaterialGroup));
					currInspectionID = inspectionID;
				}

			}

			// If grade  not valid throw error
			if (!isGradeValid) { 
				
				throw new Exception(" Identified Stocks need to have the same material group");
			
			}


            List<(string stock_Param, string coa_Param, string? Finding_Param)> parameterList = new List<(string stock_Param, string coa_Param, string? Finding_Param)>();


            List<string> identifiedStockInDict = inspectionDictionary.Values.Distinct<string>().ToList(); ;

            // OnlyTake Last 4 char
            int _generatedCOANumber = _coaNum.getNewCOANumber(_TimeStamp);
            string formatedCoaNumber = $"0000000000000{_generatedCOANumber.ToString()}";
            formatedCoaNumber = formatedCoaNumber.Substring(formatedCoaNumber.Length - 4);


            CoaNumber_Param = $"{formatedCoaNumber}/STM/IC/{_TimeStamp.ToString("MMM/yyyy").ToUpper()}";

            if (identifiedStockInDict.Count == 1 && inspectionDictionary.Count == 1)
			{
                string key_Inspection = inspectionDictionary.Keys.ToList<string>().First();
                // Simple
                //IdentifiedStock_Param += $"{inspectionDictionary[identifiedStockInDict.First<string>()]}({identifiedStockInDict.First<string>()})";
                IdentifiedStock_Param = $"{inspectionDictionary[key_Inspection]}({key_Inspection})";

                foreach (KeyValuePair<string, string> pair in inspectionDictionary) {}

				parameterList.Add((stock_Param: IdentifiedStock_Param, coa_Param: CoaNumber_Param, Finding_Param: FindingNames_Param));
			}
            else if (identifiedStockInDict.Count == 1 && inspectionDictionary.Count > 1)
            {
				List<string> tempStockContainer = new List<string>();
                // Loop through it on a custom
                foreach (KeyValuePair<string, string> pair in inspectionDictionary)
                {
                    //IdentifiedStock_Param += $"{pair.Value}({pair.Key});";
					tempStockContainer.Add($"{pair.Value}({pair.Key});");
					if (tempStockContainer.Count == 2) {
						IdentifiedStock_Param = (tempStockContainer[0] + tempStockContainer[1]).TrimEnd(';');
						parameterList.Add((stock_Param: IdentifiedStock_Param, coa_Param: CoaNumber_Param, Finding_Param: FindingNames_Param));
                        IdentifiedStock_Param = "";
						tempStockContainer = new List<string>();
					}

                }

            }
            else if (identifiedStockInDict.Count == 2 && inspectionDictionary.Count == 2) {
				// Loop through
				foreach (KeyValuePair<string, string> pair in inspectionDictionary) {
                    //IdentifiedStock_Param += $"{pair.Value}({pair.Key});";
                    IdentifiedStock_Param += $"{pair.Value};";
                }
				IdentifiedStock_Param = IdentifiedStock_Param.TrimEnd(';');
                parameterList.Add((stock_Param: IdentifiedStock_Param, coa_Param: CoaNumber_Param, Finding_Param: FindingNames_Param));

            } else {
				throw new Exception("Error, One or More Identified ID inputed consist of more than one Inspection ID");
			}


            this.Base64Str = Convert.ToBase64String(this.Get_PDFCOA_Central(parameterList));
            string PDF_File = this.Base64Str;
            DataProcessing p = new DataProcessing();
            string result = p.InsertCOA(_context, parameterList, firstInspectID, secondInspectID, firstIDtrim, secondIDtrim,PDF_File);
            this.Title = $"Certificate of Analysis - {CoaNumber_Param}";


            return null;
		}

        public byte[] Get_PDFCOA_Central(List<(string stock_Param, string coa_Param, string? Finding_Param)> input) {
            //  Task:
            //  Determines what types of report is this
            //  1, 2, or multiple 1s?

            string url_Single = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_SingleID_V4P";
            string url_Double = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_TwoID_V5P";


            if (input.Count == 0)
            {

                throw new Exception("Failure to Parse Input COA");
            }
            else if (input.Count == 1)
            {
                if (input[0].stock_Param.Contains(';'))
                {
                    // Two Coa then
                    Dictionary<string, object> param = new Dictionary<string, object>();

                    // Test param
                    param["COANumber"] = input[0].coa_Param;
                    param["FindingNames"] = input[0].Finding_Param;
                    param["IdentifiedStockID"] = input[0].stock_Param;
                    Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url_Double, param);
                    pdfBytesTask.Wait();
                    byte[] pdfBytes = pdfBytesTask.Result;

                    return pdfBytes;
                }
                else
                {
                    // One Coa Then
                    // Two Coa then
                    Dictionary<string, object> param = new Dictionary<string, object>();

                    // Test param
                    param["COANumber"] = input[0].coa_Param;
                    param["FindingNames"] = input[0].Finding_Param;
                    param["IdentifiedStockID"] = input[0].stock_Param;
                    Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url_Single, param);
                    pdfBytesTask.Wait();
                    byte[] pdfBytes = pdfBytesTask.Result;

                    return pdfBytes;
                }


            }
            else if (input.Count > 1) {
                string pgNum = $"Page {0} of {1}";
                int totalPage = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(input.Count / 2)));
                int currentPage = 1;


                List<byte[]> pdfs = new List<byte[]>();
                foreach ((string stock_Param, string coa_Param, string? Finding_Param) par_value in input) {
                    if (par_value.stock_Param.Contains(';'))
                    {
                        // Two Coa then
                        Dictionary<string, object> param = new Dictionary<string, object>();

                        // Test param
                        param["COANumber"] = par_value.coa_Param;
                        param["FindingNames"] = par_value.Finding_Param;
                        param["IdentifiedStockID"] = par_value.stock_Param;
                        param["pageNumber"] = string.Format(pgNum, currentPage, totalPage);
                        
                        Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url_Double, param);
                        pdfBytesTask.Wait();
                        byte[] pdfBytes = pdfBytesTask.Result;

                        pdfs.Add(pdfBytes);
                        //return pdfBytes;
                    }
                    else
                    {
                        // One Coa Then
                        Dictionary<string, object> param = new Dictionary<string, object>();

                        // Test param
                        param["COANumber"] = par_value.coa_Param;
                        param["FindingNames"] = par_value.Finding_Param;
                        param["IdentifiedStockID"] = par_value.stock_Param;
                        param["pageNumber"] = string.Format(pgNum, currentPage, totalPage);
                        
                        Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url_Single, param);
                        pdfBytesTask.Wait();
                        byte[] pdfBytes = pdfBytesTask.Result;
                        
                        pdfs.Add(pdfBytes);
                        
                        //return pdfBytes;
                    }

                    currentPage++;
                }

                return MergePdf(pdfs);
            }


            

            // Incase it all fails
            // Return empty byte aray
            return new byte[] { };
        }





        //      public IActionResult OnGet(string? b64Str)
        //{
        //	bool isIdentifiedStockValid = true;
        //	bool isGradeEqual = true;
        //	CustomException ee = new CustomException();
        //	ee.errorCode = 899;
        //	ee.message = "Error : Preview Coa Report";
        //	if (b64Str == null)
        //	{
        //		ee.detail = "Null refference as parameter";
        //		return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
        //	}
        //	else
        //	{
        //		string identifiedStoksId = "";
        //		string coaNumber = "";
        //		string findingNames = "";


        //		string firstId = "";
        //		string secondId = "";

        //		try
        //		{

        //			string b = Encoding.ASCII.GetString(Convert.FromBase64String(b64Str));
        //			JObject jObj = JObject.Parse(b);
        //			firstId = jObj.Value<string>("StockId") ?? default;

        //			bool isFirstValid = _context.InspectionContext.Any<Inspection>(i => i.IdentifiedStockID == firstId);
        //			string firstGrade = isFirstValid ? _context
        //												.InspectionContext
        //												.Where<Inspection>(i => i.IdentifiedStockID == firstId)
        //												.Select(i => i.MaterialID)
        //												.FirstOrDefault<string>()
        //											  : "None";


        //			coaNumber = jObj.Value<string>("COANumber") ?? default;
        //			findingNames = jObj.Value<string>("FindingsName") ?? default;
        //			char[] test = { ';' };
        //			findingNames = findingNames.TrimEnd(test);
        //			if (!jObj.ContainsKey("COANumber"))
        //			{
        //				ee.detail = "COA Number is required!";
        //				return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
        //			}

        //			if (jObj.ContainsKey("optionalStockId"))
        //			{
        //				bool isSecondValid = true;
        //				string secondGrade = "None";
        //				secondId = jObj.Value<string>("optionalStockId") ?? default;
        //				isSecondValid = _context.InspectionContext.Any<Inspection>(i => i.IdentifiedStockID == secondId);
        //				secondGrade = isSecondValid ? _context
        //												.InspectionContext
        //												.Where<Inspection>(i => i.IdentifiedStockID == secondId)
        //												.Select(i => i.MaterialID)
        //												.FirstOrDefault<string>()
        //											  : "None";

        //				if ((isSecondValid && isFirstValid) && firstGrade.Equals(secondGrade))
        //				{
        //					//Tinggal cetakassign  Base64Str
        //					this.Base64Str = Convert.ToBase64String(this.GetPDF_Double(firstId + ';' + secondId, coaNumber, findingNames));
        //					this.Title = "P";
        //				}
        //				// Error Handling
        //				else
        //				{
        //					if (!(isSecondValid && isFirstValid))
        //					{
        //						ee.detail = "One of Identified Stock is Not in Database";
        //						return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
        //					}
        //					else if (!firstGrade.Equals(secondGrade))
        //					{
        //						ee.detail = "The IdentifiedStocks consist of two different material";
        //						return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
        //					}
        //					else
        //					{
        //						throw new Exception();
        //					}
        //				}
        //			}
        //			else
        //			{
        //				// If Only one key
        //				//Tinggal cetakassign  Base64Str
        //				this.Base64Str = Convert.ToBase64String(this.GetPDF_Single(firstId, coaNumber, findingNames));
        //				this.Title = "P";
        //			}





        //		}
        //		catch (Exception e)
        //			when (e is ArgumentException ||
        //				  e is ArgumentNullException ||
        //				  e is FormatException ||
        //				  e is DecoderFallbackException)
        //		{
        //			ee.detail = "Invalid Parameter as Input";

        //		}
        //		catch (Exception e)
        //			when (e is JsonReaderException)
        //		{
        //			ee.detail = "Invalid Json Object, mallformed inpput";
        //		}
        //		catch (Exception e)
        //		{
        //			ee.detail = "Unidentified error have occured";
        //			return LocalRedirect("/ErrorPage/" + ee.getSerializedB64());
        //		}



        //		return null;
        //	}
        //}

        public static byte[] MergePdf(List<byte[]> pdfs)
        {
            List<PdfSharp.Pdf.PdfDocument> lstDocuments = new List<PdfSharp.Pdf.PdfDocument>();
            foreach (var pdf in pdfs)
            {
                lstDocuments.Add(PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Import));
            }

            using (PdfSharp.Pdf.PdfDocument outPdf = new PdfSharp.Pdf.PdfDocument())
            {
                for (int i = 1; i <= lstDocuments.Count; i++)
                {
                    foreach (PdfSharp.Pdf.PdfPage page in lstDocuments[i - 1].Pages)
                    {
                        outPdf.AddPage(page);
                    }
                }

                MemoryStream stream = new MemoryStream();
                outPdf.Save(stream, false);
                byte[] bytes = stream.ToArray();

                return bytes;
            }
        }


        // OBSELETE Function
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
