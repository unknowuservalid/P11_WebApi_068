using HelpdeskApi.Data;
using HelpdeskApi.Dtos;
using HelpdeskApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<List<Category>>> GetAll()
        {
            List<Category> categories = await _context.Categories
                .OrderBy(c => c.Id)
                .ToListAsync();

            return Ok(categories);
        }

        // Tugas e -> POST: api/categories
        [HttpPost]
        public async Task<ActionResult<Category>> Create([FromBody] CreateCategoryDto dto)
        {
            string categoryName = dto.Name.Trim();

            bool exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == categoryName.ToLower());

            if (exists)
            {
                return Conflict(new { message = $"Kategori '{categoryName}' sudah ada." });
            }

            Category category = new Category
            {
                Name = categoryName
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Created($"/api/categories/{category.Id}", category);
        }
    }
}