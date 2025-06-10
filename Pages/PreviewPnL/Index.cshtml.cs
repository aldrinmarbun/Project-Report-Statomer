using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Collections;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewPnL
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
        public void OnGet(int month, int year, int monthEnd, string ReportType)
        {
            if (month == monthEnd)
            {
                monthEnd = 0;
            }
            if (ReportType == "Detail")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
                {


                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, (int)monthEnd, year);
                    if (isValid.validationResult) {
                        this.Base64Str = Convert.ToBase64String(this.GetPDFDetail_Interval(month, year, monthEnd));
                    } else {
                        this.log = isValid.validationDesc;
                    }
                    
                    this.Title = "Profit and Loss Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
                }
                else if (monthEnd == 0)
                {
                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, month, year);
                    if (isValid.validationResult)
                    {
                        this.Base64Str = Convert.ToBase64String(this.GetPDFDetail(month, year));
                    }
                    else
                    {
                        this.log = isValid.validationDesc;
                    }                    
                    this.Title = "Profit and Loss Report - " + "Month : " + month + " " + "Year : " + year;
                }
            } else if (ReportType == "Summary")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
                {

                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, (int)monthEnd, year);
                    if (isValid.validationResult)
                    {
                        this.Base64Str = Convert.ToBase64String(this.GetPDFSummary_Interval(month, year, monthEnd));
                    }
                    else
                    {
                        this.log = isValid.validationDesc;
                    }                    
                    this.Title = "Profit and Loss Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
                }
                else if (monthEnd == 0)
                {

                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, month, year);
                    if (isValid.validationResult)
                    {
                        this.Base64Str = Convert.ToBase64String(this.GetPDFSummary(month, year));
                    }
                    else
                    {
                        this.log = isValid.validationDesc;
                    }
                    
                    this.Title = "Profit and Loss Report - " + "Month : " + month + " " + "Year : " + year;
                }
            }

        }

        // Profit and Loss Detail Interval
        public byte[] GetPDFDetail_Interval(int Month, int Year, int MonthEnd)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Detail_Interval_V0.1";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossDetailInterval"];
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

        // Profit and Loss Summary Interval
        public byte[] GetPDFSummary_Interval(int Month, int Year, int MonthEnd)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Summary_Interval_V2";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossSummarynterval"];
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

        // Profit and Loss Detail Monthly
        public byte[] GetPDFDetail(int Month, int Year)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Detail";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossDetailMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Profit and Loss Summary Monthly
        public byte[] GetPDFSummary(int Month, int Year)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Summary_V2";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossSummaryMonthly"];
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
