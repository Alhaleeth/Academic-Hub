using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CollegeManagementSystem.Data
{
    public static class TestSeeder
    {
        public static async Task SeedStudent(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var studentEmail = "student@test.com";
            var studentUser = await userManager.FindByEmailAsync(studentEmail);

            if (studentUser == null)
            {
                var newUser = new ApplicationUser
                {
                    UserName = studentEmail,
                    Email = studentEmail,
                    FullName = "Test Student",
                    Role = "Student",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(newUser, "Student@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newUser, "Student");
                    studentUser = newUser;
                }
            }

            if (studentUser != null)
            {
                var studentRecord = await context.Students.FirstOrDefaultAsync(s => s.ApplicationUserId == studentUser.Id);
                if (studentRecord == null)
                {
                    var dept = await context.Departments.FirstOrDefaultAsync() ?? new Department { Name = "CS" };
                    if (dept.Id == 0) { context.Departments.Add(dept); await context.SaveChangesAsync(); }

                    context.Students.Add(new Student
                    {
                        FirstName = "Test",
                        LastName = "Student",
                        AdmissionNumber = "2026-ST-001",
                        Email = studentEmail,
                        Gender = "Male",
                        DepartmentId = dept.Id,
                        ApplicationUserId = studentUser.Id,
                        IsActive = true
                    });
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
