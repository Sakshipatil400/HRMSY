using HRMS.Application.DTOs;
using HRMS.Application.Services;
using HRMS.Infrastructure.Data;
using HRMS.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Web.Pages.Employees;

[Authorize(Roles = "Admin,HR")]
public class CreateModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailService _emailService;

    public CreateModel(
        IEmployeeService employeeService,
        AppDbContext context,
        UserManager<AppUser> userManager,
        IEmailService emailService)
    {
        _employeeService = employeeService;
        _context = context;
        _userManager = userManager;
        _emailService = emailService;
    }

    [BindProperty]
    public CreateEmployeeWithLoginDto Input { get; set; } = new();

    public SelectList DepartmentList { get; set; } = default!;
    public SelectList DesignationList { get; set; } = default!;

    // Show validation errors on page
    public List<string> ValidationErrors { get; set; } = [];

    public class CreateEmployeeWithLoginDto
    {
        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-25);

        [Required(ErrorMessage = "Date of joining is required")]
        [Display(Name = "Date of Joining")]
        public DateTime DateOfJoining { get; set; } = DateTime.Today;

        public string? Address { get; set; }

        [Required(ErrorMessage = "Please select a department")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a department")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Please select a designation")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a designation")]
        [Display(Name = "Designation")]
        public int DesignationId { get; set; }

        public string Role { get; set; } = "Employee";

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Send welcome email to employee")]
        public bool SendWelcomeEmail { get; set; } = true;
    }

    public async Task OnGetAsync()
    {
        await LoadDropdownsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadDropdownsAsync();

        // Remove ConfirmPassword from model state — we validate manually below
        ModelState.Remove("Input.ConfirmPassword");

        if (!ModelState.IsValid)
        {
            // Collect all errors so user can see them
            ValidationErrors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return Page();
        }

        // Check email already exists
        var existingUser = await _userManager.FindByEmailAsync(Input.Email);
        if (existingUser != null)
        {
            ModelState.AddModelError("Input.Email", "An account with this email already exists.");
            return Page();
        }

        // Step 1: Create Identity login
        var appUser = new AppUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            FullName = Input.FirstName + " " + Input.LastName,
            EmailConfirmed = true
        };

        var identityResult = await _userManager.CreateAsync(appUser, Input.Password);

        if (!identityResult.Succeeded)
        {
            // Show exactly what Identity says is wrong with the password
            foreach (var error in identityResult.Errors)
                ValidationErrors.Add(error.Description);
            return Page();
        }

        // Assign role
        await _userManager.AddToRoleAsync(appUser, Input.Role);

        // Step 2: Create Employee record
        var createDto = new CreateEmployeeDto
        {
            FirstName = Input.FirstName,
            LastName = Input.LastName,
            Email = Input.Email,
            Phone = Input.Phone,
            DateOfBirth = Input.DateOfBirth,
            DateOfJoining = Input.DateOfJoining,
            Address = Input.Address,
            DepartmentId = Input.DepartmentId,
            DesignationId = Input.DesignationId
        };

        var employeeId = await _employeeService.CreateAsync(createDto);

        // Step 3: Link AppUser to Employee
        appUser.EmployeeId = employeeId;
        await _userManager.UpdateAsync(appUser);

        // Step 4: Send welcome email
        if (Input.SendWelcomeEmail)
        {
            try
            {
                var loginUrl = $"{Request.Scheme}://{Request.Host}/Account/Login";
                await _emailService.SendWelcomeEmailAsync(
                    Input.Email,
                    Input.FirstName + " " + Input.LastName,
                    Input.Password,
                    loginUrl
                );
                TempData["Success"] = $"Employee '{Input.FirstName} {Input.LastName}' created! " +
                                      $"Welcome email sent to {Input.Email}.";
            }
            catch
            {
                TempData["Success"] = $"Employee '{Input.FirstName} {Input.LastName}' created successfully!";
                TempData["Error"] = $"Email could not be sent. Credentials — " +
                                      $"Email: {Input.Email} | Password: {Input.Password}";
            }
        }
        else
        {
            TempData["Success"] = $"Employee '{Input.FirstName} {Input.LastName}' created! " +
                                  $"Login: {Input.Email} | Password: {Input.Password}";
        }

        return RedirectToPage("/Employees/Index");
    }

    private async Task LoadDropdownsAsync()
    {
        var departments = await _context.Departments.ToListAsync();
        var designations = await _context.Designations.ToListAsync();
        DepartmentList = new SelectList(departments, "Id", "Name");
        DesignationList = new SelectList(designations, "Id", "Title");
    }
}
