using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Report.Data;
using Report.Models;
using Microsoft.AspNetCore.Session;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Cryptography.Xml;

namespace Report.Pages.Term
{
    public class IndexModel : PageModel
    {
        [TempData]
        public string WarningMessage { get; set; }
        private const string SessionNotif = "_cntData";

        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        public IList<Report.Models.TermHd> TermHd { get;set; } = default!;
        public IList<Report.Models.TermDt> TermDt { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.TermHdContext != null)
            {
                TermHd = await _context.TermHdContext.ToListAsync();
            }
            if (_context.TermDtContext != null)
            {
                TermDt = await _context.TermDtContext.ToListAsync();
            }
        }

        public ActionResult OnPostTermAdd(string TermCode, string TermName, string TypeRange,int XPeriod, int XRange, string Condition, int AddDay, decimal Percentage, decimal PPn)
        {

            DataProcessing test = new DataProcessing();
            string term = test.InsertTerm(_context,TermCode,TermName,TypeRange,XPeriod,XRange,Condition,AddDay,Percentage,PPn);
            WarningMessage = term;

            return LocalRedirect("/MasterTerm");
        }

    }
}
