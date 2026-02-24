using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.ReportRawMaterial
{
    public class IndexModel : PageModel
    {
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
                        result = byDSync.getRawMaterialReportData_SAPReport(month, year);
                    }
                    else if (isLocked)
                    {
                        Message = "Period Lock | Period = " + month + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportRawMaterial");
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
                        result = byDSync.getRawMaterialReportData_SAPReport_Interval(month, (int)Endmonth, year);

                    }
                    else
                    {
                        Message = "Period Lock | Period = " + startMonth + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportRawMaterial");
                    }

                }
            }
            //Task a = byDSync.getPNLData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo),coa);
            this.Message = result;
            return LocalRedirect("/AccountingModule/ReportRawMaterial");
        }

        public ActionResult OnPostGetExcel(int month, int Endmonth, int year, int Endyear)
        {
            ByDSync test = new ByDSync(_context);
            byte[] excelByteTask = null;

            if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0) && (Endyear != null && Endyear != 0))
            {
                string status = test.checkRawMaterialReportData_SAPReport_Interval(month, Endmonth, year,Endyear);
                if(status == "success")
                {
                    excelByteTask = this.GetExc_Interval(month, year, Endmonth, Endyear);
                }
                else
                {
                    Message = status;
                }
                
            }
            else
            {
                string status = test.checkRawMaterialReportData_SAPReport(month, year);
                if(status == "success")
                {
                    excelByteTask = this.GetExc(month, year);
                }
                else
                {
                    Message = status;
                }
                
            }

            if(excelByteTask != null)
            {
                string fName = Endmonth != null && Endmonth != 0
             ? String.Format("Raw Material Report For Period {0} Year {2} Until Period {1} Year {3}.xlsx", month, Endmonth, year, Endyear)
             : String.Format("Raw Material Report For Period {0} Year {1}.xlsx", month, year);


                return File(excelByteTask, "application/vnd.ms-excel", fileDownloadName: fName);
            }
            else
            {
                return LocalRedirect("/AccountingModule/ReportRawMaterial");
            }


        }

        public ActionResult OnPostAdjust()
        {
            return Redirect("/AccountingModule/ReportRawMaterialAdjust/Index");
        }

        public byte[] GetExc_Interval(int Month, int Year, int MonthEnd, int YearEnd)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfRawMat_Interval_V2";
            string url = ReportURI.ReportUriDictionary["BalanceOfRawMatInterval"];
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

        public byte[] GetExc(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "BalanceOfRawMat_Monthly_V2";
            string url = ReportURI.ReportUriDictionary["BalanceOfRawMatMonthly"];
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
