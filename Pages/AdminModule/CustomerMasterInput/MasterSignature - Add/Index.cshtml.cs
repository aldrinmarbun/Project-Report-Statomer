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

namespace Report.Pages.AddSignature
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

        public IList<Report.Models.Signature> Signature { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Signature != null)
            {
                Signature = await _context.Signature.ToListAsync();
            }
        }

        public ActionResult OnPostSigAdd(string Signature, string SigType)
        {

            if (!Signature.Equals("") && Signature != null)
            {
                DataProcessing test = new DataProcessing();
                string sig = test.addSignature(_context,Signature, SigType);
                WarningMessage = sig;
            }
            else
            {
                string cntData = "No data to add";
                WarningMessage = cntData;
            }

            return LocalRedirect("/MasterSignature - Add");
        }

        //public IActionResult OnGetCSV()
        //{
        //    ByDSync byDSync = new ByDSync(_context);

        //    MemoryStream stream = new MemoryStream();

        //    byDSync.generateCSV(stream, tanggalDariString, tanggalSampaiString, kodeCustomerString);
        //    stream.Position = 0;

        //    return File(stream, "application/octet-stream", "EFakturOut.csv");
        //    stream.Close();
        //    stream.Dispose();
        //    //PLContainer.Clear();
        //}

    }
}
