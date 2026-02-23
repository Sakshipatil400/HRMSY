using HRMS.Application.Services;
using HRMS.Domain.Interfaces;
using HRMS.Infrastructure.Data;
using HRMS.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ════════════════════════════════════════════════════════
//  1. DATABASE — EF Core with SQL Server
// ════════════════════════════════════════════════════════
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        // Tell EF Core which assembly contains migrations
        b => b.MigrationsAssembly("HRMS.Infrastructure")
    )
);

// ════════════════════════════════════════════════════════
//  2. IDENTITY — Authentication + Roles
// ════════════════════════════════════════════════════════
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Password rules
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;

    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()  // Store users in our DB
.AddDefaultTokenProviders()
.AddDefaultUI();                           // Scaffolded login/register pages

// Configure cookie (redirect to login if not authenticated)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

// ════════════════════════════════════════════════════════
//  3. REPOSITORIES — Register each interface → implementation
// ════════════════════════════════════════════════════════
// Scoped = one instance per HTTP request (correct for EF Core)
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
// TODO: Add ILeaveRepository, IPayrollRepository as you build them

// ════════════════════════════════════════════════════════
//  4. SERVICES — Application layer services
// ════════════════════════════════════════════════════════
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
// TODO: Add ILeaveService, IPayrollService as you build them

// ════════════════════════════════════════════════════════
//  5. RAZOR PAGES
// ════════════════════════════════════════════════════════
builder.Services.AddRazorPages(options =>
{
    // Protect all pages by default — login required
    options.Conventions.AuthorizeFolder("/");

    // These pages are public (no login needed)
    options.Conventions.AllowAnonymousToFolder("/Account");
    options.Conventions.AllowAnonymousToPage("/Index");
});

// ════════════════════════════════════════════════════════
//  BUILD THE APP
// ════════════════════════════════════════════════════════
var app = builder.Build();

// ── Error handling ────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage(); // Show detailed errors in dev
}

app.UseHttpsRedirection();
app.UseStaticFiles();       // Serve wwwroot files (CSS, JS, images)

app.UseRouting();

app.UseAuthentication();    // ← Must come BEFORE UseAuthorization
app.UseAuthorization();     // ← Checks [Authorize] attributes

app.MapGet("/", context =>
{
    context.Response.Redirect("/Account/Login");
    return Task.CompletedTask;
});
app.MapRazorPages();
app.MapControllers();       // Needed for Identity UI scaffolded pages

// ── Seed the database on startup ──────────────────────
await DataSeeder.SeedAsync(app.Services);

app.Run();