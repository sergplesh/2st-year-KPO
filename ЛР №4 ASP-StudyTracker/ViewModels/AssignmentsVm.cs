using StudyTracker.Models;
using System.Collections.Generic;

namespace StudyTracker.ViewModels
{
    public class AssignmentsVm
    {
        public List<Assignment> Assignments { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public AssignmentStatus? SelectedStatus { get; set; }
        public string SortOrder { get; set; }

        public Dictionary<string, string> SortOptions { get; } = new()
        {
            ["default"] = "No Sorting",
            ["asc"] = "Deadline (Ascending)",
            ["desc"] = "Deadline (Descending)"
        };

        public AssignmentsVm(List<Assignment> assignments, int courseId,
                           string courseName, AssignmentStatus? status, string sortOrder)
        {
            Assignments = assignments;
            CourseId = courseId;
            CourseName = courseName;
            SelectedStatus = status;
            SortOrder = sortOrder;
        }
    }
}