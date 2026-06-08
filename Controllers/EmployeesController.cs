using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexus_Communication_System.Models;
using Nexus_Communication_System;

public class EmployeesController : Controller
{
    private readonly Bridge _context;

    public EmployeesController(Bridge context)
    {
        _context = context;
    }
    private bool IsEmployee()
    {
        string? role = HttpContext.Session.GetString("Role");

        return role == "Admin" || role == "Employee";
    }

    // GET: EMPLOYEES
    public async Task<IActionResult> Index()    
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        return View(await _context.Employees.ToListAsync());
    }

    // GET: EMPLOYEES/Details/5
    public async Task<IActionResult> Details(int? id)
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(m => m.Employee_ID == id);
        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // GET: EMPLOYEES/Create
    public IActionResult Create()
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        return View();
    }

    // POST: EMPLOYEES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Employee_ID,Employee_Name,Gender,Address,Phone_Number,Email,Designation,Joining_Date,Salary,Experience,Username,Password,Employee_Status")] Employee employee)
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        if (ModelState.IsValid)
        {
            _context.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(employee);
    }

    // GET: EMPLOYEES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        return View(employee);
    }

    // POST: EMPLOYEES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? employee_id, [Bind("Employee_ID,Employee_Name,Gender,Address,Phone_Number,Email,Designation,Joining_Date,Salary,Experience,Username,Password,Employee_Status")] Employee employee)
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        if (employee_id != employee.Employee_ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(employee.Employee_ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(employee);
    }

    // GET: EMPLOYEES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(m => m.Employee_ID == id);
        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // POST: EMPLOYEES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? employee_id)
    {

        if (!IsEmployee())
        {
            return RedirectToAction("Login", "Account");
        }

        var employee = await _context.Employees.FindAsync(employee_id);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EmployeeExists(int? employee_id)
    {
        return _context.Employees.Any(e => e.Employee_ID == employee_id);
    }
}
