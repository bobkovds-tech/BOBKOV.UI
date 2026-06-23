using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using BOBKOV.UI.Services;

namespace BOBKOV.UI.Areas.Admin.Pages
{
    public class CreateModel(ICategoryService categoryService, IProductService productService) : PageModel
    {
        //private readonly BOBKOV.API.Data.AppDbContext _context;

        //public CreateModel(BOBKOV.API.Data.AppDbContext context)
        //{
        //    _context = context;
        //}

        public async Task<IActionResult> OnGetAsync()
        {
            var categoryListData = await categoryService.GetCategoryListAsync();
            ViewData["CategoryId"] = new SelectList(categoryListData.Data, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        [BindProperty]
        public IFormFile? Image { get; set; }

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        await productService.CreateProductAsync(Dish, Image);
        //_context.Dishes.Add(Dish);
        //await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
        }
    }
}
