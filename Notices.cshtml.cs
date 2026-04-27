using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Pages.StudentDashboard
{
    [Authorize(Roles = "Student,Staff,Parent,Admin")]
    public class NoticesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public NoticesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Notice> Notices { get; set; } = new();

        public async Task OnGetAsync()
        {
            string userRole = "All";
            if (User.IsInRole("Admin")) userRole = "Admin";
            else if (User.IsInRole("Staff")) userRole = "Staff";
            else if (User.IsInRole("Student")) userRole = "Student";
            else if (User.IsInRole("Parent")) userRole = "Parent";

            Notices = await _context.Notices
                .Where(n => n.TargetRole == userRole || n.TargetRole == "All")
                .Where(n => n.ExpiryDate == null || n.ExpiryDate >= DateTime.Today)
                .OrderByDescending(n => n.IsPriority)
                .ThenByDescending(n => n.PostedDate)
                .ToListAsync();
        }
    }
}
