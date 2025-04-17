using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using TaxIdnProject.Data;
using TaxIdnProject.InternalService;

namespace TaxIdnProject.Pages.Testing
{
    public class TestNewInvoiceModel : PageModel
    {
        [BindProperty]
        public DateTime startingDate { get; set; }
        [BindProperty]
        public DateTime endingDate { get; set; }

        private readonly ReportContext _context;
        private readonly UniversalLockSevice _universalLock;
        public TestNewInvoiceModel(ReportContext context, UniversalLockSevice universalLock)
        {
            _context = context;
            _universalLock = universalLock;
        }
        public void OnGet()
        {
        }

        public void OnPostSyncInvoice() {
            DateTime _s = DateTime.Now;
            Console.WriteLine($"Starting @{_s.ToString("HH:mm:ss.fff")}");

            DateTime _startingDate = this.startingDate.Date;
            DateTime _endingDate = this.endingDate.Date.AddDays(1);
            string result = SyncInvoice.SynchronizeInvoicesInRange(this._context, _startingDate,_endingDate, _universalLock);

            DateTime _d = DateTime.Now;
            Console.WriteLine(result);
            Console.WriteLine($"Starting Time : {_s.ToString("HH:mm:ss.fff")}");
            Console.WriteLine($"Ending   Time : {_d.ToString("HH:mm:ss.fff")}");

            TimeSpan delta = _d - _s;
            //string deltaString = $"{delta.Hours}:{delta.Minutes}:{delta.Seconds}.{delta.Milliseconds}";
            Console.WriteLine($"Delta         : {delta.ToString(@"hh\:mm\:ss\.fff")}");
        }
    }
}
