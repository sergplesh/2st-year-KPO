using StudyTracker.Data;
using StudyTracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace StudyTracker.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(AppDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public User Authenticate(string email, string password)
        {
            var user = _context.Users.SingleOrDefault(u => u.Email == email);
            if (user == null || !_passwordHasher.VerifyPassword(user.PasswordHash, password))
                return null;

            return user;
        }

        public User GetById(int id)
        {
            return _context.Users.Find(id);
        }

        public User Create(User user, string password)
        {
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                throw new Exception("User with this email already exists");
            }

            user.PasswordHash = _passwordHasher.HashPassword(password);
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }


        public List<User> GetStudents()
        {
            return _context.Users.Where(u => u.Role == UserRole.Student).ToList();
        }

        public List<User> GetStudentsByCourse(int courseId)
        {
            return _context.Users
                .Where(u => u.Role == UserRole.Student && u.Courses.Any(c => c.Id == courseId))
                .ToList();
        }

        public void AssignCourseToStudent(int studentId, int courseId)
        {
            var student = _context.Users.Include(u => u.Courses).FirstOrDefault(u => u.Id == studentId);
            var course = _context.Courses.Find(courseId);

            if (student != null && course != null && !student.Courses.Any(c => c.Id == courseId))
            {
                student.Courses.Add(course);
                _context.SaveChanges();
            }
        }

        public void RemoveStudentFromCourse(int studentId, int courseId)
        {
            var student = _context.Users.Include(u => u.Courses).FirstOrDefault(u => u.Id == studentId);
            var course = student?.Courses.FirstOrDefault(c => c.Id == courseId);

            if (course != null)
            {
                student.Courses.Remove(course);
                _context.SaveChanges();
            }
        }

        public List<User> GetAllStudents()
        {
            return _context.Users
                .Where(u => u.Role == UserRole.Student)
                .OrderBy(u => u.Name)
                .ToList();
        }
    }
}