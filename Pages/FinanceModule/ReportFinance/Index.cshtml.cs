using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;

namespace TaxIdnProject.Pages.FinanceModule.ReportFinance
{
    public class IndexModel : PageModel
    {

        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public void OnGet()
        {
        }
    }
}
