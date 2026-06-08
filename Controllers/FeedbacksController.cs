
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexus_Communication_System.Models;
using Nexus_Communication_System;

public class FeedbacksController : Controller
{
    private readonly Bridge _context;

    public FeedbacksController(Bridge context)
    {
        _context = context;
    }

    // GET: FEEDBACKS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Feedbacks.ToListAsync());
    }

    // GET: FEEDBACKS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var feedback = await _context.Feedbacks
            .FirstOrDefaultAsync(m => m.Feedback_ID == id);
        if (feedback == null)
        {
            return NotFound();
        }

        return View(feedback);
    }

    // GET: FEEDBACKS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FEEDBACKS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Feedback_ID,Customer_ID,Booking_ID,Rating,Comments,Feedback_Date,Response_Status")] Feedback feedback)
    {
        if (ModelState.IsValid)
        {
            _context.Add(feedback);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(feedback);
    }

    // GET: FEEDBACKS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var feedback = await _context.Feedbacks.FindAsync(id);
        if (feedback == null)
        {
            return NotFound();
        }
        return View(feedback);
    }

    // POST: FEEDBACKS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? feedback_id, [Bind("Feedback_ID,Customer_ID,Booking_ID,Rating,Comments,Feedback_Date,Response_Status")] Feedback feedback)
    {
        if (feedback_id != feedback.Feedback_ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(feedback);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FeedbackExists(feedback.Feedback_ID))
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
        return View(feedback);
    }

    // GET: FEEDBACKS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var feedback = await _context.Feedbacks
            .FirstOrDefaultAsync(m => m.Feedback_ID == id);
        if (feedback == null)
        {
            return NotFound();
        }

        return View(feedback);
    }

    // POST: FEEDBACKS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? feedback_id)
    {
        var feedback = await _context.Feedbacks.FindAsync(feedback_id);
        if (feedback != null)
        {
            _context.Feedbacks.Remove(feedback);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FeedbackExists(int? feedback_id)
    {
        return _context.Feedbacks.Any(e => e.Feedback_ID == feedback_id);
    }
}
