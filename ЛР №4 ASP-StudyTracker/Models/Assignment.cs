using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudyTracker.Models
{
    public enum AssignmentStatus
    {
        NotStarted,
        InProgress,
        Completed
    }

    public class Assignment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        public AssignmentStatus Status { get; set; }

        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public ICollection<UserAssignment> UserAssignments { get; set; } = new List<UserAssignment>();

        // Конструктор по умолчанию (необходим для EF Core)
        public Assignment() { }

        // Опционально: конструктор с параметрами для удобства
        public Assignment(string title, string? description, DateTime deadline,
                        AssignmentStatus status, int courseId)
        {
            Title = title;
            Description = description;
            Deadline = deadline;
            Status = status;
            CourseId = courseId;
        }
    }
}