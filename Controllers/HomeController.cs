using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SimpleSessionDemo.Models;

namespace SimpleSessionDemo.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        //get the current visit count from session
        int visitCount = HttpContext.Session.GetInt32("VisitCount") ?? 0;
        visitCount++;
        HttpContext.Session.SetInt32("VisitCount", visitCount); // storing the new count to session
        return View(visitCount); // passing the count to view

    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Reset() // resetting the session
    {
        //HttpContext.Session.Clear(); // Clear all session data
        HttpContext.Session.Remove("VisitCount"); // Remove specific session variable
        
        return RedirectToAction("Index"); // Redirect to Index action
        //We have other ways also to redirect/ transfer server session server.transfer()
    }
}
