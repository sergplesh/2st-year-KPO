using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudyTracker.Models
{
    public class UserAssignment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }
        public int AssignmentId { get; set; }
        public AssignmentStatus Status { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("AssignmentId")]
        public Assignment Assignment { get; set; }
    }
}