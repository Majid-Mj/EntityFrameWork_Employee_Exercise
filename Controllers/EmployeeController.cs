using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeExercise_EF.Models;
using System.Linq;
//using EmployeeExercise_EF.Data;

namespace EmployeeExercise_EF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly CompanyDBContext _context;

        public EmployeeController(CompanyDBContext context)
        {
            _context = context;
        }

        //GetAll Employee

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var Employees = _context.Employees.ToList();
            return Ok(Employees);
        }

        //AddEmployee

        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return Ok(employee);
        }

        //GETEmployeeById

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var emplyee = _context.Employees.Find(id);

            if (emplyee == null)
            {
                return NotFound("Emplyee Not found");
            }

            return Ok(emplyee);

        }

        //UpdateEmployee Details

        [HttpPut("{id}")]
        public IActionResult UpdateEmpployee(int id, Employee UpdatedEmployee)
        {
            var employee = _context.Employees.Find(id);
            if(employee == null)
            {
                return NotFound("Employee Not found");
            }

            employee.Name = UpdatedEmployee.Name;
            employee.Salary = UpdatedEmployee.Salary;
            employee.JoiningDate = UpdatedEmployee.JoiningDate;

            _context.SaveChanges();
            return Ok(employee);
        }

        //DeleteEmployee

        [HttpDelete]
        public IActionResult DeleteEmployeeById(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null) NotFound("Employee Not Existing");

            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return Ok("Employee Deleted Sucesfully");
        }


        //Filter Employee 

        [HttpGet("salary/{amount}")]
        public IActionResult FilterBySalary(decimal amount)
        {
            var employees = _context.Employees
                                     .Where(e => e.Salary >= amount)
                                     .ToList();
            return Ok(employees);
        }

    }
}
