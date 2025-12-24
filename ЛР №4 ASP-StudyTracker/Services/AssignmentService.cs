using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using StudyTracker.Data;
using StudyTracker.Models;
using System.Security.Claims;

namespace StudyTracker.Services
{
    public class AssignmentService
    {
        private readonly AppDbContext _context;

        public AssignmentService(AppDbContext context)
        {
            _context = context;
        }
        public List<Assignment> GetAssignmentsByCourseId(int courseId, string sortOrder = "")
        {
            var query = _context.Assignments
                .Where(a => a.CourseId == courseId)
                .AsQueryable();

            switch (sortOrder)
            {
                case "asc":
                    query = query.OrderBy(a => a.Deadline);
                    break;
                case "desc":
                    query = query.OrderByDescending(a => a.Deadline);
                    break;
                case "": // Без сортировки
                default:
                    break;
            }

            return query.ToList();
        }

        public void AddAssignment(Assignment assignment)
        {
            _context.Assignments.Add(assignment);
            _context.SaveChanges();
        }

        public void RemoveAssignment(int id)
        {
            var assignment = _context.Assignments.Find(id);
            if (assignment != null)
            {
                _context.Assignments.Remove(assignment);
                _context.SaveChanges();
            }
        }

        public Assignment GetAssignmentById(int id)
        {
            return _context.Assignments.Find(id);
        }

        public void UpdateAssignment(Assignment updatedAssignment)
        {
            var assignment = _context.Assignments.Find(updatedAssignment.Id);
            if (assignment != null)
            {
                assignment.Title = updatedAssignment.Title;
                assignment.Description = updatedAssignment.Description;
                assignment.Deadline = updatedAssignment.Deadline;
                assignment.Status = updatedAssignment.Status;
                _context.SaveChanges();
            }
        }

        public Assignment GetAssignmentForStudent(int assignmentId, int studentId)
        {
            return _context.Assignments
                .Include(a => a.UserAssignments)
                .FirstOrDefault(a => a.Id == assignmentId &&
                                   (a.Course.AdministratorId == studentId ||
                                    a.Course.Students.Any(s => s.Id == studentId)));
        }

        public void UpdateAssignmentStatusForStudent(int assignmentId, int studentId, AssignmentStatus status)
        {
            var userAssignment = _context.UserAssignments
                .FirstOrDefault(ua => ua.AssignmentId == assignmentId && ua.UserId == studentId);

            if (userAssignment == null)
            {
                userAssignment = new UserAssignment
                {
                    UserId = studentId,
                    AssignmentId = assignmentId,
                    Status = status
                };
                _context.UserAssignments.Add(userAssignment);
            }
            else
            {
                userAssignment.Status = status;
            }

            _context.SaveChanges();
        }

        public AssignmentStatus? GetAssignmentStatusForStudent(int assignmentId, int studentId)
        {
            return _context.UserAssignments
                .Where(ua => ua.AssignmentId == assignmentId && ua.UserId == studentId)
                .Select(ua => (AssignmentStatus?)ua.Status)
                .FirstOrDefault();
        }

        public void UpdateUserAssignmentStatus(int userId, int assignmentId, AssignmentStatus status)
        {
            var userAssignment = _context.UserAssignments
                .FirstOrDefault(ua => ua.UserId == userId && ua.AssignmentId == assignmentId);

            if (userAssignment == null)
            {
                userAssignment = new UserAssignment
                {
                    UserId = userId,
                    AssignmentId = assignmentId,
                    Status = status
                };
                _context.UserAssignments.Add(userAssignment);
            }
            else
            {
                userAssignment.Status = status;
            }

            _context.SaveChanges();
        }

        public AssignmentStatus? GetUserAssignmentStatus(int userId, int assignmentId)
        {
            return _context.UserAssignments
                .Where(ua => ua.UserId == userId && ua.AssignmentId == assignmentId)
                .Select(ua => (AssignmentStatus?)ua.Status)
                .FirstOrDefault();
        }

        public List<Assignment> GetFilteredAssignments(int courseId, AssignmentStatus? status, string sortOrder, bool isAdmin)
        {
            var query = _context.Assignments
                .Where(a => a.CourseId == courseId)
                .AsQueryable();

            if (status.HasValue && isAdmin)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            switch (sortOrder.ToLower())
            {
                case "asc": query = query.OrderBy(a => a.Deadline); break;
                case "desc": query = query.OrderByDescending(a => a.Deadline); break;
                default: break;
            }

            return query.ToList();
        }
    }
}