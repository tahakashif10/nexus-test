
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexus_Communication_System.Models;
using Nexus_Communication_System;

public class ServiceSchedulesController : Controller
{
    private readonly Bridge _context;

    public ServiceSchedulesController(Bridge context)
    {
        _context = context;
    }

    // GET: SERVICESCHEDULES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ServiceSchedules.ToListAsync());
    }

    // GET: SERVICESCHEDULES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviceschedule = await _context.ServiceSchedules
            .FirstOrDefaultAsync(m => m.Schedule_ID == id);
        if (serviceschedule == null)
        {
            return NotFound();
        }

        return View(serviceschedule);
    }

    // GET: SERVICESCHEDULES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SERVICESCHEDULES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Schedule_ID,Employee_ID,Service_ID,Available_Date,Start_Time,End_Time,Availability_Status")] ServiceSchedule serviceschedule)
    {
        if (ModelState.IsValid)
        {
            _context.Add(serviceschedule);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(serviceschedule);
    }

    // GET: SERVICESCHEDULES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviceschedule = await _context.ServiceSchedules.FindAsync(id);
        if (serviceschedule == null)
        {
            return NotFound();
        }
        return View(serviceschedule);
    }

    // POST: SERVICESCHEDULES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? schedule_id, [Bind("Schedule_ID,Employee_ID,Service_ID,Available_Date,Start_Time,End_Time,Availability_Status")] ServiceSchedule serviceschedule)
    {
        if (schedule_id != serviceschedule.Schedule_ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(serviceschedule);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServiceScheduleExists(serviceschedule.Schedule_ID))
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
        return View(serviceschedule);
    }

    // GET: SERVICESCHEDULES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviceschedule = await _context.ServiceSchedules
            .FirstOrDefaultAsync(m => m.Schedule_ID == id);
        if (serviceschedule == null)
        {
            return NotFound();
        }

        return View(serviceschedule);
    }

    // POST: SERVICESCHEDULES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? schedule_id)
    {
        var serviceschedule = await _context.ServiceSchedules.FindAsync(schedule_id);
        if (serviceschedule != null)
        {
            _context.ServiceSchedules.Remove(serviceschedule);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ServiceScheduleExists(int? schedule_id)
    {
        return _context.ServiceSchedules.Any(e => e.Schedule_ID == schedule_id);
    }
}
