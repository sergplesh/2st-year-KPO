using System.Data;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using StudyTracker.Data;
using StudyTracker.Models;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StudyTracker.Services
{
    public class ReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        // Генерация Excel отчета для студента (все задания по курсу)
        public byte[] GenerateStudentCourseReport(int courseId, int studentId)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Assignments");

                // Заголовки
                worksheet.Cell(1, 1).Value = "Title";
                worksheet.Cell(1, 2).Value = "Description";
                worksheet.Cell(1, 3).Value = "Deadline";
                worksheet.Cell(1, 4).Value = "Status";
                worksheet.Cell(1, 5).Value = "Days Left";

                // Получаем данные
                var assignments = _context.Assignments
                    .Where(a => a.CourseId == courseId)
                    .ToList();

                var userAssignments = _context.UserAssignments
                    .Where(ua => ua.UserId == studentId)
                    .ToDictionary(ua => ua.AssignmentId);

                // Заполняем данные
                int row = 2;
                foreach (var assignment in assignments)
                {
                    var status = userAssignments.TryGetValue(assignment.Id, out var ua)
                        ? ua.Status
                        : assignment.Status;

                    worksheet.Cell(row, 1).Value = assignment.Title;
                    worksheet.Cell(row, 2).Value = assignment.Description;
                    worksheet.Cell(row, 3).Value = assignment.Deadline;
                    worksheet.Cell(row, 4).Value = status.ToString();
                    worksheet.Cell(row, 5).Value = (assignment.Deadline - DateTime.Now).Days;

                    row++;
                }

                // Форматирование
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        // Генерация Word отчета для студента (все задания по курсу)
        public byte[] GenerateStudentCourseWordReport(int courseId, int studentId)
        {
            using (var stream = new MemoryStream())
            {
                using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
                {
                    var mainPart = document.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    var body = mainPart.Document.AppendChild(new Body());

                    // Заголовок
                    var title = body.AppendChild(new Paragraph());
                    var run = title.AppendChild(new Run());
                    run.AppendChild(new Text($"Assignments Report for Course {courseId}"));
                    run.RunProperties = new RunProperties(new Bold());

                    // Таблица с заданиями
                    var table = body.AppendChild(new Table());

                    // Заголовки таблицы
                    var headerRow = table.AppendChild(new TableRow());
                    AddTableCell(headerRow, "Title", true);
                    AddTableCell(headerRow, "Description", true);
                    AddTableCell(headerRow, "Deadline", true);
                    AddTableCell(headerRow, "Status", true);
                    AddTableCell(headerRow, "Days Left", true);

                    // Получаем данные
                    var assignments = _context.Assignments
                        .Where(a => a.CourseId == courseId)
                        .ToList();

                    var userAssignments = _context.UserAssignments
                        .Where(ua => ua.UserId == studentId)
                        .ToDictionary(ua => ua.AssignmentId);

                    // Заполняем таблицу
                    foreach (var assignment in assignments)
                    {
                        var status = userAssignments.TryGetValue(assignment.Id, out var ua)
                            ? ua.Status
                            : assignment.Status;

                        var row = table.AppendChild(new TableRow());
                        AddTableCell(row, assignment.Title);
                        AddTableCell(row, assignment.Description ?? "-");
                        AddTableCell(row, assignment.Deadline.ToString("g"));
                        AddTableCell(row, status.ToString());
                        AddTableCell(row, (assignment.Deadline - DateTime.Now).Days.ToString());
                    }

                    document.Save();
                }
                return stream.ToArray();
            }
        }

        private void AddTableCell(TableRow row, string text, bool isHeader = false)
        {
            var cell = row.AppendChild(new TableCell());
            var paragraph = cell.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new Text(text));

            if (isHeader)
            {
                run.RunProperties = new RunProperties(new Bold());
            }
        }

        // Генерация Excel отчета для администратора (студенты с просроченными заданиями)
        public byte[] GenerateAdminOverdueReport()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Overdue Assignments");

                // Заголовки
                worksheet.Cell(1, 1).Value = "Student Name";
                worksheet.Cell(1, 2).Value = "Course";
                worksheet.Cell(1, 3).Value = "Assignment";
                worksheet.Cell(1, 4).Value = "Deadline";
                worksheet.Cell(1, 5).Value = "Days Overdue";
                worksheet.Cell(1, 6).Value = "Status";

                // Получаем данные с учетом назначения студентов на курсы
                var overdueData = _context.UserAssignments
                    .Include(ua => ua.User)
                    .Include(ua => ua.Assignment)
                        .ThenInclude(a => a.Course)
                            .ThenInclude(c => c.Students)
                    .Where(ua => ua.Assignment.Deadline < DateTime.Now &&
                                ua.Status != AssignmentStatus.Completed &&
                                ua.Assignment.Course.Students.Any(s => s.Id == ua.UserId))
                    .OrderBy(ua => ua.Assignment.Deadline)
                    .ToList();

                // Заполняем данные
                int row = 2;
                foreach (var item in overdueData)
                {
                    worksheet.Cell(row, 1).Value = item.User.Name;
                    worksheet.Cell(row, 2).Value = item.Assignment.Course.Name;
                    worksheet.Cell(row, 3).Value = item.Assignment.Title;
                    worksheet.Cell(row, 4).Value = item.Assignment.Deadline;
                    worksheet.Cell(row, 5).Value = (DateTime.Now - item.Assignment.Deadline).Days;
                    worksheet.Cell(row, 6).Value = item.Status.ToString();

                    row++;
                }

                // Форматирование
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        // Генерация Word отчета для администратора (студенты с просроченными заданиями)
        public byte[] GenerateAdminOverdueWordReport()
        {
            using (var stream = new MemoryStream())
            {
                using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
                {
                    var mainPart = document.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    var body = mainPart.Document.AppendChild(new Body());

                    // Заголовок
                    var title = body.AppendChild(new Paragraph());
                    var run = title.AppendChild(new Run());
                    run.AppendChild(new Text("Overdue Assignments Report"));
                    run.RunProperties = new RunProperties(new Bold());

                    // Таблица с данными
                    var table = body.AppendChild(new Table());

                    // Заголовки таблицы
                    var headerRow = table.AppendChild(new TableRow());
                    AddTableCell(headerRow, "Student Name", true);
                    AddTableCell(headerRow, "Course", true);
                    AddTableCell(headerRow, "Assignment", true);
                    AddTableCell(headerRow, "Deadline", true);
                    AddTableCell(headerRow, "Days Overdue", true);
                    AddTableCell(headerRow, "Status", true);

                    // Получаем данные с учетом назначения студентов на курсы
                    var overdueData = _context.UserAssignments
                        .Include(ua => ua.User)
                        .Include(ua => ua.Assignment)
                            .ThenInclude(a => a.Course)
                                .ThenInclude(c => c.Students)
                        .Where(ua => ua.Assignment.Deadline < DateTime.Now &&
                                    ua.Status != AssignmentStatus.Completed &&
                                    ua.Assignment.Course.Students.Any(s => s.Id == ua.UserId))
                        .OrderBy(ua => ua.Assignment.Deadline)
                        .ToList();

                    // Заполняем таблицу
                    foreach (var item in overdueData)
                    {
                        var row = table.AppendChild(new TableRow());
                        AddTableCell(row, item.User.Name);
                        AddTableCell(row, item.Assignment.Course.Name);
                        AddTableCell(row, item.Assignment.Title);
                        AddTableCell(row, item.Assignment.Deadline.ToString("g"));
                        AddTableCell(row, (DateTime.Now - item.Assignment.Deadline).Days.ToString());
                        AddTableCell(row, item.Status.ToString());
                    }

                    document.Save();
                }
                return stream.ToArray();
            }
        }
    }
}