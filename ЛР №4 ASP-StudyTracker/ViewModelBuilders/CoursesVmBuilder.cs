using Microsoft.EntityFrameworkCore;
using StudyTracker.Data;
using StudyTracker.Models;
using StudyTracker.Services;
using StudyTracker.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace StudyTracker.ViewModelBuilders
{
    public class CoursesVmBuilder
    {
        private readonly CourseService _courseService;
        private readonly AppDbContext _context;

        public CoursesVmBuilder(CourseService courseService, AppDbContext context)
        {
            _courseService = courseService;
            _context = context;
        }

        public CoursesVm GetCoursesVm()
        {
            var courses = _context.Courses
                .Include(c => c.Administrator)
                .ToList();
            return new CoursesVm(courses);
        }

        public CoursesVm GetCoursesForStudentVm(int studentId)
        {
            var courses = _context.Courses
                .Include(c => c.Administrator)
                .Include(c => c.Students)
                .Where(c => c.Students.Any(s => s.Id == studentId))
                .ToList();
            return new CoursesVm(courses);
        }
    }
}