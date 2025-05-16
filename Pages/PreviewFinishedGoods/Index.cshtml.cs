using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewFinishedGoods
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
            if ((month == monthEnd) && (year == yearEnd))
            {
                monthEnd = 0;
                yearEnd = 0;
            }

            if ((month != null && month != 0) && (year != null && year != 0) && (monthEnd != null && monthEnd != 0))
            {

                (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidateFinishedGoodReportData_V2(this._context, month, monthEnd, year, yearEnd);
                if (isValid.validationResult)
                {
                    this.Base64Str = Convert.ToBase64String(this.GetPDF_Interval(month, year, monthEnd, yearEnd));
                }
                else
                {
                    this.log = isValid.validationDesc;
                }
                
                this.Title = "FinishedGoods Report - " + "Month : " + month + " " + "Year : " + year + " Until - " + "Month : " + monthEnd + " " + "Year : " + year;
            }
            else if (monthEnd == 0)
            {

                (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidateFinishedGoodReportData_V2(this._context, month, month, year, year);
                if (isValid.validationResult)
                {
                    this.Base64Str = Convert.ToBase64String(this.GetPDF(month, year));
                }
                else
                {
                    this.log = isValid.validationDesc;
                }                
                this.Title = "FinishedGoods Report - " + "Month : " + month + " " + "Year : " + year;
            }
        }

        // Balance Of Finished Goods Interval
        public byte[] GetPDF_Interval(int Month, int Year, int MonthEnd, int YearEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfGoods_Interval";
            string url = ReportURI.ReportUriDictionary["BalanceOfFinishedGoodInterval"];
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


        // Balance Of Finished Goods Monthly
        public byte[] GetPDF(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfGoods_Monthly";
            string url = ReportURI.ReportUriDictionary["BalanceOfFinishedGoodMonthly"];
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
