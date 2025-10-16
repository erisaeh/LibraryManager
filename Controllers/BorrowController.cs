using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;

namespace LibrarySystem.Controllers
{
    public class BorrowController : Controller
    {
        private readonly MyDBContext _dbContext;

        public BorrowController(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [Authorize(Policy = "User")]
        [HttpGet]
        public IActionResult BorrowList()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(userEmail))
            {
                TempData["ErrorMessage"] = "لطفاً ابتدا وارد شوید.";
                return RedirectToAction("Login", "Admin");
            }

            var records = _dbContext.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.User)
                .Where(r => r.Email == userEmail)
                .ToList();

            return View(records);
        }

        [Authorize(Policy = "User")]
        [HttpGet]
        public IActionResult BorrowBook()
        {
            ViewBag.Books = _dbContext.Books.ToList();
            ViewBag.Users = _dbContext.Users.ToList();
            return View();
        }

        [Authorize(Policy = "User")]
        [HttpPost]
        public IActionResult BorrowBook(int BookId, string Email, DateTime BorrowDate)
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                ModelState.AddModelError("", "ایمیل معتبر نیست.");
            }

            var book = _dbContext.Books.FirstOrDefault(b => b.Id == BookId);
            var user = _dbContext.Users.FirstOrDefault(u => u.Email == Email);

            if (book == null)
            {
                ModelState.AddModelError("", "کتاب مورد نظر یافت نشد.");
            }

            if (user == null)
            {
                ModelState.AddModelError("", "کاربر مورد نظر یافت نشد.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Books = _dbContext.Books.ToList();
                ViewBag.Users = _dbContext.Users.ToList();
                return View();
            }

            var borrowRecord = new BorrowRecord
            {
                BookId = BookId,
                Email = Email, // Replaced NationalId with Email as key
                BorrowDate = BorrowDate,
                IsReturned = false
            };

            _dbContext.BorrowRecords.Add(borrowRecord);
            _dbContext.SaveChanges();

            return RedirectToAction("BorrowList");
        }

        [Authorize(Policy = "User")]
        [HttpGet]
        public IActionResult BooksAfterDate()
        {
            return View();
        }

        [Authorize(Policy = "User")]
        [HttpPost]
        public IActionResult FilterByDate(DateTime BorrowDateFilter)
        {
            var filteredRecords = _dbContext.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.User)
                .Where(r => r.BorrowDate > BorrowDateFilter)
                .ToList();

            return View("BorrowList", filteredRecords);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult ManageBorrows(string email = null)
        {
            // ابتدا اطلاعات تمام امانت‌ها را بارگذاری می‌کنیم
            var borrows = _dbContext.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .AsQueryable();

            // اگر ایمیلی وارد شده باشد، فیلتر می‌کنیم تا فقط امانت‌های مربوط به آن کاربر را نمایش دهد
            if (!string.IsNullOrEmpty(email))
            {
                borrows = borrows.Where(b => b.User.Email.Contains(email));
            }

            return View(borrows.ToList());
        }
        [HttpPost]
        public IActionResult MarkAsReturned(int id)
        {
            var borrowRecord = _dbContext.BorrowRecords.FirstOrDefault(br => br.Id == id);

            if (borrowRecord != null)
            {
                // تغییر وضعیت به تحویل داده شده
                borrowRecord.IsReturned = true;
                borrowRecord.ReturnDate = DateTime.Now; // ثبت تاریخ امروز

                // افزایش موجودی کتاب
                var book = _dbContext.Books.FirstOrDefault(b => b.Id == borrowRecord.BookId);
                if (book != null)
                {
                    book.Stock += 1; // افزایش موجودی کتاب
                }

                _dbContext.SaveChanges();
            }

            return RedirectToAction("ManageBorrows"); // بازگشت به صفحه گزارش‌ها
        }
        [HttpGet]
        public IActionResult SearchByEmail(string email)
        {
            // اگر ایمیل وارد شده باشد، لیست امانت‌ها را بر اساس ایمیل فیلتر می‌کنیم
            var borrowRecords = string.IsNullOrEmpty(email)
                ? _dbContext.BorrowRecords.Include(br => br.Book).Include(br => br.User).ToList()
                : _dbContext.BorrowRecords.Include(br => br.Book).Include(br => br.User)
                    .Where(br => br.User.Email.Contains(email)).ToList();

            return View("ManageBorrows", borrowRecords); // به صفحه گزارش امانت‌ها باز می‌گردد
        }




    }
}
