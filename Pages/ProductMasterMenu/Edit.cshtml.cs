using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.ProductMasterMenu
{
    public class EditModel : PageModel
    {
        [ViewData]
        public string WarningMessage { get; set; }

        private readonly ReportContext _context;

        public EditModel(ReportContext context)
        {
            _context = context;
        }

        public IList<Report.Models.ProductGroup> ProductModel { get; set; } = default!;

        public ActionResult OnPostProductAdd(string MaterialID, string MaterialGroup, string Desc, string Category, string Group, string Status)
        {

            ProductGroup newData = new ProductGroup();

            newData.MaterialID = MaterialID;
            newData.MaterialGroup = MaterialGroup;
            newData.MaterialDesc = Desc;
            newData.ProductCat = Category;
            newData.Group = Group;
            newData.fgActive = Status;

            _context.ProductGroupContext.Add(newData);
            _context.SaveChanges();

            WarningMessage = "Data sucessfully added!";

            return LocalRedirect("/ProductMasterMenu/Add");
        }
    }
}
