using Microsoft.AspNetCore.Mvc;
using MGO_MVC.Models;
using System.Linq;
using System.Collections.Generic;

namespace MGO_MVC.Controllers
{
    public class CustomerController : Controller
    {
        private MGOContext context { get; set; }

        public CustomerController(MGOContext ctx)
        {
            context = ctx;
        }

        // list customers
        public IActionResult List()
        {
            var customers = context.Customers
                .OrderBy(c => c.LastName)
                .ToList();

            return View(customers);
        }

        // EMAIL LIST 
        [HttpGet]
        public IActionResult EmailList()
        {
            var customers = context.Customers
                .OrderBy(c => c.LastName)
                .ToList();

            return View(customers);
        }

        // add customer
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            return View("AddEdit", new Customer());
        }

        //edit customer
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            var customer = context.Customers.Find(id);
            return View("AddEdit", customer);
        }


        // save customer (post)
        [HttpPost]
        public IActionResult Save(Customer customer)
        {
            ViewBag.Action = (customer.CustomerId == 0) ? "Add" : "Edit";

            if (ModelState.IsValid)
            {
                if (customer.CustomerId == 0)
                {
                    context.Customers.Add(customer);
                }
                else
                {
                    context.Customers.Update(customer);
                }

                context.SaveChanges();
                return RedirectToAction("List");
            }
            else
            {
                return View("AddEdit", customer);
            }
        }

        // delete customer (get)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var customer = context.Customers.Find(id);
            return View(customer);
        }

        // delete customer (post)
        [HttpPost]
        public IActionResult Delete(Customer customer)
        {
            context.Customers.Remove(customer);
            context.SaveChanges();
            return RedirectToAction("List");
        }

    }//end of class CustomerController : Controller

}//end of namespace
