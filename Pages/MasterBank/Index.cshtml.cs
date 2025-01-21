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
using TaxIdnProject.Models;
using ClosedXML.Excel;

namespace Report.Pages.Bank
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

        public IList<Report.Models.PayType> PayType{ get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Signature != null)
            {
                PayType = await _context.PayTypeContext.ToListAsync();
            }
        }

        public ActionResult OnPostBankAdd(string PayCode, string PayName, string CurrCode, string Bank, string NoRek, string NamaRek, string BankBranch, string BankAddr, string FgNotes)
        {

            bool isPayCodeInValid = _context.PayTypeContext.Any<PayType>(p => p.PayCode == PayCode);
            DataProcessing test = new DataProcessing();
            if (FgNotes == null)
            {
                FgNotes = "";
            }

            try
            {
                string bank = test.InsertBank(_context, PayCode, PayName, CurrCode, Bank, NoRek, NamaRek, BankBranch, BankAddr, FgNotes);
                HttpContext.Session.SetString(SessionNotif, bank);

            }
            catch (Exception e)
            {
                CustomException ee = new CustomException();
                ee.errorCode = 112;
                ee.message = "Error : Add Bank";
                //ee.detail = e.InnerException.Message;


                if (isPayCodeInValid)
                {
                    ee.detail = "Cannot Insert PayCode, already exist in Databse";

                }
                else if (Bank.Length > 5)
                {

                    ee.detail = "Input field Bank can't be longer than 5 character";

                }
                else {
                    ee.detail = "Unidentified error have occured";
                }


                return LocalRedirect("/ErrorPage/"+ee.getSerializedB64());
            }
            

            return LocalRedirect("/CustomerMasterInput");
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
