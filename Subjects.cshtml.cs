using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.StudentDashboard
{
    [Authorize(Roles = "Student")]
    public class SubjectsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SubjectsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<SubjectViewModel> MySubjects { get; set; } = new();
        public Student Student { get; set; } = default!;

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
                    var enrollments = await _context.Enrollments
                        .Include(e => e.Course)
                            .ThenInclude(c => c.Department)
                        .Where(e => e.StudentId == Student.Id)
                        .ToListAsync();

                    foreach (var enrollment in enrollments)
                    {
                        var teacher = await _context.CourseAllocations
                            .Include(ca => ca.Staff)
                            .Where(ca => ca.CourseId == enrollment.CourseId)
                            .Select(ca => ca.Staff.FullName)
                            .FirstOrDefaultAsync() ?? "Not Assigned";

                        MySubjects.Add(new SubjectViewModel
                        {
                            CourseName = enrollment.Course.Name,
                            CourseCode = enrollment.Course.Code,
                            Credits = enrollment.Course.Credits,
                            Semester = enrollment.Course.Semester,
                            DepartmentName = enrollment.Course.Department?.Name ?? "N/A",
                            TeacherName = teacher
                        });
                    }
                }
            }
        }

        public class SubjectViewModel
        {
            public string CourseName { get; set; } = string.Empty;
            public string CourseCode { get; set; } = string.Empty;
            public int Credits { get; set; }
            public int Semester { get; set; }
            public string DepartmentName { get; set; } = string.Empty;
            public string TeacherName { get; set; } = string.Empty;
        }
    }
}
