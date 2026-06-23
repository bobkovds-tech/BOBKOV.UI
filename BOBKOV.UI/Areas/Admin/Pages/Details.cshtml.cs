using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BOBKOV.UI.Services;

namespace BOBKOV.UI.Areas.Admin.Pages
{
    public class DetailsModel(IProductService productService) : PageModel
    {
        //private readonly BOBKOV.API.Data.AppDbContext _context;

        //public DetailsModel(BOBKOV.API.Data.AppDbContext context)
        //{
        //    _context = context;
        //}

        public Dish Dish { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var dish = await _context.Dishes.FirstOrDefaultAsync(m => m.Id == id);
            var response = await productService.GetProductByIdAsync(id.Value);

            if (!response.Success)
            {
                return NotFound();
            }
            else
            {
                Dish = response.Data;
            }
            return Page();
        }
    }
}
