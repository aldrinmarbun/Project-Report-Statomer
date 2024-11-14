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
using TaxIdnProject.SSRS;
using System.Configuration;

namespace Report.Pages.ReportSalesDetail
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

        //public ActionResult OnPostGenerateReport(DateTime FromDate, DateTime ToDate)
        //{
        //    string connectionString = _configuration.GetConnectionString("ReportContext");
        //    Task<byte[]> excelByteTask = DataProcessing.generateSalesDetailXLSV2(connectionString, FromDate, ToDate);
        //    HttpContext.Session.SetString(SessionTglDari, FromDate.ToString());
        //    HttpContext.Session.SetString(SessionTglSampai, ToDate.ToString());
        //    excelByteTask.Wait();
        //    byte[] excelBytes = excelByteTask.Result;
        //    string fName = FromDate.Year == ToDate.Year
        //                 ? String.Format("SalesReportDetail-{0}_{1}.xlsx", FromDate.ToString("MMM"), ToDate.ToString("MMM yyyy"))
        //                 : String.Format("SalesReportDetail-{0}_{1}.xlsx", FromDate.ToString("MMM yyyy"), ToDate.ToString("MMM yyyy"));
        //    //ReportData = DataProcessing.ExtractExcelData(excelBytes);
        //    //return new FileContentResult(pdfData, "application/pdf");
        //    //return Page();
        //    return File(excelBytes, "application/vnd.ms-excel", fileDownloadName: fName);
        //}

        //Temporary Function for Under Construction
        public ActionResult OnPostGenerateReport(DateTime FromDate, DateTime ToDate)
        {
            return LocalRedirect("/UnderConstruction");
        }
    }
}
