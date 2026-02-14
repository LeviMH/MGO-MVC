using Microsoft.AspNetCore.Mvc;
using MGO_MVC.Models;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MGO_MVC.Controllers
{
    public class EmployeeController : Controller
    {
        private MGOContext context { get; set; }

        public EmployeeController(MGOContext ctx)
        {
            context = ctx;
        }

        
        [Route("[controller]s")]

        // LIST EMPLOYEES - normal
        /*
         public IActionResult List()
        {
            List<Employee> employees = context.Employees
                .OrderBy(e => e.LastName)
                .ToList();

            return View(employees);
        }
        */

        //list employees with position filter
        public IActionResult List(string position = "All")
        {
            var positions = context.Employees
                .Select(e => e.Position)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            // Insert "All" at the top
            positions.Insert(0, "All");

            ViewBag.Positions = new SelectList(positions, position);

            var employees = context.Employees.AsQueryable();

            if (position != "All")
                employees = employees.Where(e => e.Position == position);

            return View(employees.OrderBy(e => e.LastName).ToList());
        }



        // ADD EMPLOYEE (GET)
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            return View("AddEdit", new Employee());
        }

        // EDIT EMPLOYEE (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";

            var employee = context.Employees.Find(id);
            return View("AddEdit", employee);
        }

        // SAVE EMPLOYEE (POST) — handles Add AND Edit
        [HttpPost]
        public IActionResult Save(Employee employee)
        {
            ViewBag.Action = (employee.EmployeeId == 0) ? "Add" : "Edit";

            if (ModelState.IsValid)
            {
                if (employee.EmployeeId == 0)
                {
                    context.Employees.Add(employee);
                }
                else
                {
                    context.Employees.Update(employee);
                }

                context.SaveChanges();
                return RedirectToAction("List");
            }
            else
            {
                return View("AddEdit", employee);
            }
        }

        // DELETE (GET)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = context.Employees.Find(id);
            return View(employee);
        }

        // DELETE (POST)
        [HttpPost]
        public IActionResult Delete(Employee employee)
        {
            context.Employees.Remove(employee);
            context.SaveChanges();
            return RedirectToAction("List");
        }
    }
}
