using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudyTracker.Models
{
    public class Course
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(100)]
        public string ProfessorName { get; set; }

        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public int? AdministratorId { get; set; }

        [ForeignKey("AdministratorId")]
        public User Administrator { get; set; }

        public ICollection<User> Students { get; set; } = new List<User>();
    }
}