using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {

        //Connecting the created real database using dbcontext of ef core and connection string from appsettings.json
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // A list that acts like a database for storing employee information
        private static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Usha", Salary = 20000 },
            new Employee { Id = 2, Name = "Ram", Salary = 30000 }
        };

        #region Methods for CRUD operations on the employee list
        // GET: api/Employees

        //[HttpGet]
        //public List<Employee> Get()
        //{
        //    return employees;
        //}

        //// POST: api/Employees
        //[HttpPost]
        //public IActionResult AddEmployee(Employee emp)
        //{
        //    employees.Add(emp);
        //    return Ok(emp);
        //}


        ////PUT: api/Employees/{id}

        //[HttpPut("{id}")]
        //public IActionResult UpdateEmployee(int id, Employee updatedEmp)
        //{
        //    var emp = employees.FirstOrDefault(e => e.Id == id);

        //    if (emp == null)
        //        return NotFound();

        //    emp.Name = updatedEmp.Name;
        //    emp.Salary = updatedEmp.Salary;

        //    return Ok(emp);
        //}

        ////DELETE : api/Employees/{id}
        //[HttpDelete("{id}")]
        //public IActionResult DeleteEmployee(int id)
        //{
        //    var emp = employees.FirstOrDefault(e => e.Id == id);

        //    if (emp == null)
        //        return NotFound();

        //    employees.Remove(emp);

        //    return Ok("Deleted successfully");
        //}
        #endregion


        #region Methods for CRUD operations on the employee data base
        // GET: api/Employees

        [HttpGet]
        public List<Employee> Get()
        {
            return _context.Employees.ToList();
        }

        // POST: api/Employees
        [HttpPost]
        public IActionResult AddEmployee(Employee emp)
        {
            //only prepare the data to be added to the database and then call the save changes method to add it to the database
            _context.Employees.Add(emp);
            _context.SaveChanges();

            return Ok(emp);
        }


        //PUT: api/Employees/{id}

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee updatedEmp)
        {
            var emp = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (emp == null)
                return NotFound();

            emp.Name = updatedEmp.Name;
            emp.Salary = updatedEmp.Salary;

            _context.SaveChanges();
            return Ok(emp);
        }

        //DELETE : api/Employees/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (emp == null)
                return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();

            return Ok("Deleted successfully");
        }
        #endregion

        #region initial learning of  GET and POST methods
        //    [HttpGet]
        //    public List<Employee> Get()
        //    {
        //        return new List<Employee>
        //        {
        //            new Employee { Id = 1, Name = "Usha", Salary = 20000 },
        //            new Employee { Id = 2, Name = "Ram", Salary = 30000 },
        //            new Employee { Id = 3, Name = "Ravi", Salary = 25000 }
        //        };
        //    }

        //    [HttpPost]
        //    public IActionResult AddEmployee(Employee emp)
        //    {
        //        return Ok(emp);
        //    }
        #endregion

    }
}
