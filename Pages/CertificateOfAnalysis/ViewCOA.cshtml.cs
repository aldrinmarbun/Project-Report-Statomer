using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Bson;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class ViewCOAModel : PageModel
    {
        [TempData]
        public string Message { get; set; }

        public List<Report.Models.CertificateOfAnalysisArchive> COAdata { get; set; }

        public List<Report.Models.CertificateOfAnalysisArchive> Material { get; set; }

        public List<string> materialFormatted { get; set; }

        private readonly ReportContext _context;

        public ReportContext _GetContext { get { return _context; } }

        public string CopyCoaURL { get; set; }
        public ViewCOAModel(ReportContext context)
        {
            
            _context = context;

        }
        public void OnPostViewData(DateTime startDateInput, DateTime endDateInput, string? material) {
            this.CopyCoaURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/CertificateOfAnalysis/CopyCoa`";

            startDateInput = startDateInput.Date;
            endDateInput = endDateInput.Date;

            if (material != null && material != "")
            {
                COAdata = _context.COAArchieveContext
                            .Where(a => a.COAdate >= startDateInput 
                                     && a.COAdate < endDateInput.AddDays(1) 
                                     && a.materialIdentity.Contains(material)
                                     && a.COAnum.Contains("/STM/IC/")).ToList();
            }
            else
            {
                COAdata = _context.COAArchieveContext
                            .Where(a => a.COAdate >= startDateInput 
                                     && a.COAdate < endDateInput.AddDays(1)
                                     && a.COAnum.Contains("/STM/IC/")).ToList();
            }
        }
        public List<string> GetInspectMaterial()
        {

            if (_context.COAArchieveContext != null && _context.COAArchieveContext.Count() > 0)
            {
                Material = _context.COAArchieveContext.AsEnumerable().DistinctBy(a => a.materialIdentity).ToList();
                materialFormatted = Material.Select(a => a.materialIdentity.Substring(
                    a.materialIdentity.IndexOf('(') + 1,
                    a.materialIdentity.IndexOf(')') - a.materialIdentity.IndexOf('(') - 1
                )).AsEnumerable().Distinct().ToList();
            }
            else
            {
                Material = _context.COAArchieveContext.DistinctBy(a => a.materialIdentity).ToList();
            }

            return materialFormatted;
        }

        public ActionResult OnPostDeleteInspectionArchive(string coanum){
            var test = _context.COAArchieveContext.FirstOrDefault(a => a.COAnum == coanum);

            test.fgActive = "n";

            _context.Update(test);
            _context.SaveChanges();

            Message = "Data Successfully Updated!";

            return Redirect("~/CertificateOfAnalysis/ViewCOA");
        }
    }
}
