using Microsoft.AspNetCore.Mvc;

namespace MvcMovie.Controllers;

public class HelloWorldController : Controller
{
    // GET: /HelloWorld/
    public IActionResult Index()
    {
        return View();
    }

    // GET: /HelloWorld/Welcome/
    public IActionResult Welcome(string name, int ID = 1)
    {
        ViewData["Message"] = "Hello " + name;
        ViewData["NumTimes"] = ID;

        return View();
    }
}