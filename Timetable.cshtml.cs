using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.StudentDashboard
{
    [Authorize(Roles = "Student")]
    public class TimetableModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TimetableModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Dictionary<string, List<Timetable>> MyTimetable { get; set; } = new();
        public Student Student { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var student = await _context.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.ApplicationUserId == user.Id);

            if (student == null) return NotFound("Student record not found.");
            Student = student;

            var timetables = await _context.Timetables
                .Include(t => t.Course)
                .Include(t => t.Staff)
                .Where(t => t.Course.DepartmentId == student.DepartmentId && t.Course.Semester == student.CurrentSemester)
                .OrderBy(t => t.StartTime)
                .ToListAsync();

            var dayOrder = new List<string> { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

            MyTimetable = timetables
                .GroupBy(t => t.DayOfWeek)
                .OrderBy(g => dayOrder.IndexOf(g.Key))
                .ToDictionary(g => g.Key, g => g.ToList());

            return Page();
        }
    }
}
