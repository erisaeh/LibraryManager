using LibrarySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging; // اضافه کردن Logger
using System.Diagnostics;
using WebApplication1.Models;

namespace LibrarySystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger; // اضافه کردن Logger
        private MyDBContext _dbContext;
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger; // مقداردهی Logger
        }

        // صفحه اصلی
        public IActionResult Index()
        {
            _logger.LogInformation("Home page accessed."); // ثبت لاگ برای دسترسی به صفحه اصلی
            return View();
        }

        // صفحه حریم خصوصی
        public IActionResult Privacy()
        {
            _logger.LogInformation("Privacy page accessed."); // ثبت لاگ برای دسترسی به صفحه حریم خصوصی
            return View();
        }

        // صفحه خطا
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            _logger.LogError($"An error occurred. Request ID: {requestId}"); // ثبت لاگ برای خطا
            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}
