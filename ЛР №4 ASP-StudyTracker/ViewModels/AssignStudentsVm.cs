using System.Collections.Generic;
using StudyTracker.Models;

namespace StudyTracker.ViewModels
{
    public class AssignStudentsVm
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public List<StudentSelectionVm> AllStudents { get; set; } = new();
    }
}