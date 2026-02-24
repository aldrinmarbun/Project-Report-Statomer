using System.ComponentModel.DataAnnotations;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Build.Framework;
using OfficeOpenXml.Table.PivotTable;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.ReportBalanceSheet
{
    public class IndexModel : PageModel
    {
        [TempData]
        public string WarningMessage { get; set; }

        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime MonthPeriod { get; set; } //= DateOnly.FromDateTime(DateTime.Now);

        //public int Month { get; set; }
        //public int Year { get; set; }

        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateTo { get; set; } //= DateOnly.FromDateTime(DateTime.Now).AddDays(-7);
        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        public ActionResult OnPostSyncData(int month, int? Endmonth, int year)
        {
            ByDSync byDSync = new ByDSync(_context);
            string result = default;

            // Testing
            bool isValid = true;
            isValid &= (month > 0);
            isValid &= (year > 0);

            if (month != null && year != null)
            {
                var test = "Month : " + month + " Year : " + year;

                if (Endmonth == null)
                {
                    bool isLocked = _context.PeriodLockContext.Any(lck => lck.FiscalPeriod == month && lck.FiscalYear == year && lck.isLock == "y");
                    if (isValid && isLocked != true)
                    {
                        result = byDSync.getBalanceSheetData_SAPReport(month, year);
                    }
                    else if (isLocked) {
                        WarningMessage = "Period Lock | Period = " + month + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportBalanceSheet");
                    }
                    else
                    {
                        result = "Invalid Input";
                    }
                }
                else
                {
                    // Interval
                    bool validEndMonth = Endmonth >= month;
                    validEndMonth &= (Endmonth <= 12);
                    validEndMonth &= (Endmonth >= 1);
                    int startMonth = month;
                    
                    while(isValid == true && startMonth <= Endmonth)
                    {
                        bool isLocked = _context.PeriodLockContext.Any(lck => lck.FiscalPeriod == startMonth && lck.FiscalYear == year && lck.isLock == "y");
                        if (isLocked)
                        {
                            isValid = false;
                        }
                        else
                        {
                            startMonth++;
                        }
                    }

                    if (validEndMonth && isValid)
                    {
                        result = byDSync.getBalanceSheetData_SAPReport_Interval(month, (int)Endmonth, year);
                    }
                    else
                    {
                        WarningMessage = "Period Lock | Period = " + startMonth + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportBalanceSheet");
                    }
                }
            }
            //Task a = byDSync.getPNLData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo),coa);
            WarningMessage = "Loading Complete! | " + result;
            return LocalRedirect("/AccountingModule/ReportBalanceSheet");
        }

        public ActionResult OnPostGetExcel(int month, int Endmonth, int year, string reportType)
        {

            byte[] excelByteTask = null;
            ByDSync test = new ByDSync(_context);

            if (reportType == "detail")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0))
                {
                    WarningMessage = test.checkBalanceSheetData_SAPReport_Interval(month, Endmonth, year);
                    if(WarningMessage == "success")
                    {
                        excelByteTask = this.GetExcDetail_Interval(month, year, Endmonth);
                    }
                    
                }
                else if (Endmonth == 0)
                {
                    WarningMessage = test.checkBalanceSheetData_SAPReport(month, year);
                    if(WarningMessage == "success")
                    {
                        excelByteTask = this.GetExcDetail(month, year);
                    }
                    
                }
            }
            else if (reportType == "summary")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0))
                {
                    WarningMessage = test.checkBalanceSheetData_SAPReport_Interval(month, Endmonth, year);
                    if(WarningMessage == "success")
                    {
                        excelByteTask = this.GetExcSummary_Interval(month, year, Endmonth);
                    }
                    
                }
                else if (Endmonth == 0)
                {
                    WarningMessage = test.checkBalanceSheetData_SAPReport(month, year);
                    if(WarningMessage == "success")
                    {
                        excelByteTask = this.GetExcSummary(month, year);
                    }

                }
            }

            if (WarningMessage == "success")
            {
                string fName = Endmonth != null
                         ? String.Format("Balance Sheets For Period {0} Until {1} Year {2}.xlsx",month,Endmonth,year)
                         : String.Format("Balance Sheets For Period {0} Year {1}.xlsx", month, year);

                return File(excelByteTask, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileDownloadName: fName);
            }
            else
            {
                return LocalRedirect("~/AccountingModule/ReportBalanceSheet");
            }
        }


        // Balance Sheet Detail INTERVAL
        public byte[] GetExcDetail_Interval(int Month, int Year, int? Endmonth)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Detail_Interval";
            string url = ReportURI.ReportUriDictionary["BalanceSheetDetailInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = Endmonth;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Balance Sheet Summary INTERVAL
        public byte[] GetExcSummary_Interval(int Month, int Year, int? Endmonth)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Summary_Interval";
            string url = ReportURI.ReportUriDictionary["BalanceSheetSummaryInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = Endmonth;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Balance Sheet Detail Monthly
        public byte[] GetExcDetail(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Detail_Monthly";
            string url = ReportURI.ReportUriDictionary["BalanceSheetDetailMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    
        // Balance Sheet Summary Monthly
        public byte[] GetExcSummary(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Summary_Monthly";
            string url = ReportURI.ReportUriDictionary["BalanceSheetSummaryMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    }
}
