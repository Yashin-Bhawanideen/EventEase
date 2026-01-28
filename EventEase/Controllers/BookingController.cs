using EventEase.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventEase.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Booking/Index
        public IActionResult Index()
        {
            var bookings = _context.BookingModels.ToList();
            return View(bookings);
        }

        // GET: /Booking/Search
        public IActionResult Search(string term)
        {
            ViewBag.SearchTerm = term;

            var events = _context.EventModels
                .Where(e => e.EventName.ToLower().Contains(term.ToLower()))
                .ToList();

            var venues = _context.VenueModels
                .Where(v => v.VenueName.ToLower().Contains(term.ToLower()))
                .ToList();

            ViewBag.Events = events;
            ViewBag.Venues = venues;

            return View();
        }

        //  NEW: GET: /Booking/Create?eventName=xyz&venueName=abc
        public IActionResult Create(string eventName, int? eventId, string venueName, int? venueId)
        {
            var model = new BookingModel();

            if (!string.IsNullOrEmpty(eventName) && eventId.HasValue)
            {
                model.EventName = eventName;
                model.EventId = eventId.Value;
            }

            if (!string.IsNullOrEmpty(venueName) && venueId.HasValue)
            {
                model.VenueName = venueName;
                model.VenueId = venueId.Value;
            }

            return View(model);
        }

        // POST: /Booking/Create
        [HttpPost]
        public IActionResult Create(BookingModel booking)
        {
            if (!ModelState.IsValid)
            {
                return View(booking);
            }




            _context.BookingModels.Add(booking);
            _context.SaveChanges();

            TempData["Success"] = "Booking successful!";
            return RedirectToAction("Index", "Booking");
        }
    }
}
/*References
Kenji, 2023. How To Upload Files To API With C# and .NET Core. [Online] 
Available at: https://kenslearningcurve.com/tutorials/upload-files-to-api-with-c-and-net-core/
overflow, s., 2025.How to upload file to an ASP.NET Core controller?. [Online]
Available at: https://stackoverflow.com/questions/67851618/how-to-upload-file-to-an-asp-net-core-controller
*/
