using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.MasterInspectionEdit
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

        public List<tbInspectionMaster>? InspectionMasterData {  get; set; }

        public void OnGet()
        {
            if(_context.InspectionMasterContext != null)
            {
                InspectionMasterData = _context.InspectionMasterContext.ToList() ?? null;
            }
        }

        public async Task<JsonResult> OnGetProductsAcq(string Code)
        {
            // Fetch your list of data from the database
            // You can add filtering, sorting, etc., here if needed
            tbInspectionMaster products = _context.InspectionMasterContext.FirstOrDefault(a => a.FindingCode.Equals(Code));

            // Return the list as a JSON result
            // ASP.NET Core will automatically serialize the list of ProductModel objects to JSON
            return new JsonResult(products);
        }

        public ActionResult OnPostUpdateInspectionMaster(string FindingCode, string FindingName, string FindingUOM, string FindingSpec, string FindingMethod, string MaterialGroup, string Activate)
        {
            tbInspectionMaster? inspectionData = _context.InspectionMasterContext.FirstOrDefault(a => a.FindingCode.Equals(FindingCode)) ?? null;

            if(inspectionData != null)
            {
                DataProcessing data = new DataProcessing();
                WarningMessage = data.UpdateInspectionMaster(_context,FindingCode,FindingName,FindingUOM,FindingSpec,FindingMethod,MaterialGroup,Activate);
            }
            else
            {
                WarningMessage = "Data failed to be updated!";
            }

            return LocalRedirect("/MasterInspectionEdit");
        }

    }
}
