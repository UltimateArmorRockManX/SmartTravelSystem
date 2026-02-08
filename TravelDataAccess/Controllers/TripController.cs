using Microsoft.AspNetCore.Mvc;
using TravelDataAccess.Data;
using TravelDataAccess.Models;

namespace TravelDataAccess.Controllers
{
    public class TripController : Controller
    {
        private readonly TravelContext _context;

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetInt32("CustomerID") != null;
        }


        public TripController(TravelContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            return View(_context.Trips.ToList());
        }


        public IActionResult Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]   
        public IActionResult Create(Trip trip)
        {
            if (!IsLoggedIn())        
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) 
                return View(trip);

            _context.Trips.Add(trip);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            var trip = _context.Trips.Find(id);
            if (trip == null)
                return NotFound();

            return View(trip);

        }

        [HttpPost]
        public IActionResult Edit(Trip trip)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(trip);

            _context.Trips.Update(trip);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }

}
