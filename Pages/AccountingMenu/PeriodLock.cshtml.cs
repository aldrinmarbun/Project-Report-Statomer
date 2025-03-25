using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.AccountingMenu
{
    public class PeriodLockModel : PageModel
    {
        [TempData]
        public string Message { get; set; }

        public List<PeriodLock> periodLocks { get; set; }

        private readonly ReportContext _context;    

        public PeriodLockModel(ReportContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            if(_context.PeriodLockContext != null)
            {
                periodLocks = _context.PeriodLockContext.ToList();
            }
        }

        public void OnPostLockData(int fiscalperiod, int fiscalyear)
        {

        }
    }
}
