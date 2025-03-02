using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class PreviewArchiveCOAModel : PageModel
    {

        public string Title = "COA Archive";
        public string Base64Str = "";

        //For processing the inputs
        private readonly ReportContext _context;
        public PreviewArchiveCOAModel(ReportContext context) {
            this._context = context;
        }
        public void OnGet([FromQuery] string? COANumber = null) {

            if (string.IsNullOrEmpty(COANumber)) {
                throw new Exception("No Coa Number Supplied to COA Archive");
            }


            this.Title = $"{this.Title} : {COANumber}";

            bool isExist = this._context.COAcontext.Any(cA => cA.COAnum.Equals(COANumber));
            if (!isExist)
            {
                throw new Exception($"No Archive with this {{{COANumber}}} exist in COA Archive");
            }
            else {
                this.Base64Str = this._context.COAcontext.Where(cA => cA.COAnum.Equals(COANumber)).SingleOrDefault().PDF_Data;
            }
        }
    }
}
