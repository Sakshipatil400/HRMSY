using HRMS.Application.DTOs;
using HRMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HRMS.Web.Pages.Employees;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly IEmployeeService _employeeService;

    public DetailsModel(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public EmployeeDto? Employee { get; set; }

    public async Task OnGetAsync(int id)
    {
        Employee = await _employeeService.GetByIdAsync(id);
    }
}