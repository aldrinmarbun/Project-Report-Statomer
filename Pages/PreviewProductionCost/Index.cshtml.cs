using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Collections;
using TaxIdnProject.SSRS;
using System;
using System.Globalization;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using TaxIdnProject.App_Data;

namespace TaxIdnProject.Pages.PreviewProductionCost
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
        public void OnGet(int month, int year, int endmonth, string reporttype)
        {
            ByDSync test = new ByDSync(_context);
            string status;
            if (reporttype == "summary")
            {
                if (endmonth != 0 && endmonth != null)
                {
                    status = test.checkAdminExpenseData_SAPReport_Interval(month, endmonth, year);
                    if (status == "success")
                    {
                        string monthtext = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
                        string endmonthtext = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(endmonth);
                        this.Base64Str = Convert.ToBase64String(this.GetPDF_Interval(month, year, endmonth));
                        this.Title = "Report Production Cost - " + monthtext + " " + year + " - " + endmonthtext + " " + year;
                    }
                    else
                    {
                        log = status;
                    }

                }
                else
                {
                    status = test.checkAdminExpenseData_SAPReport(month, year);
                    if (status == "success")
                    {
                        string monthtext = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
                        this.Base64Str = Convert.ToBase64String(this.GetPDF(month, year));
                        this.Title = "Report Production Cost - " + monthtext + " " + year;
                    }
                    else
                    {
                        log = status;
                    }

                }
            } else if(reporttype == "detail")
            {
                if (endmonth != 0 && endmonth != null)
                {
                    status = test.checkAdminExpenseData_SAPReport_Interval(month, endmonth, year);
                    if (status == "success")
                    {
                        string monthtext = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
                        string endmonthtext = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(endmonth);
                        this.Base64Str = Convert.ToBase64String(this.GetPDF_IntervalDetail(month, year, endmonth));
                        this.Title = "Report Production Cost - " + monthtext + " " + year + " - " + endmonthtext + " " + year;
                    }
                    else
                    {
                        log = status;
                    }
                }
                else
                {
                    status = test.checkAdminExpenseData_SAPReport(month, year);
                    if (status == "success")
                    {
                        string monthtext = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
                        this.Base64Str = Convert.ToBase64String(this.GetPDFDetail(month, year));
                        this.Title = "Report Production Cost - " + monthtext + " " + year;
                    }
                    else
                    {
                        log = status;
                    }

                }
            }
        }

        // Administration Summary Monthly
        public byte[] GetPDF(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly";
            string url = ReportURI.ReportUriDictionary["AdministrationSummaryMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Administration Summary Interval
        public byte[] GetPDF_Interval(int Month, int Year, int endmonth)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly_Interval";
            string url = ReportURI.ReportUriDictionary["AdministrationSummaryInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = endmonth;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Administration Detail Monthly
        public byte[] GetPDFDetail(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly_Detail";
            string url = ReportURI.ReportUriDictionary["AdministrationDetailMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Administration Detail Interval
        public byte[] GetPDF_IntervalDetail(int Month, int Year, int endmonth)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly_Detail_Interval";
            string url = ReportURI.ReportUriDictionary["AdministrationDetailInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = endmonth;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    }
}
