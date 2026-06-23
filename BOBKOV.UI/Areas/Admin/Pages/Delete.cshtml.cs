using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BOBKOV.UI.Services;

namespace BOBKOV.UI.Areas.Admin.Pages
{
    public class DeleteModel(IProductService productService) : PageModel
    {
        //private readonly BOBKOV.API.Data.AppDbContext _context;

        //public DeleteModel(BOBKOV.API.Data.AppDbContext context)
        //{
        //    _context = context;
        //}

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var result = await productService.GetProductByIdAsync(id.Value); //var dish = await _context.Dishes.FirstOrDefaultAsync(m => m.Id == id);

            if (!result.Success)
            {
                return NotFound();
            }
            else
            {
                Dish = result.Data;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await productService.DeleteProductAsync(id.Value);

            //var dish = await _context.Dishes.FindAsync(id);
            //if (dish != null)
            //{
            //    Dish = dish;
            //    _context.Dishes.Remove(Dish);
            //    await _context.SaveChangesAsync();
            //}

            return RedirectToPage("./Index");
        }
    }
}
