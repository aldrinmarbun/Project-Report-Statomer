using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;

namespace TaxIdnProject.Pages.ReportProfitandLoss
{
    public class IndexModel : PageModel
    {
        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateFrom { get; set; } //= DateOnly.FromDateTime(DateTime.Now);

        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateTo { get; set; } //= DateOnly.FromDateTime(DateTime.Now).AddDays(-7);
        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            // this.DateFrom = DateOnly.FromDateTime(DateTime.Now);
            // this.DateTo = this.DateFrom.AddDays(-7);
        }

        public ActionResult OnPostSyncData()
        {
            // DateOnly tanggalDari2 = !string.IsNullOrEmpty(Request.Form["dariTanggal2"]) ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            // DateOnly tanggalSampai2 = !string.IsNullOrEmpty(Request.Form["sampaiTanggal2"]) ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;
            if (!(this.DateFrom == DateTime.MinValue || this.DateTo == DateTime.MaxValue)){
                ByDSync byDSync = new ByDSync(_context);
                Task a = byDSync.getPNLData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo));
                a.Wait();

            }



            return LocalRedirect("/ReportProfitandLoss");
        }
    }
}
