using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;

namespace TaxIdnProject.Pages.ReportFinishedGoods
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
                    if (isValid)
                    {
                        result = byDSync.getGoodsReportData_SAPReport(month, year);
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

                    if (validEndMonth && isValid)
                    {
                        result = byDSync.getGoodsReportData_SAPReport_Interval(month, (int)Endmonth, year);

                    }


                }
            }
            //Task a = byDSync.getPNLData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo),coa);
            ViewData["WarningMessage"] = result;
            this.Message = result;
            return LocalRedirect("/ReportFinishedGoods");
        }
    }
}
