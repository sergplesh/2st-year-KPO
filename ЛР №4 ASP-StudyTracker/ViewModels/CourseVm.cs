using StudyTracker.Models;

namespace StudyTracker.ViewModels
{
    public class CourseVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string ProfessorName { get; set; }

        public CourseVm(Course course)
        {
            this.Id = course.Id;
            this.Name = course.Name;
            this.Description = course.Description;
            this.ProfessorName = course.ProfessorName;
        }

        public CourseVm() { }
    }
}