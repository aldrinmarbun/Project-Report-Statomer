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
        [ViewData]
        public string WarningMessage { get; set; }

        private readonly ReportContext _context;

        private readonly FinanceLockService _fs;

        public IndexModel (ReportContext context, FinanceLockService fs)
        {
            _context = context;
            _fs = fs;
        }

        public List<OutwardBank> OutwardBank {  get; set; }

        public ActionResult OnPostSyncData(DateTime startDate, DateTime endDate)
        {
            WarningMessage = SyncFinance.SyncOutwardBank(_context, startDate, endDate, _fs);
            return LocalRedirect("/Finance/ReportOutwardBank");
        }
    }
}
