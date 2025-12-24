using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyTracker.Models;
using StudyTracker.Services;
using StudyTracker.ViewModelBuilders;
using StudyTracker.ViewModels;
using System.Security.Claims;

namespace StudyTracker.Controllers
{
    public class AssignmentController : Controller
    {
        private readonly AssignmentService _assignmentService;
        private readonly AssignmentsVmBuilder _assignmentsVmBuilder;
        private readonly CourseService _courseService;
        private readonly ReportService _reportService;

        public AssignmentController(
            AssignmentService assignmentService,
            AssignmentsVmBuilder assignmentsVmBuilder,
            CourseService courseService,
            ReportService reportService)
        {
            _assignmentService = assignmentService;
            _assignmentsVmBuilder = assignmentsVmBuilder;
            _courseService = courseService;
            _reportService = reportService;
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult Create(int courseId)
        {
            var course = _courseService.GetCourseById(courseId);
            if (course == null)
            {
                return NotFound();
            }

            var assignmentVm = new AssignmentVm { CourseId = courseId };
            return View(assignmentVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AssignmentVm assignmentVm)
        {
            if (ModelState.IsValid)
            {
                var assignment = new Assignment
                {
                    // Не устанавливаем Id - он сгенерируется автоматически
                    Title = assignmentVm.Title,
                    Description = assignmentVm.Description,
                    Deadline = assignmentVm.Deadline,
                    Status = assignmentVm.Status,
                    CourseId = assignmentVm.CourseId
                };

                _assignmentService.AddAssignment(assignment);
                return RedirectToAction(nameof(Index), new { courseId = assignmentVm.CourseId });
            }
            return View(assignmentVm);
        }

        public IActionResult Edit(int id)
        {
            var assignment = _assignmentService.GetAssignmentById(id);
            if (assignment == null)
            {
                return NotFound();
            }

            var assignmentVm = new AssignmentVm(assignment);
            return View(assignmentVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AssignmentVm assignmentVm)
        {
            if (id != assignmentVm.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var assignment = new Assignment(
                    //id: assignmentVm.Id,
                    title: assignmentVm.Title,
                    description: assignmentVm.Description,
                    deadline: assignmentVm.Deadline,
                    status: assignmentVm.Status,
                    courseId: assignmentVm.CourseId
                );

                _assignmentService.UpdateAssignment(assignment);
                return RedirectToAction(nameof(Index), new { courseId = assignmentVm.CourseId });
            }
            return View(assignmentVm);
        }

        public IActionResult Delete(int id)
        {
            var assignment = _assignmentService.GetAssignmentById(id);
            if (assignment == null)
            {
                return NotFound();
            }

            _assignmentService.RemoveAssignment(id);
            return RedirectToAction(nameof(Index), new { courseId = assignment.CourseId });
        }

        public IActionResult Index(int courseId, AssignmentStatus? status = null, string sortOrder = "default")
        {
            var isAdmin = User.IsInRole("Administrator");
            var assignments = _assignmentService.GetFilteredAssignments(courseId, status, sortOrder, isAdmin);

            var course = _courseService.GetCourseById(courseId);
            if (course == null) return NotFound();

            var assignmentsVm = new AssignmentsVm(assignments, courseId, course.Name, status, sortOrder);
            return View(assignmentsVm);
        }

        [HttpPost]
        public IActionResult ChangeStatus(int id, AssignmentStatus newStatus)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var isAdmin = User.IsInRole("Administrator");
            var assignment = _assignmentService.GetAssignmentById(id);

            if (assignment == null)
            {
                return NotFound();
            }

            if (isAdmin)
            {
                // Для администратора меняем основной статус
                assignment.Status = newStatus;
                _assignmentService.UpdateAssignment(assignment);
            }
            else
            {
                // Для студента обновляем персональный статус
                _assignmentService.UpdateUserAssignmentStatus(userId, id, newStatus);
            }

            return RedirectToAction(nameof(Index), new { courseId = assignment.CourseId });
        }

        [HttpGet]
        public IActionResult DownloadCourseReport(int courseId, string format)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            byte[] fileContents;
            string contentType;
            string fileName;

            if (format.ToLower() == "xlsx")
            {
                fileContents = _reportService.GenerateStudentCourseReport(courseId, userId);
                contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                fileName = $"Course_{courseId}_Assignments.xlsx";
            }
            else
            {
                fileContents = _reportService.GenerateStudentCourseWordReport(courseId, userId);
                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                fileName = $"Course_{courseId}_Assignments.docx";
            }

            return File(fileContents, contentType, fileName);
        }
    }
}