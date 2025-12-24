using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs
{
    public class TodoItemDTO
    {
        public long Id { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsComplete { get; set; }

        [Required]
        public long CategoryId { get; set; }

        // Делаем поле необязательным для ввода
        public string? CategoryTitle { get; set; }
    }
}
