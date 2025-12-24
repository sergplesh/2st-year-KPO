using Microsoft.AspNetCore.Mvc;
using StudyTracker.Models;
using StudyTracker.Services;
using StudyTracker.ViewModelBuilders;
using StudyTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace StudyTracker.Controllers
{
    [Authorize]
    public class CourseController : Controller
    {
        private readonly CourseService _courseService;
        private readonly CoursesVmBuilder _coursesVmBuilder;
        private readonly UserService _userService;
        private readonly ReportService _reportService;
        public CourseController(
            CourseService courseService,
            CoursesVmBuilder coursesVmBuilder,
            UserService userService,
            ReportService reportService)
        {
            _courseService = courseService;
            _coursesVmBuilder = coursesVmBuilder;
            _userService = userService;
            _reportService = reportService;
        }

        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userRole == UserRole.Administrator.ToString())
            {
                var coursesVm = _coursesVmBuilder.GetCoursesVm();
                return View(coursesVm);
            }
            else
            {
                var studentCoursesVm = _coursesVmBuilder.GetCoursesForStudentVm(userId);
                return View("Index", studentCoursesVm);
            }
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult Edit(int id)
        {
            var course = _courseService.GetCourseById(id);
            if (course == null)
            {
                return NotFound();
            }

            var courseVm = new CourseVm(course);
            return View(courseVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public IActionResult Edit(int id, CourseVm courseVm)
        {
            if (id != courseVm.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var course = new Course
                {
                    Id = courseVm.Id,
                    Name = courseVm.Name,
                    Description = courseVm.Description,
                    ProfessorName = courseVm.ProfessorName,
                    AdministratorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                };

                _courseService.UpdateCourse(course);
                return RedirectToAction(nameof(Index));
            }
            return View(courseVm);
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult Delete(int id)
        {
            _courseService.RemoveCourse(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public IActionResult Create(CourseVm courseVm)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var course = new Course
                {
                    Name = courseVm.Name,
                    Description = courseVm.Description,
                    ProfessorName = courseVm.ProfessorName,
                    AdministratorId = userId
                };

                _courseService.AddCourse(course);
                return RedirectToAction(nameof(Index));
            }
            return View(courseVm);
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult AssignStudents(int id)
        {
            var course = _courseService.GetCourseByIdWithStudents(id);
            if (course == null) return NotFound();

            var allStudents = _userService.GetAllStudents();
            var vm = new AssignStudentsVm
            {
                CourseId = course.Id,
                CourseName = course.Name,
                AllStudents = allStudents.Select(s => new StudentSelectionVm
                {
                    StudentId = s.Id,
                    StudentName = s.Name,
                    IsSelected = course.Students.Any(st => st.Id == s.Id)
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult AssignStudents(AssignStudentsVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Получаем текущих студентов курса
                var currentStudents = _courseService.GetCourseStudents(model.CourseId);
                var currentStudentIds = currentStudents.Select(s => s.Id).ToList();

                // Определяем изменения
                var selectedStudentIds = model.AllStudents
                    .Where(s => s.IsSelected)
                    .Select(s => s.StudentId)
                    .ToList();

                // Студенты для добавления
                var studentsToAdd = selectedStudentIds.Except(currentStudentIds);
                foreach (var studentId in studentsToAdd)
                {
                    _courseService.AddStudentToCourse(studentId, model.CourseId);
                }

                // Студенты для удаления
                var studentsToRemove = currentStudentIds.Except(selectedStudentIds);
                foreach (var studentId in studentsToRemove)
                {
                    _courseService.RemoveStudentFromCourse(studentId, model.CourseId);
                }

                TempData["SuccessMessage"] = "Student assignments updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating student assignments: {ex.Message}");
                return View(model);
            }
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public IActionResult DownloadOverdueReport(string format)
        {
            byte[] fileContents;
            string contentType;
            string fileName;

            if (format.ToLower() == "xlsx")
            {
                fileContents = _reportService.GenerateAdminOverdueReport();
                contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                fileName = "Overdue_Assignments.xlsx";
            }
            else
            {
                fileContents = _reportService.GenerateAdminOverdueWordReport();
                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                fileName = "Overdue_Assignments.docx";
            }

            return File(fileContents, contentType, fileName);
        }
    }
}