using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.ReportProductionCost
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
                        result = byDSync.getAdminExpenseData_SAPReport(month, year);
                    }
                    else if (isLocked)
                    {
                        Message = "Period Lock | Period = " + month + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportProductionCost");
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
                        result = byDSync.getAdminExpenseData_SAPReport_Interval(month, (int)Endmonth, year);
                    }
                    else
                    {
                        Message = "Period Lock | Period = " + startMonth + ", Year = " + year;
                        return LocalRedirect("/AccountingModule/ReportProductionCost");
                    }
                }
            }
            //Task a = byDSync.getPNLData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo),coa);
            this.Message = result;
            return LocalRedirect("/AccountingModule/ReportProductionCost");
        }

        public ActionResult OnPostGetExcel(int month, int Endmonth, int year, string reporttype)
        {

            byte[] excelByteTask = null;
            ByDSync test = new ByDSync(_context);
            if (reporttype == "summary")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0))
                {
                    Message = test.checkAdminExpenseData_SAPReport_Interval(month, Endmonth, year);
                    if(Message == "success")
                    {
                        excelByteTask = this.GetExc_Interval(month, year, Endmonth);
                    }
                    
                }
                else
                {
                    Message = test.checkAdminExpenseData_SAPReport(month, year);
                    if(Message == "success")
                    {
                        excelByteTask = this.GetExc(month, year);
                    }
                    
                }
            }
            else if(reporttype == "detail")
            {
                if ((month != null && month != 0) && (year != null && year != 0) && (Endmonth != null && Endmonth != 0))
                {
                    Message = test.checkAdminExpenseData_SAPReport_Interval(month, Endmonth, year);
                    if(Message == "success")
                    {
                        excelByteTask = this.GetExcDetail_Interval(month, year, Endmonth);
                    }
                    
                }
                else
                {
                    Message = test.checkAdminExpenseData_SAPReport(month, year);
                    if (Message == "success")
                    {
                        excelByteTask = this.GetExcDetail(month, year);
                    }
                        
                }
            }

            if(Message == "success")
            {
                string fName = Endmonth != 0
             ? String.Format("Report Production Report For Period {0} Until {1} Year {2}.xlsx", month, Endmonth, year)
             : String.Format("Report Production Report For Period {0} Year {1}.xlsx", month, year);

                //string sheetName = Endmonth != 0
                //                 ? String.Format("Prod Cost - Period {0} Until {1} Year {2}", month, Endmonth, year)
                //                 : String.Format("Prod Cost - Period {0} Year {1}", month, year);

                string sheetName = "Production Cost Report";

                excelByteTask = ExcelManipulation.RenameExcelSheet(excelByteTask, sheetName);

                return File(excelByteTask, "application/vnd.ms-excel", fileDownloadName: fName);
            }
            else
            {
                return LocalRedirect("/AccountingModule/ReportProductionCost");
            }

        }

        // Administration Monthly
        public byte[] GetExc(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly";
            string url = ReportURI.ReportUriDictionary["AdministrationSummaryMonthly"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Administration Interval
        public byte[] GetExc_Interval(int Month, int Year, int endmonth)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly_Interval";
            string url = ReportURI.ReportUriDictionary["AdministrationSummaryInterval"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = endmonth;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

        // Administration Detail Monthly
        public byte[] GetExcDetail(int Month, int Year)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly_Detail";
            string url = ReportURI.ReportUriDictionary["AdministrationDetailMonthly"];

            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriod"] = Month;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }


        // Administration Detail Interval
        public byte[] GetExcDetail_Interval(int Month, int Year, int endmonth)
        {
            // string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly_Detail_Interval";
            string url = ReportURI.ReportUriDictionary["AdministrationDetailInterval"];

            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["FiscalPeriodStart"] = Month;
            param["FiscalPeriodEnd"] = endmonth;
            param["FiscalYear"] = Year;
            param["CostCenter"] = "MRK";
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param, exportType: "EXCELOPENXML");
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }

    }
}
