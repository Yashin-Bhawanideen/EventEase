using EventEase.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventEase.Controllers
{

    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inject DbContext via constructor
        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Event/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Event/Create
        [HttpPost]
        public IActionResult Create(EventModel model)
        {
            if (ModelState.IsValid)
            {
                _context.EventModels.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Event created successfully!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // GET: /Event/Index
        public IActionResult Index(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return View(new List<EventModel>());
            }

            var query = _context.EventModels.AsQueryable();
           

            query = query.Where(e => e.EventName.ToLower().Contains(searchTerm.ToLower()));

            var eventResults = query.ToList();
            return View(eventResults);
        }
    }
}

/*
 * References
Kenji, 2023. How To Upload Files To API With C# and .NET Core. [Online] 
Available at: https://kenslearningcurve.com/tutorials/upload-files-to-api-with-c-and-net-core/
overflow, s., 2025. How to upload file to an ASP.NET Core controller?. [Online] 
Available at: https://stackoverflow.com/questions/67851618/how-to-upload-file-to-an-asp-net-core-controller


 */