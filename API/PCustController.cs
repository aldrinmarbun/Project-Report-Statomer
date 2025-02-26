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
