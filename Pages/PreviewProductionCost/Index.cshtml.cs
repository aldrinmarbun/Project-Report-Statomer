using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Collections;
using TaxIdnProject.SSRS;
using System;
using System.Globalization;

namespace TaxIdnProject.Pages.PreviewProductionCost
{

    public class IndexModel : PageModel
    {
        private readonly ReportContext _context;
        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public string Base64Str = "";
        public string Title = "";
        public void OnGet(int month, int year)
        {
            string monthtext = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
            this.Base64Str = Convert.ToBase64String(this.GetPDF(month, year));
            this.Title = "Report Production Cost - " + monthtext + " " + year;
        }

        public byte[] GetPDF(int Month, int Year)
        {
            string url = "/Reports_Testing/UNDER CONSTRUCTION/" + "AdministrationExpenses_Monthly";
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
    }
}
