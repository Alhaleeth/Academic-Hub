using CollegeManagementSystem.Data;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireStaffRole", policy => policy.RequireRole("Staff"));
    options.AddPolicy("RequireStudentRole", policy => policy.RequireRole("Student")); 
    options.AddPolicy("RequireParentRole", policy => policy.RequireRole("Parent"));
});

builder.Services.AddScoped<CollegeManagementSystem.Services.ICertificateService, CollegeManagementSystem.Services.CertificateService>();
builder.Services.AddScoped<CollegeManagementSystem.Services.IReportService, CollegeManagementSystem.Services.ReportService>();

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "RequireAdminRole");
    options.Conventions.AuthorizeFolder("/StaffDashboard", "RequireStaffRole");
    options.Conventions.AuthorizeFolder("/StudentDashboard", "RequireStudentRole");
    options.Conventions.AuthorizePage("/StudentDashboard/Notices", "RequireStaffRole");
    options.Conventions.AllowAnonymousToPage("/StudentDashboard/Notices");
    options.Conventions.AllowAnonymousToPage("/StudentDashboard/Attendance/Index");
    options.Conventions.AllowAnonymousToPage("/StudentDashboard/Results/Index");
    options.Conventions.AllowAnonymousToPage("/StudentDashboard/Fees/Index");
    options.Conventions.AllowAnonymousToPage("/StudentDashboard/Timetable");
    options.Conventions.AuthorizeFolder("/ParentDash", "RequireParentRole");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Prevent caching of authenticated pages to avoid back-button access after logout
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "-1";
    await next();
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Seed Roles and Admin User
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try 
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated(); // Ensure DB is created
        await DbInitializer.Initialize(services);
        await TestSeeder.SeedStudent(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}

app.Run();
