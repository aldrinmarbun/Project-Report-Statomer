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

namespace Report.Pages.UpdateBank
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

        public IList<Report.Models.PayType> PayType { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Signature != null)
            {
                PayType = await _context.PayTypeContext.ToListAsync();
            }
        }

        public JsonResult OnGetGetPayName(string payCode)
        {
            if (string.IsNullOrEmpty(payCode))
            {
                return new JsonResult(new { payName = "" }); // Return empty if no payCode
            }

            // Fetch the PayName from your database based on the payCode
            // Replace 'PayTypeModel' and 'PayTypes' with your actual model/DbSet names
            PayType payType =  _context.PayTypeContext.FirstOrDefault(a => a.PayCode == payCode);

            if (payType != null)
            {
                return new JsonResult(payType);
            }
            else
            {
                return new JsonResult(new { payName = "" }); // Not found
            }
        }

        public ActionResult OnPostBankUpdate(string PayCode, string PayName, string CurrCode, string Bank, string NoRek, string NamaRek, string BankBranch, string BankAddr, string BankAddr2, string FgNotes)
        {
            DataProcessing test = new DataProcessing();
            if (FgNotes == null)
            {
                FgNotes = "";
            }
            string bank = test.UpdateBank(_context, PayCode, PayName, CurrCode, Bank, NoRek, NamaRek, BankBranch, BankAddr, BankAddr2, FgNotes);
            HttpContext.Session.SetString(SessionNotif, bank);

            return LocalRedirect("/CustomerMasterInput");
        }



    }
}
