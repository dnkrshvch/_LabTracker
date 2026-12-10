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
    public class EditModel(IProductService productService, ICategoryService categoryService) : PageModel
    {
        [BindProperty]
        public Dish Dish { get; set; } = default!;

        [BindProperty]
        public IFormFile? Image { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();
            var response = await productService.GetProductByIdAsync(id.Value);
            if (!response.Success)
                return NotFound();
            Dish = response.Data;
            await LoadCategories();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return Page();
            }
            await productService.UpdateProductAsync(Dish.Id, Dish, Image);
            return RedirectToPage("./Index");
        }

        private async Task LoadCategories()
        {
            var categories = await categoryService.GetCategoryListAsync();
            ViewData["CategoryId"] = new SelectList(categories.Data, "Id", "Name");
        }
    }
}