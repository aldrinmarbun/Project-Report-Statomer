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

namespace Report.Pages.CustomerMaster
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

        public string p_custdetailAPI_byCompCode = "";
        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        public IList<CustMaster> CustMasters { get;set; } = default!;
        public IList<P_Customer> P_Customers { get; set; } = default!;

        public async Task OnGetAsync()
        {
            this.p_custdetailAPI_byCompCode = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/P_CustomerAPI/`";
            if (_context.CustMaster != null)
            {
                CustMasters = await _context.CustMaster.ToListAsync();
            }

            P_Customers = (_context.P_CustomerContext != null) ? await _context.P_CustomerContext.Where<P_Customer>(p =>  !p.CompanyCode.StartsWith("COM-NAR-")).ToListAsync() : null;
        }

        //public async Task OnGetAsync()
        //{
        //    if (HttpContext.Session.GetString(SessionGLAcc) != null)
        //    { GLAccString = HttpContext.Session.GetString(SessionGLAcc); }
        //    //if (HttpContext.Session.GetString(SessionTglDari) != null)
        //    //{ tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
        //    //if (HttpContext.Session.GetString(SessionTglSampai) != null)
        //    //{ tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }
        //    //if (HttpContext.Session.GetString(SessionKdeCustomer) != null)
        //    //{ kodeCustomerString = HttpContext.Session.GetString(SessionKdeCustomer); }

        //    if (_context.PLContainer != null)
        //    {
        //        //if (tanggalDariString != null && tanggalSampaiString != null)
        //        //    PLContainer = await _context.PLContainer.Where(a => a.TANGGAL_FAKTUR >= tanggalDariString && a.TANGGAL_FAKTUR <= tanggalSampaiString).ToListAsync();
        //        //else if (kodeCustomerString != null || kodeCustomerString != "" && tanggalDariString == null && tanggalSampaiString == null)
        //        //    PLContainer = await _context.PLContainer.Where(a => a.NAMA.Contains(kodeCustomer)).ToListAsync();
        //        //else if (kodeCustomerString != null || kodeCustomerString != "" && tanggalDariString != null && tanggalSampaiString != null)
        //        //    PLContainer = await _context.PLContainer.Where(a => a.NAMA.Contains(kodeCustomer) && a.TANGGAL_FAKTUR >= tanggalDariString && a.TANGGAL_FAKTUR <= tanggalSampaiString).ToListAsync();
        //        //else
        //        //    PLContainer = await _context.PLContainer.Where(a => a.isMasukan == false).ToListAsync();
        //        PLContainer = await _context.PLContainer
        //            //.Where(a => a.ChartOfAccountsItemCode == GLAccString)
        //            .OrderBy(a => a.ID)
        //            .ToListAsync();
        //    }
        //}

        //        if (_context.SalesContainer != null)
        //{
        //    var groupedData = await _context.SalesContainer
        //        .Where(a => a.PostingDate >= tanggalDariString && a.PostingDate <= tanggalSampaiString)
        //        .GroupBy(a => new { a.ObjectID, a.InvoiceNum })
        //        .Select(g => new SalesContainer
        //        {
        //            ObjectID = g.Key.ObjectID,
        //            InvoiceNum = g.Key.InvoiceNum
        //        })
        //        .ToListAsync();

        //public ActionResult OnGetData(int? ID)
        //{
        //    if (ID == null || _context.SalesContainer == null)
        //    {
        //        return null;
        //    }
        //    ByDSync byDSync = new ByDSync(_context);

        //    return LocalRedirect("/Index");
        //}

        public ActionResult OnPostData()
        {
            ByDSync byDSync = new ByDSync(_context);

            string action = Request.Form["action"];

            if (action == "UpdateData")
            {
                string cntData = byDSync.UpdateCustomerMasters();
                HttpContext.Session.SetString(SessionNotif, cntData);
            }

            return LocalRedirect("/CustomerMaster");
        }

        public void OnPostEditCust(string? compCode) { 
            
            
        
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
