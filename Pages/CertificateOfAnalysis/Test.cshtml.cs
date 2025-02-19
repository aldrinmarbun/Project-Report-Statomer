using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class TestModel : PageModel
    {
        public List<Report.Models.Inspection> inspectdata { get; set; }

        private readonly ReportContext _context;

        public TestModel(ReportContext context)
        {
            _context = context;

        }
        public JsonResult OnGetInspect(string material)
        {
            inspectdata = _context.InspectionContext.Where(a => a.Description.Contains(material)).ToList();

            return new JsonResult(inspectdata);
        }
    }
}
