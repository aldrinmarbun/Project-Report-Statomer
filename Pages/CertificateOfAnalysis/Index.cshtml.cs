using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class IndexModel : PageModel
    {
        [TempData]
        public string Warning { get; set; }

        
        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateFrom { get; set; } //= DateOnly.FromDateTime(DateTime.Now);

        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateTo { get; set; } //= DateOnly.FromDateTime(DateTime.Now).AddDays(-7);
        private readonly ReportContext _context;
        public List<tbInspectionMaster> findingmaster { get; set; }

        public List<string> uniqueFinding { get; set; }
        public List<string> tempcontainer { get; set; }
        public IndexModel(ReportContext context)
        {
            _context = context;

        }

        public void OnGet()
        {
            findingmaster = _context.InspectionMasterContext.OrderBy(a => a.FindingName).ToList();
            uniqueFinding = new List<string>();


            foreach (tbInspectionMaster t in findingmaster) {

                if (uniqueFinding.IndexOf(t.FindingName) == -1) { 
                    uniqueFinding.Add(t.FindingName);
                }
            }

            tempcontainer = new List<string>();

        }

        public ActionResult OnPostSyncData()
        {
            // DateOnly tanggalDari2 = !string.IsNullOrEmpty(Request.Form["dariTanggal2"]) ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            // DateOnly tanggalSampai2 = !string.IsNullOrEmpty(Request.Form["sampaiTanggal2"]) ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;

            ByDSync byDSync = new ByDSync(_context);

            Task a = byDSync.getInspectionData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo));
            a.Wait();

            Warning = "Loading Complete!";

            return LocalRedirect("/CertificateOfAnalysis");
        }
    }
}
