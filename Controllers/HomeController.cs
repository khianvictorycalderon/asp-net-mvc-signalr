using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace asp_net_mvc_signalr.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
