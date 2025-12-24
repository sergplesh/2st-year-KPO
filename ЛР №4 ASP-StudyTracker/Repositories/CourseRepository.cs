using StudyTracker.Models;

namespace StudyTracker.Repositories
{
    public class CourseRepository
    {
        private List<Course> _courses;

        public CourseRepository()
        {
            SetDefaultCourses();
        }

        public void SetDefaultCourses()
        {
            //var course1 = new Course(id: 1, "Math", "some description", "Ivanov");
            //var course2 = new Course(id: 2, "History", "world history", "Petrov");
            //var course3 = new Course(id: 3, "Computer Science", description: null, "Sidorov");

            //_courses = new List<Course>() { course1, course2, course3 };
        }

        public List<Course> GetCourses()
        {
            return _courses;
        }

        public void AddCourse(Course course)
        {
            _courses.Add(course);
        }

        public void RemoveCourse(int id)
        {
            var course = _courses.Single(c => c.Id == id);
            _courses.Remove(course);
        }

        public Course GetCourseById(int id)
        {
            return _courses.FirstOrDefault(c => c.Id == id);
        }

        public void UpdateCourse(Course updatedCourse)
        {
            var course = _courses.FirstOrDefault(c => c.Id == updatedCourse.Id);
            if (course != null)
            {
                course.Name = updatedCourse.Name;
                course.Description = updatedCourse.Description;
                course.ProfessorName = updatedCourse.ProfessorName;
            }
        }
    }
}