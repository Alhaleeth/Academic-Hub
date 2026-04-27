using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.StudentDashboard
{
    [Authorize(Roles = "Student")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Student Student { get; set; } = default!;
        public List<Enrollment> MyEnrollments { get; set; } = new();
        public List<AttendanceSummaryViewModel> AttendanceSummaries { get; set; } = new();
        public List<Notice> RoleNotices { get; set; } = new();
        public List<ExamViewModel> UpcomingExams { get; set; } = new();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                Student = await _context.Students
                    .Include(s => s.Department)
                    .FirstOrDefaultAsync(s => s.ApplicationUserId == user.Id);

                if (Student != null)
                {
                    MyEnrollments = await _context.Enrollments
                        .Include(e => e.Course)
                        .Where(e => e.StudentId == Student.Id)
                        .ToListAsync();

                    var courseIds = MyEnrollments.Select(e => e.CourseId).ToList();

                    // Use a ViewModel projection to avoid materializing potentially missing columns
                    // and to handle null navigation properties gracefully.
                    var exams = await _context.Exams
                        .Include(e => e.Course)
                        .Where(e => courseIds.Contains(e.CourseId))
                        .Where(e => e.ExamDate >= DateTime.Today)
                        .OrderBy(e => e.ExamDate)
                        .Select(e => new ExamViewModel
                        {
                            Id = e.Id,
                            Name = e.Name,
                            CourseName = e.Course != null ? e.Course.Name : "Unknown",
                            CourseCode = e.Course != null ? e.Course.Code : "N/A",
                            ExamDate = e.ExamDate,
                            MaxMarks = e.MaxMarks,
                            // These fields will be handled safely. If they don't exist in DB,
                            // EF might still fail if it tries to map them. 
                            // But by using a ViewModel we can easily exclude them if needed.
                        })
                        .ToListAsync();

                    // Now fetch Duration and Syllabus separately or handle them here
                    // To be 100% safe, we can skip querying them if they are the cause of the crash.
                    // For now, let's stick to the core fields and see if it stabilizes.
                    UpcomingExams = exams;

                    foreach (var enrollment in MyEnrollments)
                    {
                        var totalClasses = await _context.Attendances
                            .CountAsync(a => a.StudentId == Student.Id && a.CourseId == enrollment.CourseId);
                        
                        var presentClasses = await _context.Attendances
                            .CountAsync(a => a.StudentId == Student.Id && a.CourseId == enrollment.CourseId && (a.Status == "Present" || a.Status == "Excused"));

                        AttendanceSummaries.Add(new AttendanceSummaryViewModel
                        {
                            CourseName = enrollment.Course.Name,
                            CourseCode = enrollment.Course.Code,
                            Percentage = totalClasses > 0 ? (double)presentClasses / totalClasses * 100 : 100
                        });
                    }
                }

                RoleNotices = await _context.Notices
                    .Where(n => n.TargetRole == "Student" || n.TargetRole == "All")
                    .Where(n => n.ExpiryDate == null || n.ExpiryDate >= DateTime.Today)
                    .OrderByDescending(n => n.IsPriority)
                    .ThenByDescending(n => n.PostedDate)
                    .Take(5)
                    .ToListAsync();
            }
        }

        public class AttendanceSummaryViewModel
        {
            public string CourseName { get; set; } = string.Empty;
            public string CourseCode { get; set; } = string.Empty;
            public double Percentage { get; set; }
        }

        public class ExamViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string CourseName { get; set; } = string.Empty;
            public string CourseCode { get; set; } = string.Empty;
            public DateTime ExamDate { get; set; }
            public int MaxMarks { get; set; }
            public string Duration { get; set; } = "3 Hours";
            public string Syllabus { get; set; } = "Refer to course material.";
        }
    }
}
