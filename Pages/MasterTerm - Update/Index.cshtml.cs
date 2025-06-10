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

namespace Report.Pages.UpdateTerm
{
    public class IndexModel : PageModel
    {
        DateOnly tanggalDari1;
        DateOnly tanggalSampai1;
        string kodeCustomer1;
        
        DateOnly tanggalDari2;
        DateOnly tanggalSampai2;
        string kodeCustomer2;

        DateOnly tanggalDari3;
        DateOnly tanggalSampai3;
        string kodeCustomer3;

        string GLAccString;

        DateTime? tanggalDariString;
        DateTime? tanggalSampaiString;
        string? kodeCustomerString;
        

        string? FilterGLAcc;

        private const string SessionGLAcc = "_GLNumber";
        private const string SessionTglDari = "_TglDari";
        private const string SessionTglSampai = "_TglSampai";
        private const string SessionKdeCustomer = "_KodeCustomer";
        private const string SessionNotif = "_cntData";

        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        [TempData]
        public string? WarningMessage {  get; set; }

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

        public ActionResult OnPostTermUpdate(string TermCode, string TermName, string TypeRange,int XPeriod, int XRange, string Condition, int AddDay,string TermAlias, decimal Percentage, decimal PPn)
        {

            DataProcessing test = new DataProcessing();
            WarningMessage = test.UpdateTerm(_context,TermCode,TermName,TypeRange,XPeriod,XRange,Condition,AddDay,TermAlias,Percentage,PPn);

            return LocalRedirect("/MasterTerm - Update");
        }

        public JsonResult OnGetTermData(string Code)
        {
            Report.Models.TermHd TermHDData = _context.TermHdContext.FirstOrDefault(a => a.TermCode.Equals(Code)) ?? null;
            Report.Models.TermDt TermDTData = _context.TermDtContext.FirstOrDefault(a => a.TermCode.Equals(Code)) ?? null;

            return new JsonResult(new {TermHDData.TermName, TermHDData.TypeRange, TermHDData.XPeriod, TermHDData.XRange,TermHDData.Condition, TermHDData.AddDay, TermDTData.Percentage, TermDTData.PPn, TermHDData.TermAlias});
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
