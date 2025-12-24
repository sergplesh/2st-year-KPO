using StudyTracker.Models;
using System;

namespace StudyTracker.Repositories
{
    public class AssignmentRepository
    {
        private List<Assignment> _assignments;

        public AssignmentRepository()
        {
            _assignments = new List<Assignment>();
        }

        public List<Assignment> GetAssignmentsByCourseId(int courseId)
        {
            return _assignments.Where(a => a.CourseId == courseId).ToList();
        }

        public void AddAssignment(Assignment assignment)
        {
            _assignments.Add(assignment);
        }

        public void RemoveAssignment(int id)
        {
            var assignment = _assignments.Single(a => a.Id == id);
            _assignments.Remove(assignment);
        }

        public Assignment GetAssignmentById(int id)
        {
            return _assignments.FirstOrDefault(a => a.Id == id);
        }
        public void UpdateAssignment(Assignment updatedAssignment)
        {
            var assignment = _assignments.FirstOrDefault(a => a.Id == updatedAssignment.Id);
            if (assignment != null)
            {
                assignment.Title = updatedAssignment.Title;
                assignment.Description = updatedAssignment.Description;
                assignment.Deadline = updatedAssignment.Deadline;
                assignment.Status = updatedAssignment.Status;
            }
        }
    }
}