using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventBookingApp.Models;
using EventBookingApp.Models.ViewModels;

namespace EventBookingApp.Controllers
{
    // Allow all authenticated users to view events
    [Authorize]
    public class EventsController : Controller
    {
        private readonly ApplicationContext _context;
        public EventsController(ApplicationContext context)
        {
            _context = context;
        }

        // GET: Events - Available to all authenticated users
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .Include(e => e.Bookings)
                .ToListAsync();

            var eventViewModels = events.Select(e => new EventViewModel
            {
                Event = e,
                RemainingSeats = e.TotalSeats - (e.Bookings?.Sum(b => b.SeatsBooked) ?? 0)
            }).ToList();

            return View(eventViewModels);
        }

        // GET: Events/Details/5 - Available to all authenticated users
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (eventItem == null) return NotFound();

            var viewModel = new EventViewModel
            {
                Event = eventItem,
                RemainingSeats = eventItem.TotalSeats - (eventItem.Bookings?.Sum(b => b.SeatsBooked) ?? 0)
            };

            return View(viewModel);
        }

        // GET: Events/Create - Admin only
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Events/Create - Admin only
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Title,Description,Location,Date,TotalSeats")] Event eventItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(eventItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(eventItem);
        }

        // GET: Events/Edit/5 - Admin only
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null) return NotFound();
            return View(eventItem);
        }

        // POST: Events/Edit/5 - Admin only
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Location,Date,TotalSeats")] Event eventItem)
        {
            if (id != eventItem.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(eventItem.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(eventItem);
        }

        // GET: Events/Delete/5 - Admin only
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (eventItem == null) return NotFound();

            return View(eventItem);
        }

        // POST: Events/Delete/5 - Admin only
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem != null)
            {
                _context.Events.Remove(eventItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}