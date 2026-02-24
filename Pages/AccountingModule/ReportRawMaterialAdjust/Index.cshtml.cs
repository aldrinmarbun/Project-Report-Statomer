using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.ReportRawMaterialAdjust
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

        public List<RawMaterialMaster> RawMaterialMasters { get; set; }

        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            if (_context.RawMaterialMaster != null)
            {
                RawMaterialMasters = await _context.RawMaterialMaster.ToListAsync();
            }
        }

        public List<RawMaterialMaster> getRawMaster()
        {
            return _context.RawMaterialMaster.ToList();
        }

        public List<RawMaterialReportData> getExistingTranType()
        {
            return _context.RawMaterialReportDataContext
            .AsEnumerable()  // Switch to LINQ to Objects
            .DistinctBy(a => a.transactionTypeCode)
            .ToList();

        }

        public ActionResult OnPostAddData(int Period, int Year,string trantype, string material,decimal OpAmount,decimal OpQuantity, decimal InAmount, decimal InQUantiy, decimal OutAMount, decimal OutQuantity, decimal EdAmount, decimal EdQuantity, string uom, string note)
        {
            DataProcessing x = new DataProcessing();
            string result = x.InsertManualAdjustment(_context, Period, Year, trantype, material, OpAmount, OpQuantity, InAmount, InQUantiy, OutAMount, OutQuantity, EdAmount, EdQuantity, uom, note);
            TempData["Message"] = result;
            return LocalRedirect("/AccountingModule/ReportRawMaterialAdjust");
        }

    }
}
