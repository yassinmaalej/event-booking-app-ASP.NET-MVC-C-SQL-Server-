using EventBookingApp.Models;
using EventBookingApp.Models.DAO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventBookingApp.Controllers
{
    public class BookingsController : Controller
    {
        private BookingDAO bookingDAO;
        private readonly ApplicationContext _context; 

        public BookingsController(IConfiguration configuration, ApplicationContext context)
        {
            bookingDAO = new BookingDAO(configuration);
            _context = context;
        }

        public ActionResult Index()
        {
            return View(bookingDAO.GetBookings());
        }

        public ActionResult Details(int id)
        {
            var result = (from b in bookingDAO.GetBookings()
                          where b.Id == id
                          select b).FirstOrDefault();
            return View(result);
        }

        public ActionResult Create(int? eventId)
        {
            ViewData["EventId"] = new SelectList(_context.Events, "Id", "Title", eventId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Booking booking)
        {
            try
            {
                bookingDAO.AddBooking(booking);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var result = (from b in bookingDAO.GetBookings()
                          where b.Id == id
                          select b).FirstOrDefault();
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Booking booking)
        {
            try
            {
                bookingDAO.UpdateBooking(booking);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            var result = (from b in bookingDAO.GetBookings()
                          where b.Id == id
                          select b).FirstOrDefault();
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var result = (from b in bookingDAO.GetBookings()
                              where b.Id == id
                              select b).FirstOrDefault();
                bookingDAO.DeleteBooking(result);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}