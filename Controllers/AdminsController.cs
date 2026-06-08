using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexus_Communication_System.Models;
using Nexus_Communication_System;

public class AdminsController : Controller
{
    private readonly Bridge _context;

    public AdminsController(Bridge context)
    {
        _context = context;
    }

    private bool IsAdmin()
    {
        return HttpContext.Session.GetString("Role") == "Admin";
    }

    // GET: ADMINS
    public async Task<IActionResult> Index()
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        return View(await _context.Admins.ToListAsync());
    }

    // GET: ADMINS/Details/5
    public async Task<IActionResult> Details(int? id)
    {

        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var admin = await _context.Admins
            .FirstOrDefaultAsync(m => m.Admin_ID == id);
        if (admin == null)
        {
            return NotFound();
        }

        return View(admin);
    }

    // GET: ADMINS/Create
    public IActionResult Create()
    {

        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        return View();
    }

    // POST: ADMINS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Admin_ID,Admin_Name,Username,Password,Role,Last_Login")] Admin admin)
    {

        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        if (ModelState.IsValid)
        {
            _context.Add(admin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(admin);
    }

    // GET: ADMINS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {

        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var admin = await _context.Admins.FindAsync(id);
        if (admin == null)
        {
            return NotFound();
        }
        return View(admin);
    }

    // POST: ADMINS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? admin_id, [Bind("Admin_ID,Admin_Name,Username,Password,Role,Last_Login")] Admin admin)
    {

        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        if (admin_id != admin.Admin_ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(admin);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdminExists(admin.Admin_ID))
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
        return View(admin);
    }

    // GET: ADMINS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {

        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var admin = await _context.Admins
            .FirstOrDefaultAsync(m => m.Admin_ID == id);
        if (admin == null)
        {
            return NotFound();
        }

        return View(admin);
    }

    // POST: ADMINS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? admin_id)
    {

        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Account");
        }

        var admin = await _context.Admins.FindAsync(admin_id);
        if (admin != null)
        {
            _context.Admins.Remove(admin);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AdminExists(int? admin_id)
    {
        return _context.Admins.Any(e => e.Admin_ID == admin_id);
    }
}
