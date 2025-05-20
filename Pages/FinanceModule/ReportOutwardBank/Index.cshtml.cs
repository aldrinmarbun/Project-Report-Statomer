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
        [TempData]
        public string WarningMessage { get; set; }

        private readonly ReportContext _context;

        private readonly FinanceLockService _fs;

        public List<OutwardBank> OutwardBankContainer { get; set; }

        public List<OutwardBankItem> OutwardBankItemContainer {  get; set; }

        public ReportContext _GetContext { get { return _context; } }

        public IndexModel (ReportContext context, FinanceLockService fs)
        {
            _context = context;
            _fs = fs;
        }

        public ActionResult OnPostSyncData(DateTime startDate, DateTime endDate)
        {
            WarningMessage = SyncFinance.SyncOutwardBank(_context, startDate, endDate, _fs);
            return LocalRedirect("/Finance/ReportOutwardBank");
        }

        //For Data Viewing
        public void OnPostViewData(DateTime startDate2, DateTime endDate2, string? Payee)
        {
            if (Payee == null)
            {
                Payee = "";
            }

            if(_context.OutwardBankContext != null)
            {
                if(startDate2 == endDate2)
                {
                    OutwardBankContainer = _context.OutwardBankContext.Where(a => a.PostingDate == startDate2 && a.Payee.Contains(Payee)).ToList();
                }
                else
                {
                    OutwardBankContainer = _context.OutwardBankContext.Where(a => a.PostingDate >= startDate2 && a.PostingDate <= endDate2 && a.Payee.Contains(Payee)).ToList();
                }
                
            }
            else
            {
                WarningMessage = "Data is empty";
            }
        }

        public JsonResult OnGetOutwardBankItem(string id)
        {
            var item = _context.OutwardBankItemContext.Where(x => x.OutwardTransferID == id).ToList();
            return new JsonResult(item);
        }
    }
}
