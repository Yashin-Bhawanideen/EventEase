using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EventEase.Models;

namespace EventEase.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Booking()

    {
        return View();
    }
    public IActionResult Event()
    {
        return View();
    }
    public IActionResult Venue()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
/*
References
Kenji, 2023. How To Upload Files To API With C# and .NET Core. [Online] 
Available at: https://kenslearningcurve.com/tutorials/upload-files-to-api-with-c-and-net-core/
overflow, s., 2025. How to upload file to an ASP.NET Core controller?. [Online] 
Available at: https://stackoverflow.com/questions/67851618/how-to-upload-file-to-an-asp-net-core-controller


 */