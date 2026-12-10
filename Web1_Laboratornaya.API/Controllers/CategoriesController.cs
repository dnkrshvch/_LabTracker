using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web1_Laboratornaya.API.Data;
using Web1_Laboratornaya.Domain.Entities;
using Web1_Laboratornaya.Domain.Models;

namespace GR50322.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<ResponseData<IEnumerable<Category>>>> GetCategories()
        {
            var response = new ResponseData<IEnumerable<Category>>
            {
                Data = await _context.Categories.ToListAsync()
            };
            return response;
        }
    }
}