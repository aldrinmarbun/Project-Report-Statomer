using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NuGet.Protocol;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewBalanceSheet
{
    public class IndexModel : PageModel
    {
        [ViewData]
        public string log { get; set; }
        private readonly ReportContext _context;
        public string Base64Str = "";
        public string Title = "";

        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public void OnGet(int month, int year, int monthEnd, string ReportType, string ReportOutput )
        {
            // if (month == monthEnd)
            // {
            //     monthEnd = 0;
            // }
            ByDSync test = new ByDSync(_context);
            if (ReportOutput == "PDF")
            {
                if (ReportType == "Detail")
                {
                    if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
                    {
                        log = test.checkBalanceSheetData_SAPReport_Interval(month, year, monthEnd);
                        if(log == "success") {
                            this.Base64Str = Convert.ToBase64String(this.GetPDFDetail_Interval(month, year, monthEnd));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
                        }

                    }
                    else if (monthEnd == 0)
                    {
                        log = test.checkBalanceSheetData_SAPReport(month, year);
                        if(log == "success")
                        {
                            this.Base64Str = Convert.ToBase64String(this.GetPDFDetail(month, year));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year;
                        }
                    }
                }
                else if (ReportType == "Summary")
                {
                    if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
                    {
                        log = test.checkBalanceSheetData_SAPReport_Interval(month, monthEnd, year);
                        if(log == "success")
                        {
                            this.Base64Str = Convert.ToBase64String(this.GetPDFSummary_Interval(month, year, monthEnd));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
                        }

                    }
                    else if (monthEnd == 0)
                    {
                        log = test.checkBalanceSheetData_SAPReport(month, year);
                        if(log == "success")
                        {
                            this.Base64Str = Convert.ToBase64String(this.GetPDFSummary(month, year));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year;
                        }


                    }
                }
            }
            else if (ReportOutput == "Excel")
            {
                if (ReportType == "Detail")
                {
                    if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
                    {
                        log = test.checkBalanceSheetData_SAPReport_Interval(month, monthEnd, year);
                        if(log == "success")
                        {
                            this.Base64Str = Convert.ToBase64String(this.GetExcDetail_Interval(month, year, monthEnd));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
                        }


                    }
                    else if (monthEnd == 0)
                    {
                        log = test.checkBalanceSheetData_SAPReport(month, year);
                        if(log == "success")
                        {
                            this.Base64Str = Convert.ToBase64String(this.GetExcDetail(month, year));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year;
                        }
                    }
                }
                else if (ReportType == "Summary")
                {
                    if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
                    {
                        log = test.checkBalanceSheetData_SAPReport_Interval(month, monthEnd, year);
                        if(log == "success")
                        {
                            this.Base64Str = Convert.ToBase64String(this.GetExcSummary_Interval(month, year, monthEnd));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
                        }


                    }
                    else if (monthEnd == 0)
                    {
                        log = test.checkBalanceSheetData_SAPReport(month, year);
                        if(log == "success")
                        {
                            this.Base64Str = Convert.ToBase64String(this.GetExcSummary(month, year));
                            this.Title = "Balance Sheet Report - " + "Month : " + month + " " + "Year : " + year;
                        }

                    }
                }
            }
        }



        // Balance Sheet Detail Interval
        public byte[] GetPDFDetail_Interval(int Month, int Year, int MonthEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Detail_Interval";
            string url = ReportURI.ReportUriDictionary["BalanceSheetDetailInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = MonthEnd;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        public byte[] GetExcDetail_Interval(int Month, int Year, int MonthEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Detail_Interval";
            string url = ReportURI.ReportUriDictionary["BalanceSheetDetailInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = MonthEnd;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        public byte[] GetPDFSummary_Interval(int Month, int Year, int MonthEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Summary_Interval_V2P";
            string url = ReportURI.ReportUriDictionary["BalanceSheetSummaryInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = MonthEnd;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Balance Sheet Summary Interval
        public byte[] GetExcSummary_Interval(int Month, int Year, int MonthEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Summary_Interval_V2P";
            string url = ReportURI.ReportUriDictionary["BalanceSheetSummaryInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = MonthEnd;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Balance Sheet Detail Monthly
        public byte[] GetPDFDetail(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Detail_Monthly";
            string url = ReportURI.ReportUriDictionary["BalanceSheetDetailMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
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
        public byte[] GetPDFSummary(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Summary_Monthly_V2P";
            string url = ReportURI.ReportUriDictionary["BalanceSheetSummaryMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }


        // Balance Sheet Summary Monthly
        public byte[] GetExcSummary(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceSheet_Summary_Monthly_V2P";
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
