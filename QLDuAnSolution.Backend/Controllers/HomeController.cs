using Microsoft.AspNetCore.Mvc;
using QLDuAnSolution.Backend.Models;
using System.Diagnostics;

namespace QLDuAnSolution.Backend.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return Ok();
        }

    }
}
