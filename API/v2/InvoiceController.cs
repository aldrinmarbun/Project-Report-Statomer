// Bravura for Standard Toyo Polymer
// Author: Mahfi <mahfi@bravura.co.id>
// Date  : 5 Dec 2025

// Used for Feature request on Issue #18: Sync feature for Summary Sales Report
// Need to Implement similar feature to Finance Report for Sales Summary, since our app data might be stale.

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Models;
using System.Linq;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.InternalService;
using TaxIdnProject.Models;


namespace TaxIdnProject.API.v2
{
    [Route("api/v2/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {



        // Set DB Context
        private readonly ReportContext _context;
        private readonly UniversalLockSevice _uls;

        public InvoiceController(ReportContext context, UniversalLockSevice uls)
        {
            this._context = context;
            this._uls = uls;
        }


        [HttpPost("SyncForSalesReport")]
        public IActionResult PostSyncInvoiceForSalesReport([FromBody] PostSyncInvoiceForSalesReportDTO syncRequestObj)
        {
            

            // Console.WriteLine($"Start Date : {syncRequestObj.StartDate }");
            // Console.WriteLine($"End Date   : {syncRequestObj.EndDate }");
            // if the date is not valid we send this anonymous object back
            if (! syncRequestObj.IsDateValid)
            {
                return BadRequest(new {error = "Invalid Date requested."});    
            }

            // Here for the logic 
            // This one for the fetching 
            // Dirty Implementation not Good not an option from user side
            // Implement in Js to call a long api 

            try
            {
                
                string cntData = SyncInvoice.SynchronizeInvoicesInRange(_context, 
                syncRequestObj.StartDate.GetValueOrDefault().Date, 
                syncRequestObj.EndDate.GetValueOrDefault().Date, _uls);

                return StatusCode(200, new {message= $"{cntData}"});

            } catch (Exception e)
            {
                return StatusCode(400, new {error = BloomException(e), message="Generic Error Catched"});
            }



            
            
            // I know 
            return StatusCode(999, new {error = "Dev Error, Disable on Prod since it inaccesible"});
        }



        // DTO Definition
        // It really should be in deifferent files
        public class PostSyncInvoiceForSalesReportDTO
        {

            // Start Date 
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }

            public bool IsDateValid
            {
                get
                {
                    bool result = true;
                    if (StartDate.HasValue && EndDate.HasValue)
                    {
                        result &= StartDate.Value <= EndDate.Value;
                    }
                    else
                    {
                        result = false;
                    }
                    return result;
                }
            }

        }

        private Func<Exception, string> BloomException = (exc) =>
                    {
                        string retError = "";
                        Exception cont = exc;

                        while (cont.InnerException != null)
                        {
                            retError = $"{cont.InnerException.Message} => {retError}";
                            cont = cont.InnerException;
                        }

                        // The exception have no inner
                        retError = retError == "" ? cont.Message : $"{cont.Message} => {retError}";

                        return retError;

                    };

    }



}