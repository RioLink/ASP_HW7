using System.Diagnostics;
using ASP_HW7.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW7.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}