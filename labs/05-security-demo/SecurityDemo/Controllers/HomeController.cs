using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecurityDemo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();                       // всем

    [Authorize]
    public IActionResult Profile() => View();                     // только вошедшим

    [Authorize(Policy = "MinimumAge")]
    public IActionResult Restricted() => View();                  // политика: возраст 18+
}
