using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace LibrarySystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly MyDBContext _dbContext;

        public AdminController(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ثبت‌نام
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

                try
                {
                    model.Role = "User";
                    _dbContext.Users.Add(model);
                    _dbContext.SaveChanges();
                    return RedirectToAction("Login");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "خطایی رخ داد: " + ex.Message);
                }
            }
            return View(model);
        }

        // ورود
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

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.FirstName + " " + user.LastName);
            HttpContext.Session.SetString("UserRole", user.Role);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // نمایش کاربران
        public IActionResult Index()
        {
            var users = _dbContext.Users.ToList();
            return View(users);
        }

        


        // مدیریت رزروها
        [Authorize(Policy = "Admin")]
        [HttpGet]
        public IActionResult BookRegistrationPage()
        {
            var reservations = _dbContext.Reservations
                .Where(r => r.IsActive)
                .Include(r => r.User)
                .Include(r => r.Book)
                .ToList();

            return View(reservations);
        }

        [Authorize(Policy = "Admin")]
        [HttpPost]
        public IActionResult FinalizeRegistration(int reservationId)
        {
            var reservation = _dbContext.Reservations
                .Include(r => r.Book)
                .FirstOrDefault(r => r.Id == reservationId);

            if (reservation != null)
            {
                reservation.IsActive = false;
                reservation.Book.Stock--;
                _dbContext.SaveChanges();
            }

            return RedirectToAction("BookRegistrationPage");
        }


        [Authorize(Roles = "AdminMain")] // فقط ادمین اصلی دسترسی دارد
        public IActionResult ManageUsers()
        {
            var users = _dbContext.Users.ToList();
            return View(users);
        }

        [Authorize(Roles = "AdminMain")] // فقط ادمین اصلی دسترسی دارد
        [HttpPost]
        public IActionResult ChangeUserRole(string email, string newRole)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                user.Role = newRole;
                _dbContext.SaveChanges();
            }
            return RedirectToAction("ManageUsers");
        }


    }
}
