using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly TodoContext _context;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(TodoContext context, ILogger<CategoriesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpPost]
        public async Task<ActionResult<ItemCategory>> PostCategory([FromBody] CategoryCreateDto categoryDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(categoryDto.Title))
                {
                    return BadRequest(new
                    {
                        Message = "Название категории обязательно",
                        Errors = new[] { "Поле Title не может быть пустым" }
                    });
                }

                // Проверка уникальности
                if (await _context.ItemCategories
                    .AnyAsync(c => c.UserId == GetCurrentUserId() &&
                                 c.Title.ToLower() == categoryDto.Title.ToLower()))
                {
                    return BadRequest(new
                    {
                        Message = "Категория с таким названием уже существует",
                        Errors = new[] { "Title must be unique" }
                    });
                }

                var category = new ItemCategory
                {
                    Title = categoryDto.Title,
                    UserId = GetCurrentUserId()
                };

                _context.ItemCategories.Add(category);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                return StatusCode(500, new
                {
                    Message = "Ошибка при создании категории",
                    Details = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemCategory>>> GetCategories()
        {
            return await _context.ItemCategories
                .Where(c => c.UserId == GetCurrentUserId())
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ItemCategory>> GetCategory(long id)
        {
            var category = await _context.ItemCategories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == GetCurrentUserId());

            if (category == null) return NotFound();

            return category;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(long id, [FromBody] CategoryUpdateDto categoryDto)
        {
            if (id != categoryDto.Id)
            {
                return BadRequest(new { Message = "Несоответствие ID" });
            }

            var existingCategory = await _context.ItemCategories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == GetCurrentUserId());

            if (existingCategory == null)
            {
                return NotFound(new { Message = "Категория не найдена" });
            }

            // Проверка уникальности названия
            if (await _context.ItemCategories
                .AnyAsync(c => c.Id != id &&
                             c.UserId == GetCurrentUserId() &&
                             c.Title.ToLower() == categoryDto.Title.ToLower()))
            {
                return BadRequest(new
                {
                    Message = "Категория с таким названием уже существует",
                    Errors = new[] { "Title must be unique" }
                });
            }

            existingCategory.Title = categoryDto.Title;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(long id)
        {
            var category = await _context.ItemCategories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == GetCurrentUserId());

            if (category == null) return NotFound();

            // Удаляем связанные задачи
            var tasks = await _context.TodoItems
                .Where(t => t.CategoryId == id && t.UserId == GetCurrentUserId())
                .ToListAsync();

            _context.TodoItems.RemoveRange(tasks);
            _context.ItemCategories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CategoryExists(long id)
        {
            return _context.ItemCategories.Any(e => e.Id == id && e.UserId == GetCurrentUserId());
        }
    }

    public class CategoryCreateDto
    {
        [Required]
        [StringLength(50)]
        public string Title { get; set; }
    }

    public class CategoryUpdateDto
    {
        public long Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Title { get; set; }
    }
}