using EventEase.Data;
using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EventsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? searchString)
        {
            var events = _context.Events.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                events = events.Where(e => e.EventName.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            return View(await events.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _context.Events.Include(e => e.Bookings).ThenInclude(b => b.Venue).FirstOrDefaultAsync(e => e.EventId == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventName,StartDate,EndDate,Description,ImageUrl")] Event ev)
        {
            if (ev.EndDate < ev.StartDate)
                ModelState.AddModelError("EndDate", "End date must be on or after the start date.");
            if (ModelState.IsValid)
            {
                _context.Add(ev);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Event '{ev.EventName}' created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(ev);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,EventName,StartDate,EndDate,Description,ImageUrl")] Event ev)
        {
            if (id != ev.EventId) return NotFound();
            if (ev.EndDate < ev.StartDate)
                ModelState.AddModelError("EndDate", "End date must be on or after the start date.");
            if (ModelState.IsValid)
            {
                try { _context.Update(ev); await _context.SaveChangesAsync(); TempData["SuccessMessage"] = $"Event '{ev.EventName}' updated successfully."; }
                catch (DbUpdateConcurrencyException) { if (!EventExists(ev.EventId)) return NotFound(); else throw; }
                return RedirectToAction(nameof(Index));
            }
            return View(ev);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _context.Events.Include(e => e.Bookings).FirstOrDefaultAsync(e => e.EventId == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events.Include(e => e.Bookings).FirstOrDefaultAsync(e => e.EventId == id);
            if (ev == null) return NotFound();
            if (ev.Bookings.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete '{ev.EventName}' because it has existing bookings.";
                return RedirectToAction(nameof(Index));
            }
            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Event '{ev.EventName}' deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id) => _context.Events.Any(e => e.EventId == id);
    }
}
