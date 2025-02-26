using Microsoft.AspNetCore.Mvc;
using Report.Data;
using TaxIdnProject.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TaxIdnProject.API
{
    [Route("api/ValuesController")]
    [ApiController]
    [Produces("application/json")]
    public class ValuesController : ControllerBase
    {


        // Set DB Context
        private readonly COANumberService _coaNum;
        public ValuesController(COANumberService coaNum)
        {
            _coaNum = coaNum;
        }
        // GET: api/<ValuesController>
        [HttpGet]
        public int GetNewCoaNumber()
        {
            //return 12;
            return this._coaNum.getNewCOANumber(DateTime.Now.AddYears(1));
        }


    }
}
