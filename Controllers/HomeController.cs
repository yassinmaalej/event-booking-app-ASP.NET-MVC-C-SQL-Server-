using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventBookingApp.Models;
using EventBookingApp.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace EventBookingApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;

        public HomeController(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get upcoming events (next 5 events that haven't happened yet)
            var upcomingEvents = await _context.Events
                .Include(e => e.Bookings)
                .Where(e => e.Date >= DateTime.Now)
                .OrderBy(e => e.Date)
                .Take(5)
                .Select(e => new EventViewModel
                {
                    Event = e,
                    RemainingSeats = e.TotalSeats - (e.Bookings.Sum(b => b.SeatsBooked))
                })
                .ToListAsync();

            // Get total counts for statistics
            var totalEvents = await _context.Events.CountAsync();
            var totalBookings = await _context.Bookings.CountAsync();
            var upcomingEventsCount = await _context.Events.CountAsync(e => e.Date >= DateTime.Now);

            ViewBag.TotalEvents = totalEvents;
            ViewBag.TotalBookings = totalBookings;
            ViewBag.UpcomingEvents = upcomingEventsCount;

            return View(upcomingEvents);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}