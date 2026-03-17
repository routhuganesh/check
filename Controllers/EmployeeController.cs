using AutoMapper;
using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeController(ApplicationDbContext dbContext, IMapper mapper)
        {
            _context = dbContext;
            _mapper = mapper;
        }
[HttpGet]
        public async Task<IActionResult> Get()
        {
            var employees = await _context.Employees
            .Include(_ => _.Department).ToListAsync();
            return Ok(employees);
        }
        [HttpPost]
        public async Task<IActionResult> Post(EmployeeDto employeePayload)
        {
            var newEmployee = _mapper.Map<Employee>(employeePayload);
            await _context.Employees.AddAsync(newEmployee);
            await _context.SaveChangesAsync();
            return Created($"/{newEmployee.Id}", newEmployee);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(employee);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UPdateById(int id, EmployeeDto employeeToUpdate)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            employee.Name = employeeToUpdate.Name;
            employee.Age = employeeToUpdate.Age;
            employee.Salary = employeeToUpdate.Salary;
            _context.Update(employee);
            await _context.SaveChangesAsync();
            return Ok(employee);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteById(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if(employee == null)
            {
                return NotFound();
            }
            else
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return Ok(employee);
            }
        }

    }
}
