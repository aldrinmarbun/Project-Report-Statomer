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

namespace Report.Pages.Signature
{
    public class IndexModel : PageModel
    {
        [TempData]
        public string WarningMessage { get; set; }
        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        public IList<Report.Models.Signature> SignatureContainer { get; set; } = default!;

        public void OnGet()
        {
            if (_context.Signature != null)
            {
                SignatureContainer = _context.Signature.ToList();
            }
        }

        public ActionResult OnPostSigUpdate(string Signature, string SignatureType)
        {

            if (!Signature.Equals("") && Signature != null)
            {
                DataProcessing test = new DataProcessing();
                string sig = test.updateSignature(_context, Signature, SignatureType);
                WarningMessage = sig;
            }
            else
            {
                string cntData = "No data to update";
                WarningMessage = cntData;
            }

            return LocalRedirect("/MasterSignature");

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
