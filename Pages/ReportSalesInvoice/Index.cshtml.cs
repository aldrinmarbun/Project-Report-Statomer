using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Report.Data;
using System.Data;
using Report.Models;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Session;
using System.Security.Policy;
using ClosedXML.Excel;
using TaxIdnProject.SSRS;
using System.Configuration;
using TaxIdnProject.Data;
using TaxIdnProject.App_Data;

namespace Report.Pages.ReportSalesInvoice
{
    public class IndexModel : PageModel
    {
        DateOnly tanggalDari1;
        DateOnly tanggalSampai1;
        string kodeCustomer1;

        DateOnly tanggalDari2;
        DateOnly tanggalSampai2;
        string kodeCustomer2;

        DateOnly tanggalDari3;
        DateOnly tanggalSampai3;
        string kodeCustomer3;

        string GLAccString;

        DateTime? tanggalDariString;
        DateTime? tanggalSampaiString;
        string? kodeCustomerString;


        string? FilterGLAcc;

        private const string SessionGLAcc = "_GLNumber";
        private const string SessionTglDari = "_FromDate";
        private const string SessionTglSampai = "_ToDate";
        private const string SessionKdeCustomer = "_KodeCustomer";
        private const string SessionNotif = "_cntData";

        private readonly ReportContext _context;

        private readonly IConfiguration _configuration;

        public IndexModel(ReportContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IList<SalesContainer> Items { get; set; }
        public IList<IGrouping<string, SalesContainer>> GroupedItems { get; set; }

        [BindProperty]
        public IFormFile fileUploadExcel { get; set; }

        public List<string> ExcelColumns { get; set; } = new List<string>();
        public List<List<string>> ExcelRows { get; set; } = new List<List<string>>();

        public void OnPost()
        {
            if (fileUploadExcel != null)
            {
                using (var stream = fileUploadExcel.OpenReadStream())
                using (var document = SpreadsheetDocument.Open(stream, false))
                {
                    var workbookPart = document.WorkbookPart;
                    var sheet = workbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
                    var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id);

                    var rows = worksheetPart.Worksheet.GetFirstChild<SheetData>().Elements<Row>();
                    bool isHeaderRow = true;

                    foreach (Row row in rows)
                    {
                        var rowData = new List<string>();

                        foreach (Cell cell in row.Elements<Cell>())
                        {
                            var cellValue = GetCellValue(workbookPart, cell);
                            rowData.Add(cellValue);
                        }

                        if (isHeaderRow)
                        {
                            ExcelColumns.AddRange(rowData);
                            isHeaderRow = false;
                        }
                        else
                        {
                            ExcelRows.Add(rowData);
                        }
                    }
                }
            }
        }

        private string GetCellValue(WorkbookPart workbookPart, Cell cell)
        {
            string value = cell.InnerText;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return workbookPart.SharedStringTablePart.SharedStringTable
                    .Elements<SharedStringItem>().ElementAt(int.Parse(value)).InnerText;
            }
            return value;
        }

        public async Task OnGetAsync()
        {
            var items = await _context.SalesContainer.ToListAsync();

            if (HttpContext.Session.GetString(SessionTglDari) != null)
            { tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
            if (HttpContext.Session.GetString(SessionTglSampai) != null)
            { tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }
        }

        public ActionResult OnPostGenerateReport(DateTime FromDate, DateTime ToDate, string Curr)
        {

            // Ini Cuma buat Invoice kan
            string Group = "InvID";
            // Validation
            DataSyncValidator.ValidateInvoiceData(this._context, FromDate, ToDate);

            // string detailReportUrl = "/Report_Production/" + "Sales Report Detail - {0} {1}";
			// string detailOffgrade = "/Report_Production/" + "Sales Report Detail Offgrade - {0} {1}";
			
			string groupName = Group == "Cust" ? "Customer" : "Invoice";


            // get the url using REPORTURI static class  
            string _detailNormalURL = "";
            string _detailOffGradeURL = "";
            if (Curr.ToUpper() == "IDR")
            {
                _detailNormalURL = Group.ToUpper() == "CUST"
                                 ? ReportURI.ReportUriDictionary["SalesDetailCustomerIDR"]
                                 : ReportURI.ReportUriDictionary["SalesDetailInvoiceIDR"];

                _detailOffGradeURL = Group.ToUpper() == "CUST"
                                 ? ReportURI.ReportUriDictionary["SalesOffGradeCustomerIDR"]
                                 : ReportURI.ReportUriDictionary["SalesOffGradeInvoiceIDR"];

            }
            else
            { 
                _detailNormalURL = Group.ToUpper() == "CUST"
                                 ? ReportURI.ReportUriDictionary["SalesDetailCustomerUSD"]
                                 : ReportURI.ReportUriDictionary["SalesDetailInvoiceUSD"];

                _detailOffGradeURL = Group.ToUpper() == "CUST"
                                 ? ReportURI.ReportUriDictionary["SalesOffGradeCustomerUSD"]
                                 : ReportURI.ReportUriDictionary["SalesOffGradeInvoiceUSD"];

                
            }
 
            // detailReportUrl = String.Format(detailReportUrl, groupName, Curr);
			// detailOffgrade = String.Format(detailOffgrade, groupName, Curr);
			
			Dictionary<string, object> reportParam = new Dictionary<string, object>() {
                {"FromDate",FromDate},
                {"ToDate",ToDate}
            };
			
			List<byte[]> excelByteList = new List<byte[]>();
            // string connectionString = _configuration.GetConnectionString("ReportContext");
            // Task<byte[]> excelByteTask = DataProcessing.generateSalesDetailXLSV2(connectionString, FromDate, ToDate);
            // HttpContext.Session.SetString(SessionTglDari, FromDate.ToString());
            // HttpContext.Session.SetString(SessionTglSampai, ToDate.ToString());
            // excelByteTask.Wait();
            // byte[] excelBytes = excelByteTask.Result;

            // Get the normal first
			Task<byte[]> excelByteTask = SSRSDownloader.GenerateSSRSReportV2(_detailNormalURL, reportParam, exportType: "EXCELOPENXML");
            excelByteTask.Wait();
			excelByteList.Add(excelByteTask.Result);
			
            // Get the OffGrade then
			excelByteTask = SSRSDownloader.GenerateSSRSReportV2(_detailOffGradeURL, reportParam, exportType:"EXCELOPENXML");
            excelByteTask.Wait();
			excelByteList.Add(excelByteTask.Result);
			
			// Container
			byte[] finalExcel ;
			
			using (XLWorkbook workBook = new XLWorkbook()) {
				XLWorkbook reportGeneral = new XLWorkbook(new MemoryStream(excelByteList[0]));
				XLWorkbook reportOffGrade = new XLWorkbook(new MemoryStream(excelByteList[1]));
				
				foreach (IXLWorksheet sheet in reportGeneral.Worksheets)
				{
					// Copy worksheet and add it to the merged workbook
                        
					sheet.CopyTo(workBook, "Sales Report Detail");
				}
				
				foreach (IXLWorksheet sheet in reportOffGrade.Worksheets)
				{
					// Copy worksheet and add it to the merged workbook
					sheet.CopyTo(workBook, "Sales Report Details Offgrade");
				}
				
				using (MemoryStream excelByteStream = new MemoryStream())
				{
					workBook.SaveAs(excelByteStream);
					finalExcel = excelByteStream.ToArray();
				}
			}
			
			
            string fName = FromDate.Year == ToDate.Year
                         ? String.Format("SalesReportDetail {2} ({3}) -{0}_{1}.xlsx", FromDate.ToString("MMM"), ToDate.ToString("MMM yyyy"), groupName, Curr)
                         : String.Format("SalesReportDetail {2} ({3})-{0}_{1}.xlsx", FromDate.ToString("MMM yyyy"), ToDate.ToString("MMM yyyy"), groupName, Curr);
			
			
			
            return File(finalExcel, "application/vnd.ms-excel", fileDownloadName: fName);
        }

        //Temporary Function for Under Construction
        // public ActionResult OnPostGenerateReportT(DateTime FromDate, DateTime ToDate)
        // {
            // return LocalRedirect("/UnderConstruction");
        // }
    }
}
