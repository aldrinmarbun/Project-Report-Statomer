using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;
using TaxIdnProject.Data;
using TaxIdnProject.InternalService;

namespace TaxIdnProject.Pages.ReportOutwardBank
{
    public class IndexModel : PageModel
    {
        private readonly ReportContext _context;

        private readonly FinanceLockService _fs;

        public IndexModel (ReportContext context, FinanceLockService fs)
        {
            _context = context;
            _fs = fs;
        }

        public List<OutwardBank> OutwardBank {  get; set; }

        public void OnPostSyncData(DateTime startDate, DateTime endDate)
        {

            SyncFinance.SyncOutwardBank(_context, startDate, endDate, _fs);
        }
    }
}
