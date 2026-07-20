using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApp.Models;

namespace TaskManagerApp.Controllers;

// A "Controller" handles incoming web requests, talks to services/models,
// and picks a View to render as the response. This class name MUST end
// in "Controller" — ASP.NET Core's routing relies on that convention.
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    // ASP.NET Core's DI container automatically supplies ILogger here
    // because logging is registered by default in every web app.
    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // GET /  or  GET /Home/Index
    public IActionResult Index()
    {
        return View();
    }

    // GET /Home/Privacy
    public IActionResult Privacy()
    {
        return View();
    }

    // Catches unhandled exceptions (wired up in Program.cs via
    // app.UseExceptionHandler("/Home/Error") for production).
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
