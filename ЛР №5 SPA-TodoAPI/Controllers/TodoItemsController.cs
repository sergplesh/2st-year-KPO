using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemsController : ControllerBase
    {
        private readonly TodoContext _context;

        public TodoItemsController(TodoContext context)
        {
            _context = context;
        }

        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet("ByCategory/{categoryId}")]
        public async Task<ActionResult<IEnumerable<TodoItemDTO>>> GetTodoItemsByCategory(long categoryId)
        {
            // Проверяем принадлежность категории пользователю
            if (!await _context.ItemCategories
                .AnyAsync(c => c.Id == categoryId && c.UserId == GetCurrentUserId()))
            {
                return BadRequest("Category doesn't exist or doesn't belong to user");
            }

            return await _context.TodoItems
                .Where(t => t.CategoryId == categoryId && t.UserId == GetCurrentUserId())
                .Include(t => t.Category)
                .Select(t => new TodoItemDTO
                {
                    Id = t.Id,
                    Name = t.Name,
                    IsComplete = t.IsComplete,
                    CategoryId = t.CategoryId,
                    CategoryTitle = t.Category.Title
                })
                .ToListAsync();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItemDTO>>> GetTodoItems(bool? isComplete = null)
        {
            IQueryable<TodoItem> query = _context.TodoItems
                .Include(t => t.Category)
                .Where(t => t.UserId == GetCurrentUserId());

            if (isComplete.HasValue)
                query = query.Where(t => t.IsComplete == isComplete.Value);

            return await query
                .Select(t => new TodoItemDTO
                {
                    Id = t.Id,
                    Name = t.Name,
                    IsComplete = t.IsComplete,
                    CategoryId = t.CategoryId,
                    CategoryTitle = t.Category.Title
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemDTO>> GetTodoItem(long id)
        {
            var todoItem = await _context.TodoItems
                .Include(t => t.Category)
                .Where(t => t.Id == id && t.UserId == GetCurrentUserId())
                .Select(t => new TodoItemDTO
                {
                    Id = t.Id,
                    Name = t.Name,
                    IsComplete = t.IsComplete,
                    CategoryId = t.CategoryId,
                    CategoryTitle = t.Category.Title
                })
                .FirstOrDefaultAsync();

            if (todoItem == null) return NotFound();

            return todoItem;
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemDTO>> PostTodoItem(TodoItemDTO todoItemDTO)
        {
            // Проверка категории
            if (!await _context.ItemCategories
                .AnyAsync(c => c.Id == todoItemDTO.CategoryId && c.UserId == GetCurrentUserId()))
            {
                return BadRequest("Invalid category");
            }

            var todoItem = new TodoItem
            {
                Name = todoItemDTO.Name,
                IsComplete = todoItemDTO.IsComplete,
                CategoryId = todoItemDTO.CategoryId,
                UserId = GetCurrentUserId()
            };

            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            await _context.Entry(todoItem).Reference(t => t.Category).LoadAsync();

            return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, new TodoItemDTO
            {
                Id = todoItem.Id,
                Name = todoItem.Name,
                IsComplete = todoItem.IsComplete,
                CategoryId = todoItem.CategoryId,
                CategoryTitle = todoItem.Category.Title
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTodoItem(long id, TodoItemDTO todoItemDTO)
        {
            if (id != todoItemDTO.Id) return BadRequest("ID mismatch");

            var todoItem = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == GetCurrentUserId());

            if (todoItem == null) return NotFound();

            // Проверка категории
            if (!await _context.ItemCategories
                .AnyAsync(c => c.Id == todoItemDTO.CategoryId && c.UserId == GetCurrentUserId()))
            {
                return BadRequest("Invalid category");
            }

            todoItem.Name = todoItemDTO.Name;
            todoItem.IsComplete = todoItemDTO.IsComplete;
            todoItem.CategoryId = todoItemDTO.CategoryId;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoItemExists(id)) return NotFound();
                else throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoItem(long id)
        {
            var todoItem = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == GetCurrentUserId());

            if (todoItem == null) return NotFound();

            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TodoItemExists(long id)
        {
            return _context.TodoItems.Any(e => e.Id == id && e.UserId == GetCurrentUserId());
        }
    }
}