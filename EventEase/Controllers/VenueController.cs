using EventEase.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventEase.Controllers
{
    public class VenueController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inject DbContext via constructor
        public VenueController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Venue/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Venue/Create
        [HttpPost]
        public IActionResult Create(VenueModel model)
        {
            if (ModelState.IsValid)
            {
                
                _context.VenueModels.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Venue created successfully!";

            // Redirect to Index with searchTerm to show the new venue
            return RedirectToAction("Index");
            }
           
            return View(model);
        }

        // GET: /Venue/Index
        public IActionResult Index(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return View(new List<VenueModel>());
            }

            var query = _context.VenueModels.AsQueryable();

            query = query.Where(v => v.VenueName.ToLower().Contains(searchTerm.ToLower()));

            var venueResults = query.ToList();
            return View(venueResults);

        }
    }
}

/*
References
Kenji, 2023. How To Upload Files To API With C# and .NET Core. [Online] 
Available at: https://kenslearningcurve.com/tutorials/upload-files-to-api-with-c-and-net-core/
overflow, s., 2025. How to upload file to an ASP.NET Core controller?. [Online] 
Available at: https://stackoverflow.com/questions/67851618/how-to-upload-file-to-an-asp-net-core-controller


 */