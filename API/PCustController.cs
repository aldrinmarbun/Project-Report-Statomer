using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Report.Data;
using Report.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TaxIdnProject.API
{
    [Route("api/P_CustomerAPI")]
    [ApiController]
    [Produces("application/json")]
    public class PCustController : ControllerBase
    {

        public class PatchDTO_PCustMaster { 
            public string CompanyCode { get; set; }
            public string? NPWP { get; set; }
            public string? Address { get; set; }
            public string? Address2 { get; set; }
            public string? Address3 { get; set; }
            public string? PhoneNumber1 { get; set; }
            public string? PhoneNumber2 { get; set; }
            public string? Email { get; set; }
            public string? BankCode { get; set; }

            public string? isOverwritable { get; set; }

        }

        // Set DB Context
        private readonly ReportContext _context;
        public PCustController(ReportContext context)
        {
            _context = context;
        }
        // GET: api/<PCustController>
        //[HttpGet]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<P_Customer>>> Get()
        {
            return await _context.P_CustomerContext.ToListAsync<P_Customer>();
        }

        // GET api/<PCustController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<P_Customer>> Get(string id)
        {
            //P_Customer hu = await _context.InspectionContext.Where<Inspection>(a => a.IdentifiedStockID == id).SingleOrDefaultAsync<Inspection>();
            P_Customer hu = await _context.P_CustomerContext.Where<P_Customer>(a => a.CompanyCode == id).SingleOrDefaultAsync<P_Customer>();
            if (hu == null)
            {
                return NotFound();
            }
            else
            {

                return hu;
            }
        }

        [HttpPatch]
        public async Task<ActionResult> PatchCustomerMaster([FromBody] PatchDTO_PCustMaster updatedState) {

            ObjectResult result = StatusCode(502, new { message = "Its not supposed to happen" });

            try
            {
                bool isExist = this._context.P_CustomerContext.Any<P_Customer>(p => p.CompanyCode == updatedState.CompanyCode);
                if (isExist) 
                {
                    P_Customer pCust = this._context.P_CustomerContext.Single<P_Customer>(p => p.CompanyCode == updatedState.CompanyCode);

                    pCust.NPWP = updatedState.NPWP;
                    
                    pCust.Address = updatedState.Address;
                    pCust.Address2 = updatedState.Address2;
                    pCust.Address3 = updatedState.Address3;

                    pCust.PhoneNumber1 = updatedState.PhoneNumber1;
                    pCust.PhoneNumber2 = updatedState.PhoneNumber2;
                    

                    pCust.Email = updatedState.Email;
                    
                    pCust.BankCode=string.IsNullOrEmpty(updatedState.BankCode) ?  pCust.BankCode : updatedState.BankCode;

                    this._context.Entry<P_Customer>(pCust).CurrentValues.SetValues(pCust);

                    this._context.SaveChanges();

                    result = StatusCode(200, new { message = $"Data for {pCust.CompanyCode} is Updated." });
                }
                else 
                {
                    throw new Exception("Not Exist or More than one Exist");
                }
            }
            catch (Exception e)
            {
                result.Value = new { message = e.Message};
            }
            



            return result;
        }


        //[HttpPatch("{id}")]
        //public asyn

        //// POST api/<PCustController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<PCustController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<PCustController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
