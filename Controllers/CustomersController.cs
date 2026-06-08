using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexus_Communication_System.Models;
using Nexus_Communication_System;

public class CustomersController : Controller
{
    private readonly Bridge _context;

    public CustomersController(Bridge context)
    {
        _context = context;
    }

    private bool IsCustomer()
    {
        string? role = HttpContext.Session.GetString("Role");

        return role == "Admin" || role == "Customer";
    }

    // GET: CUSTOMERS
    public async Task<IActionResult> Index()    
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        return View(await _context.Customers.ToListAsync());
    }

    // GET: CUSTOMERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Customers
            .FirstOrDefaultAsync(m => m.Customer_ID == id);
        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // GET: CUSTOMERS/Create
    public IActionResult Create()
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        return View();
    }

    // POST: CUSTOMERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Customer_ID,First_Name,Last_Name,Gender,Date_Of_Birth,Address,City,State,Postal_Code,Phone_Number,Email,Registration_Date,Username,Password,Status")] Customer customer)
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        if (ModelState.IsValid)
        {
            _context.Add(customer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(customer);
    }

    // GET: CUSTOMERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }
        return View(customer);
    }

    // POST: CUSTOMERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? customer_id, [Bind("Customer_ID,First_Name,Last_Name,Gender,Date_Of_Birth,Address,City,State,Postal_Code,Phone_Number,Email,Registration_Date,Username,Password,Status")] Customer customer)
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        if (customer_id != customer.Customer_ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(customer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(customer.Customer_ID))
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
        return View(customer);
    }

    // GET: CUSTOMERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Customers
            .FirstOrDefaultAsync(m => m.Customer_ID == id);
        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // POST: CUSTOMERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? customer_id)
    {

        if (!IsCustomer())
        {
            return RedirectToAction("Login", "Account");
        }

        var customer = await _context.Customers.FindAsync(customer_id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CustomerExists(int? customer_id)
    {
        return _context.Customers.Any(e => e.Customer_ID == customer_id);
    }
}
