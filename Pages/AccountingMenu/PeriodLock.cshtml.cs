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

        public ActionResult OnPostLockData(int fiscalperiod, int fiscalyear)
        {
            DataProcessing worker = new DataProcessing();

            worker.LockData(_context,fiscalperiod, fiscalyear);

            Message = "Period : " + fiscalperiod + ", Year : " + fiscalyear + " has been lock.";

            return Redirect("/AccountingMenu/PeriodLock");
        }

        public ActionResult OnPostUnlockData(int fiscalperiod2, int fiscalyear2)
        {
            DataProcessing worker = new DataProcessing();

            worker.UnlockData(_context, fiscalperiod2, fiscalyear2);

            Message = "Period : " + fiscalperiod2 + ", Year : " + fiscalyear2 + " has been unlock.";

            return Redirect("/AccountingMenu/PeriodLock");
        }
    }
}
