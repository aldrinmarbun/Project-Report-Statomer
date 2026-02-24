using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Collections;
using TaxIdnProject.App_Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewRawMat
{

    public class IndexModel : PageModel
    {
        [ViewData]
        public string log { get; set; }
        private readonly ReportContext _context;
        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public string Base64Str = "";
        public string Title = "";
        public void OnGet(int month, int year, int monthEnd, int yearEnd)
        {
            ByDSync test = new ByDSync(_context);
            if ((month == monthEnd) && (year == yearEnd))
            {
                monthEnd = 0;
                yearEnd = 0;
            }

            if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
            {
                log = test.checkRawMaterialReportData_SAPReport_Interval(month, monthEnd, year, yearEnd);
                if(log == "success")
                {
                    this.Base64Str = Convert.ToBase64String(this.GetPDF_Interval(month, year, monthEnd, yearEnd));
                    this.Title = "Raw Material Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
                }
                
            }
            else if (monthEnd == 0)
            {
                log = test.checkRawMaterialReportData_SAPReport(month, year);
                if(log == "success")
                {
                    this.Base64Str = Convert.ToBase64String(this.GetPDF(month, year));
                    this.Title = "Raw Material Report - " + "Month : " + month + " " + "Year : " + year;
                }
            }
        }


        // Balance Of RawMat Interval
        public byte[] GetPDF_Interval(int Month, int Year, int MonthEnd, int YearEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfRawMat_Interval_V2";
            string url = ReportURI.ReportUriDictionary["BalanceOfRawMatInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = MonthEnd;
            param["FiscalYearStart"] = Year;
            param["FiscalYearEnd"] = YearEnd;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Balance Of RawMat Monthly
        public byte[] GetPDF(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfRawMat_Monthly_V2";
            string url = ReportURI.ReportUriDictionary["BalanceOfRawMatMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    }
}
