using Microsoft.EntityFrameworkCore;
using StudyTracker.Data;
using StudyTracker.Models;

namespace StudyTracker.Services
{
    public class CourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        public void AddCourse(Course course)
        {
            _context.Courses.Add(course);
            _context.SaveChanges();
        }

        public void RemoveCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
            }
        }

        public Course GetCourseById(int id)
        {
            return _context.Courses.Find(id);
        }

        public void UpdateCourse(Course updatedCourse)
        {
            var course = _context.Courses.Find(updatedCourse.Id);
            if (course != null)
            {
                course.Name = updatedCourse.Name;
                course.Description = updatedCourse.Description;
                course.ProfessorName = updatedCourse.ProfessorName;
                _context.SaveChanges();
            }
        }

        public List<Course> GetCourses()
        {
            return _context.Courses
                .Include(c => c.Administrator)
                .ToList();
        }

        public List<Course> GetCoursesForStudent(int studentId)
        {
            return _context.Courses
                .Include(c => c.Administrator)
                .Include(c => c.Students)
                .Where(c => c.Students.Any(s => s.Id == studentId))
                .ToList();
        }

        public Course GetCourseByIdWithStudents(int id)
        {
            return _context.Courses
                .Include(c => c.Students)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<User> GetCourseStudents(int courseId)
        {
            return _context.Courses
                .Where(c => c.Id == courseId)
                .SelectMany(c => c.Students)
                .ToList();
        }

        public void AddStudentToCourse(int studentId, int courseId)
        {
            var course = _context.Courses
                .Include(c => c.Students)
                .FirstOrDefault(c => c.Id == courseId);

            var student = _context.Users.Find(studentId);

            if (course != null && student != null && !course.Students.Any(s => s.Id == studentId))
            {
                course.Students.Add(student);
                _context.SaveChanges();
            }
        }

        public void RemoveStudentFromCourse(int studentId, int courseId)
        {
            var course = _context.Courses
                .Include(c => c.Students)
                .FirstOrDefault(c => c.Id == courseId);

            var student = course?.Students.FirstOrDefault(s => s.Id == studentId);

            if (student != null)
            {
                course.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}