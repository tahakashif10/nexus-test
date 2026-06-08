using Microsoft.AspNetCore.Mvc;
using Nexus_Communication_System.Models;

namespace Nexus_Communication_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly Bridge _context;

        public AccountController(Bridge context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var admin = _context.Admins
                .FirstOrDefault(a => a.Username == model.Username && a.Password == model.Password);

            if (admin != null)
            {
                HttpContext.Session.SetString("Role", "Admin");
                HttpContext.Session.SetString("Username", admin.Username);

                return RedirectToAction("Index", "Admins");
            }

            var employee = _context.Employees
                .FirstOrDefault(e => e.Username == model.Username && e.Password == model.Password);

            if (employee != null)
            {
                HttpContext.Session.SetString("Role", "Employee");
                HttpContext.Session.SetString("Username", employee.Username);

                return RedirectToAction("Index", "Employees");
            }

            var customer = _context.Customers
                .FirstOrDefault(c => c.Username == model.Username && c.Password == model.Password);

            if (customer != null)
            {
                HttpContext.Session.SetString("Role", "Customer");
                HttpContext.Session.SetString("Username", customer.Username);

                return RedirectToAction("Index", "Customers");
            }

            ViewBag.Error = "Invalid Username or Password";
            return View(model);
        }

             public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

    }
    }
