using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.ProductMasterMenu
{
    public class EditModel : PageModel
    {
        [TempData]
        public string WarningMessage { get; set; }

        private readonly ReportContext _context;

        public EditModel(ReportContext context)
        {
            _context = context;
        }

        public IList<Report.Models.ProductGroup> ProductModel { get; set; } = default!;

        public void OnGet()
        {
            if(_context.ProductGroupContext != null)
            {
                ProductModel = _context.ProductGroupContext.ToList();
            }
        }

        public ActionResult OnPostProductEdit(string MaterialID_data, string MaterialGroup, string Description, string Category, string Group, string Status)
        {

            ProductGroup EditData = _context.ProductGroupContext.FirstOrDefault(a => a.MaterialID == MaterialID_data) ?? null;

            if(EditData != null)
            {
                EditData.MaterialGroup = MaterialGroup;
                EditData.MaterialDesc = Description;
                EditData.ProductCat = Category;
                EditData.MaterialGroup = Group;
                EditData.fgActive = Status;

                _context.Update(EditData);
                _context.SaveChanges();

                WarningMessage = "Data Succesfully updated!";
            }
            else //If No data found
            {
                WarningMessage = "No Data";
            }

            return LocalRedirect("/ProductMasterMenu/Edit");
        }
    }
}
