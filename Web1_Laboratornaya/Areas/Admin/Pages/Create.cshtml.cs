using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web1_Laboratornaya.Domain.Entities;
using Web1_Laboratornaya.Services.CategoryService;
using Web1_Laboratornaya.Services.ProductService;

namespace Web1_Laboratornaya.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class CreateModel(ICategoryService categoryService, IProductService productService) : PageModel
    {
        public async Task<IActionResult> OnGet()
        {
            await LoadCategories();
            return Page();
        }

        [BindProperty]
        public Dish Dish { get; set; } = default!;

        [BindProperty]
        public IFormFile? Image { get; set; }

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return Page();
            }

            await productService.CreateProductAsync(Dish, Image);

            return RedirectToPage("./Index");
        }

        private async Task LoadCategories()
        {
            var categoryListData = await categoryService.GetCategoryListAsync();
            ViewData["CategoryId"] = new SelectList(categoryListData.Data, "Id", "Name");
        }
    }
}