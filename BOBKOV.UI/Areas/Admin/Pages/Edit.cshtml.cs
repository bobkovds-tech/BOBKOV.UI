using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using BOBKOV.UI.Services;
using Azure;

namespace BOBKOV.UI.Areas.Admin.Pages
{
    public class EditModel(IProductService productService, ICategoryService categoryService) : PageModel
    {
        //private readonly BOBKOV.API.Data.AppDbContext _context;

        //public EditModel(BOBKOV.API.Data.AppDbContext context)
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

            //var dish =  await _context.Dishes.FirstOrDefaultAsync(m => m.Id == id);
            var response = await productService.GetProductByIdAsync(id.Value);

            if (!response.Success)
            {
                return NotFound(response.ErrorMessage);
            }
            Dish = response.Data;

            var categoryListData = await categoryService.GetCategoryListAsync();
            ViewData["CategoryId"] = new SelectList(categoryListData.Data, "Id", "Name");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await productService.UpdateProductAsync(Dish.Id, Dish, null);

            //_context.Attach(Dish).State = EntityState.Modified;

            //try
            //{
            //    await _context.SaveChangesAsync();
            //}
            //catch (DbUpdateConcurrencyException)
            //{
            //    if (!DishExists(Dish.Id))
            //    {
            //        return NotFound();
            //    }
            //    else
            //    {
            //        throw;
            //    }
            //}

            return RedirectToPage("./Index");
        }

        //private bool DishExists(int id)
        //{
        //    return _context.Dishes.Any(e => e.Id == id);
        //}
    }
}
