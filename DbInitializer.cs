using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CollegeManagementSystem.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roleNames = { "Admin", "Staff", "Student", "Parent" };
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create Admin user
            var adminEmail = "admin@college.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Super Admin",
                    Role = "Admin",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var createAdmin = await userManager.CreateAsync(newAdmin, "Admin@123");
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }

            // --- Database Sync for Existing Users ---
            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
            
            // Sync Staff
            var staffs = await dbContext.Staffs.Include(s => s.ApplicationUser).ToListAsync();
            foreach (var staff in staffs)
            {
                if (staff.ApplicationUser != null && (staff.ApplicationUser.Email != staff.Email || staff.ApplicationUser.FullName != staff.FullName))
                {
                    staff.ApplicationUser.FullName = staff.FullName;
                    await userManager.SetEmailAsync(staff.ApplicationUser, staff.Email);
                    await userManager.SetUserNameAsync(staff.ApplicationUser, staff.Email);
                    staff.ApplicationUser.EmailConfirmed = true;
                    await userManager.UpdateAsync(staff.ApplicationUser);
                }
            }

            // Sync Students
            var students = await dbContext.Students.Include(s => s.ApplicationUser).ToListAsync();
            foreach (var student in students)
            {
                var expectedFullName = student.FirstName + " " + student.LastName;
                if (student.ApplicationUser != null && (student.ApplicationUser.Email != student.Email || student.ApplicationUser.FullName != expectedFullName))
                {
                    student.ApplicationUser.FullName = expectedFullName;
                    await userManager.SetEmailAsync(student.ApplicationUser, student.Email);
                    await userManager.SetUserNameAsync(student.ApplicationUser, student.Email);
                    student.ApplicationUser.EmailConfirmed = true;
                    await userManager.UpdateAsync(student.ApplicationUser);
                }
            }

            // Sync Parents
            var parents = await dbContext.Parents.Include(p => p.ApplicationUser).ToListAsync();
            foreach (var parent in parents)
            {
                if (parent.ApplicationUser != null && (parent.ApplicationUser.Email != parent.Email || parent.ApplicationUser.FullName != parent.FullName))
                {
                    parent.ApplicationUser.FullName = parent.FullName;
                    await userManager.SetEmailAsync(parent.ApplicationUser, parent.Email);
                    await userManager.SetUserNameAsync(parent.ApplicationUser, parent.Email);
                    parent.ApplicationUser.EmailConfirmed = true;
                    await userManager.UpdateAsync(parent.ApplicationUser);
                }
            }
        }
    }
}
