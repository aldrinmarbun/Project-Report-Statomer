using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.ReportFinishedGoods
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
                        result = byDSync.getGoodsReportData_SAPReport(month, year);
                    }
                    else if (isLocked)
                    {
                        Message = "Period Lock | Period = " + month + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportFinishedGoods");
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
                        result = byDSync.getGoodsReportData_SAPReport_Interval(month, (int)Endmonth, year);

                    }
                    else
                    {
                        Message = "Period Lock | Period = " + startMonth + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportFinishedGoods");
                    }

                }
            }
            //Task a = byDSync.getPNLData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo),coa);
            this.Message = result;
            return LocalRedirect("/AccountingModule/ReportFinishedGoods");
        }

        public ActionResult OnPostGetExcel(int month, int Endmonth, int year, int Endyear)
        {

            byte[] excelByteTask = null;

            if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0) && (Endyear != null && Endyear != 0))
            {
                (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidateFinishedGoodReportData_V2(this._context, month, Endmonth, year, Endyear);
                if (isValid.validationResult)
                {
                    excelByteTask = this.GetExc_Interval(month, year, Endmonth, Endyear);
                }
                else
                {
                    this.WarningMessage = isValid.validationDesc;
                }

                
            }
            else
            {

                (bool validationResult, string validationDesc) isValid = DataSyncValidator.ValidateFinishedGoodReportData_V2(this._context, month, month, year, year);
                if (isValid.validationResult)
                {
                    excelByteTask = this.GetExc(month, year);
                }
                else
                {
                    this.WarningMessage = isValid.validationDesc;
                }
                
            }

            if(excelByteTask != null)
            {
                string fName = Endmonth != null && Endmonth != 0
             ? String.Format("Finished Goods Report For Period {0} Year {2} Until Period {1} Year {3}.xlsx", month, Endmonth, year, Endyear)
             : String.Format("Finished Goods Report For Period {0} Year {1}.xlsx", month, year);



                return File(excelByteTask, "application/vnd.ms-excel", fileDownloadName: fName);
            }
            else
            {
                return LocalRedirect("/AccountingModule/ReportFinishedGoods");
            }

        }


        // Balance of Finished Goods INTERVAL
        public byte[] GetExc_Interval(int Month, int Year, int MonthEnd, int YearEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfGoods_Interval";
            string url = ReportURI.ReportUriDictionary["BalanceOfFinishedGoodInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = MonthEnd;
            param["FiscalYearStart"] = Year;
            param["FiscalYearEnd"] = YearEnd;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Balance of Finished Goods MONTHLY
        public byte[] GetExc(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfGoods_Monthly";
            string url = ReportURI.ReportUriDictionary["BalanceOfFinishedGoodMonthly"];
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
