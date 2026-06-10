using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using Microsoft.EntityFrameworkCore;
using emp_mgt_sys.Data;
using emp_mgt_sys.Models;
using emp_mgt_sys.DTO;
using System.Security.Claims;

namespace emp_mgt_sys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        private string CurrentUserName => User.Identity?.Name ?? "System";
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var total = await _context.Employees.CountAsync();
            var active = await _context.Employees.CountAsync(e => e.IsActive);
            var inactive = total - active;

            return Ok(new { TotalEmployees = total, ActiveEmployees = active, InactiveEmployees = inactive });
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? department, [FromQuery] bool? isActive)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(e => e.FirstName.Contains(search) || e.LastName.Contains(search) || e.Email.Contains(search));
            }

            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(e => e.Department == department);
            }

            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
            }
            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
            }

            return Ok(await query.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] Employee emp)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if email already exists
            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email.ToLower() == emp.Email.ToLower());

            if (emailExists)
            {
                return Conflict(new { message = "An employee with this email already exists." });
            }

            // Map DTO to Model
            var employee = new Employee
            {
                FirstName = emp.FirstName,
                LastName = emp.LastName,
                Email = emp.Email,
                Department = emp.Department,
                Designation = emp.Designation,
                JoiningDate = emp.JoiningDate,
                IsActive = emp.IsActive,
                CreatedOn = DateTime.UtcNow, // Automatically set system dates
                ModifiedOn = null
            };

            // Save to database
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Return 201 Created status and the newly created object data
            return CreatedAtAction(nameof(AddEmployee), new { id = employee.EmployeeId }, employee);
        }
    



        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee updatedEmployee)
        {
            if (id != updatedEmployee.EmployeeId) return BadRequest("ID mismatch.");

            var existingEmployee = await _context.Employees.FindAsync(id);
            if (existingEmployee == null) return NotFound();

            existingEmployee.FirstName = updatedEmployee.FirstName;
            existingEmployee.LastName = updatedEmployee.LastName;
            existingEmployee.Email = updatedEmployee.Email;
            existingEmployee.Department = updatedEmployee.Department;
            existingEmployee.Designation = updatedEmployee.Designation;
            existingEmployee.JoiningDate = updatedEmployee.JoiningDate;
            existingEmployee.IsActive = updatedEmployee.IsActive;
            // Apply Audit Data
            existingEmployee.ModifiedBy = CurrentUserName;
            existingEmployee.ModifiedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

