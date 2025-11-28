using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using vdan_231230859_de01.Models;

namespace vdan_231230859_de01.Controllers
{
    public class vdanHomeController : Controller
    {
        private readonly ILogger<vdanHomeController> _logger;

        public vdanHomeController(ILogger<vdanHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult vdanIndex()
        {
            return View();
        }

        public IActionResult vdanPrivacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult vdanError()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
