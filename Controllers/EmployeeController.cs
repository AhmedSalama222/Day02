using Day02.DAL.AppDbContext;
using Day02.Models;
using Microsoft.AspNetCore.Mvc;

namespace Day02.Controllers
{
    
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        public EmployeeController(AppDbContext context  )
        {
           
            _context = context;
        }
        public IActionResult Index()
        {
            var emps=_context.Employees.ToList();
            return View(emps);
        }
        public IActionResult GetById(int id)
        {
            var emp = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }

    }
    //{
    //    public List<Employee> Employee;
    //    public EmployeeController()
    //    {
    //        Employee = [
    //            new(1,"Ahmed",10000),
    //            new(2,"Ali",20000),
    //            new(3,"Mohamed",30000),
    //            new(4,"Noura",40000)

    //            ];
    //    }
        
        //}
    }


