using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;




namespace LibrarySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly MyDBContext _dbContext;

        public AccountController(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                if (_dbContext.Users.Any(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("", "این ایمیل قبلاً ثبت شده است.");
                    return View(model);
                }

                model.Role = "User";
                _dbContext.Users.Add(model);
                _dbContext.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
            {
                ViewBag.ErrorMessage = "ایمیل یا رمز عبور اشتباه است.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, "LibraryCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            HttpContext.SignInAsync("LibraryCookieAuth", principal).Wait();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.SignOutAsync("LibraryCookieAuth");
            return RedirectToAction("Login");
        }
    }
}
