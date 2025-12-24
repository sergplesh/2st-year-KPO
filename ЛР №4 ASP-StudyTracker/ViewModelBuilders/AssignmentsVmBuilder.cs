using StudyTracker.Models;
using StudyTracker.Services;
using StudyTracker.ViewModels;
using System.Linq;

namespace StudyTracker.ViewModelBuilders
{
    public class AssignmentsVmBuilder
    {
        private readonly AssignmentService _assignmentService;
        private readonly CourseService _courseService;

        public AssignmentsVmBuilder(AssignmentService assignmentService, CourseService courseService)
        {
            _assignmentService = assignmentService;
            _courseService = courseService;
        }

        public AssignmentsVm GetAssignmentsVm(int courseId, AssignmentStatus? statusFilter = null, string sortOrder = null)
        {
            // Нормализуем sortOrder
            var normalizedSortOrder = sortOrder ?? "";
            var assignments = _assignmentService.GetAssignmentsByCourseId(courseId, normalizedSortOrder);

            if (statusFilter.HasValue)
            {
                assignments = assignments.Where(a => a.Status == statusFilter.Value).ToList();
            }

            var course = _courseService.GetCourseById(courseId);
            return new AssignmentsVm(assignments, courseId, course?.Name ?? "Unknown Course",
                                  statusFilter, normalizedSortOrder);
        }
    }
}