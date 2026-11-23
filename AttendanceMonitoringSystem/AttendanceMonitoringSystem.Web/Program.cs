using PgrStudentManagement.Web.Modules.Students.Contracts;
using PgrStudentManagement.Web.Modules.Students.Data;
using PgrStudentManagement.Web.Modules.Students.Services;
using PgrStudentManagement.Web.Modules.Staff.Services;
using PgrStudentManagement.Web.Modules.Staff.Contracts;
using PgrStudentManagement.Web.Modules.Attendance.Contracts;
using PgrStudentManagement.Web.Modules.Attendance.Services;
using PgrStudentManagement.Web.Modules.Students.Data.Daos;
using Microsoft.EntityFrameworkCore;
using PgrStaffManagement.Web.Modules.Staff.Data.Daos;
using PgrStaffManagement.Web.Modules.Sessions.Data.Daos;
using PgrStaffManagement.Web.Modules.Staffs.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using PgrStudentManagement.Adapters.Web.Authentication.Configuration;
using PgrStudentManagement.Business.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Students Module
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<IStudentLookup, StudentLookup>();
builder.Services.AddScoped<StudentDao>();
builder.Services.AddDbContext<StudentManagementDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Academic Supervisors Module
builder.Services.AddScoped<StaffService>();
builder.Services.AddScoped<StaffDao>();
builder.Services.AddScoped<IStaffLookup, StaffLookup>();


builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<SessionDao>();
builder.Services.AddScoped<IStudentAttendance, StudentAttendanceClass>();
builder.Services.AddScoped<IGetAssignments, GetAssignmentsClass>();
builder.Services.AddScoped<IGetStudentsForSession, GetStudentsForSessionClass>();
builder.Services.AddScoped<IStudentAttendanceStaff, StudentAttendanceStaffClass>();

builder.Services
.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(options =>
{
    options.LoginPath = "/account/login";
    options.AccessDeniedPath = "/account/access-denied";

    options.Cookie.Name = "PgrStudentManagement.Auth";

    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        AppPolicies.StudentsGet,
        policy => policy.RequireRole(
            AppRoles.Student));

    options.AddPolicy(
        AppPolicies.StudentAttendance,
        policy => policy.RequireRole(
            AppRoles.Student));

    options.AddPolicy(
        AppPolicies.StaffGet,
        policy => policy.RequireRole(
            AppRoles.Staff));

    options.AddPolicy(
        AppPolicies.StaffSession,
        policy => policy.RequireRole(
            AppRoles.Staff));

    options.AddPolicy(
        AppPolicies.StudentAttendanceStaff,
        policy => policy.RequireRole(
            AppRoles.Staff));
});

builder.Services.Configure<DemoAuthenticationOptions>(
    builder.Configuration.GetSection(
        DemoAuthenticationOptions.SectionName));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

//app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope()) {
    var context = scope.ServiceProvider.GetRequiredService<StudentManagementDbContext>();
    await context.Database.MigrateAsync();
    await StudentDataSeeder.SeedAsync(context);
    await StaffDataSeeder.SeedAsync(context);
    await SessionDataSeeder.SeedAsync(context);
}

app.UseAuthentication();
app.UseAuthorization();

app.Run();
