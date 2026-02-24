using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.ReportProfitandLoss
{
    public class IndexModel : PageModel
    {
        [TempData]
        public string WarningMessage { get; set; }

        [TempData]
        public string Message { get; set; }  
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

        public ActionResult OnPostSyncData(int month,int? Endmonth, int year)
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
                        result = byDSync.getPNLReportData_SAPTReport(month, year);
                    }
                    else if (isLocked)
                    {
                        WarningMessage = "Period Lock | Period = " + month + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportProfitandLoss");
                    }
                    else {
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

                    while (isValid == true && startMonth <= Endmonth)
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
                        result = byDSync.getPNLReportData_SAPReport_Interval(month, (int) Endmonth, year);

                    }
                    else
                    {
                        WarningMessage = "Period Lock | Period = " + startMonth + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportProfitandLoss");
                    }
                }
            }
            //Task a = byDSync.getPNLData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo),coa);
            ViewData["WarningMessage"] = result;
            this.Message = result;
            return LocalRedirect("/AccountingModule/ReportProfitandLoss");
        }

        public ActionResult OnPostGetExcel(int month, int? Endmonth, int year, string reportType)
        {

            byte[] excelByteTask = null;

            if (reportType == "detail")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0))
                {
                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, (int)Endmonth, year);
                    if (isValid.validationResult) {
                        excelByteTask = this.GetExcDetail_Interval(month, year, Endmonth);
                    }
                    else
                    {
                        this.WarningMessage = isValid.validationDesc;
                    }
                    
                }
                else if (Endmonth == null)
                {
                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, month, year);
                    if (isValid.validationResult)
                    {
                        excelByteTask = this.GetExcDetail(month, year);
                    }
                    else
                    {
                        this.WarningMessage = isValid.validationDesc;
                    }
                        
                }
            }
            else if (reportType == "summary")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0))
                {
                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, month, year);
                    if (isValid.validationResult)
                    {
                        excelByteTask = this.GetExcSummary_Interval(month, year, Endmonth);
                    }
                    else
                    {
                        WarningMessage = isValid.validationDesc;
                    }
                }
                else if (Endmonth == null)
                {
                    (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidatePNLReportData_V2(this._context, month, month, year);
                    if (isValid.validationResult)
                    {
                        excelByteTask = this.GetExcSummary(month, year);
                    }
                    else
                    {
                        WarningMessage = isValid.validationDesc;
                    }
                }
            }

            if(excelByteTask != null)
            {
                string fName = Endmonth != null
             ? String.Format("Profit And Loss For Period {0} Until {1} Year {2}.xlsx", month, Endmonth, year)
             : String.Format("Profit And Loss For Period {0} Year {1}.xlsx", month, year);



                return File(excelByteTask, "application/vnd.ms-excel", fileDownloadName: fName);
            }
            else
            {
                return LocalRedirect("/AccountingModule/ReportProfitandLoss");
            }


        }


        // Detail Interval
        public byte[] GetExcDetail_Interval(int Month, int Year, int? MonthEnd)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Detail_Interval_V0.1";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossDetailInterval"];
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

        // Summary Interval
        public byte[] GetExcSummary_Interval(int Month, int Year, int? MonthEnd)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Summary_Interval_V2";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossSummarynterval"];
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

        // Summary Detail
        public byte[] GetExcDetail(int Month, int Year)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Detail";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossDetailMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Summary Monthly
        public byte[] GetExcSummary(int Month, int Year)
        {
            // string url = "/Reports_Testing/" + "ProfitAndLoss_Summary_V2";
            string url = ReportURI.ReportUriDictionary["ProfitAndLossSummaryMonthly"];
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
