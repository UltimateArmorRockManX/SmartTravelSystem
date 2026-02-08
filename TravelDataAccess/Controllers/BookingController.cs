using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelDataAccess.Data;
using TravelDataAccess.Models;

namespace TravelDataAccess.Controllers
{
    public class BookingController : Controller
    {
        private readonly TravelContext _context;

        public BookingController(TravelContext context)
        {
            _context = context;
        }

        private int? GetCustomerId()
        {
            return HttpContext.Session.GetInt32("CustomerID");
        }

        public IActionResult MyBookings()
        {
            var customerId = GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var bookings = _context.Bookings
                .Include(b => b.Trip)
                .Where(b => b.CustomerId == customerId)
                .Where(b => b.Status == "Pending")
                .OrderBy(b => b.BookingDate)
                .ToList();

            ViewBag.Trips = _context.Trips.ToList();

            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int tripId)
        {
            var customerId = GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            bool existed = _context.Bookings.Any(b =>
                b.CustomerId == customerId &&
                b.TripId == tripId &&
                b.Status == "Pending");

            if (existed)
            {
                TempData["Error"] = "You already have a pending booking for this trip.";
                return RedirectToAction("MyBookings");
            }

            var booking = new Booking
            {
                TripId = tripId,
                CustomerId = customerId.Value,
                BookingDate = DateOnly.FromDateTime(DateTime.Now),
                Status = "Pending"
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            TempData["Success"] = "Booking created successfully!";
            return RedirectToAction("MyBookings");
        }

        public IActionResult UpdateStatus(int id, string status)
        {
            var customerId = GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var booking = _context.Bookings
                .FirstOrDefault(b => b.BookingId == id && b.CustomerId == customerId);

            if (booking == null)
                return NotFound();

            booking.Status = status;
            _context.SaveChanges();

            return RedirectToAction("MyBookings");
        }
    }
}
