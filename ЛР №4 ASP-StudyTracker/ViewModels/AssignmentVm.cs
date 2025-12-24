using System;
using System.ComponentModel.DataAnnotations;
using StudyTracker.Attributes;
using StudyTracker.Models;

namespace StudyTracker.ViewModels
{
    public class AssignmentVm
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Deadline is required")]
        [FutureDate(ErrorMessage = "Deadline must be in the future")]
        public DateTime Deadline { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public AssignmentStatus Status { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public int CourseId { get; set; }

        public AssignmentVm() { }

        public AssignmentVm(Assignment assignment)
        {
            Id = assignment.Id;
            Title = assignment.Title;
            Description = assignment.Description;
            Deadline = assignment.Deadline;
            Status = assignment.Status;
            CourseId = assignment.CourseId;
        }
    }
}