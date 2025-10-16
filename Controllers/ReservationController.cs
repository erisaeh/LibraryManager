using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using Microsoft.AspNetCore.Authorization;

namespace LibrarySystem.Controllers
{
    public class ReservationController : Controller
    {
        private readonly MyDBContext _dbContext;

        public ReservationController(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        // صفحه رزرو کتاب
        //[Authorize(Policy = "User")]
        [HttpGet]
        public IActionResult ReserveBook(string searchQuery)
        {
            var booksQuery = _dbContext.Books.Where(b => b.Stock > 0);
            if (!string.IsNullOrEmpty(searchQuery))
            {
                booksQuery = booksQuery.Where(b => b.Name.Contains(searchQuery) || b.Description.Contains(searchQuery));
            }

            ViewBag.Books = booksQuery.ToList();
            ViewBag.SearchQuery = searchQuery;
            return View();
        }

        // رزرو کتاب توسط کاربر
        [Authorize(Policy = "User")]
        [HttpPost]
        public IActionResult ReserveBook(int bookId)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
            {
                TempData["ErrorMessage"] = "لطفاً ابتدا وارد شوید.";
                return RedirectToAction("Login", "Admin");
            }

            var book = _dbContext.Books.FirstOrDefault(b => b.Id == bookId && b.Stock > 0);
            if (book == null)
            {
                TempData["ErrorMessage"] = "کتاب مورد نظر در دسترس نیست.";
                return RedirectToAction("ReserveBook");
            }

            var reservation = new Reservation
            {
                BookId = bookId,
                Email = userEmail,
                ReservationDate = DateTime.Now,
                IsActive = true
            };

            //try
            //{
                _dbContext.Reservations.Add(reservation);
                book.Stock--;
                _dbContext.SaveChanges();
                TempData["SuccessMessage"] = $"کتاب '{book.Name}' با موفقیت رزرو شد.";
            //}
            //catch (Exception ex)
            //{
                //TempData["ErrorMessage"] = $"خطایی رخ داد: {ex.Message}";
            //}

            return RedirectToAction("MyReservations");
        }

        // تایید رزرو توسط ادمین
        [Authorize(Policy = "Admin")]
        [HttpPost]
        public IActionResult ApproveReservation(int reservationId)
        {
            var reservation = _dbContext.Reservations
                .Include(r => r.Book)
                .FirstOrDefault(r => r.Id == reservationId);

            if (reservation == null)
            {
                TempData["ErrorMessage"] = "رزرو یافت نشد.";
                return RedirectToAction("AdminViewReservations");
            }

            reservation.IsActive = false;
            reservation.IsApproved = true;

            var borrowRecord = new BorrowRecord
            {
                BookId = reservation.BookId,
                Email = reservation.Email,
                BorrowDate = DateTime.Now
            };

            try
            {
                _dbContext.BorrowRecords.Add(borrowRecord);
                _dbContext.SaveChanges();

                TempData["SuccessMessage"] = "رزرو تایید و به لیست امانت‌ها منتقل شد.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"خطایی رخ داد: {ex.Message}";
            }

            return RedirectToAction("AdminViewReservations");
        }

        [Authorize(Policy = "Admin")]
        [HttpPost]
        public IActionResult RejectReservation(int reservationId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["Error"] = "لطفاً دلیل رد رزرو را ارائه دهید.";
                return RedirectToAction("MyReservations"); // هدایت به MyReservations
            }

            var reservation = _dbContext.Reservations.FirstOrDefault(r => r.Id == reservationId);

            if (reservation == null)
            {
                return NotFound();
            }

            reservation.IsApproved = false; 
            reservation.IsActive = false; 
            reservation.Reason = reason;
            var temp = _dbContext.Books.FirstOrDefault(r => r.Id == reservation.BookId);
            temp.Stock += 1;
 

            _dbContext.SaveChanges();

            TempData["Message"] = "رزرو با موفقیت رد شد.";
            return RedirectToAction("AdminViewReservations"); // هدایت به MyReservations
        }



        // نمایش رزروهای کاربر
        [Authorize(Policy = "User")]
        [HttpGet]
        public IActionResult MyReservations()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
            {
                TempData["ErrorMessage"] = "لطفاً ابتدا وارد شوید.";
                return RedirectToAction("Login", "Admin");
            }

            var reservations = _dbContext.Reservations
                .Include(r => r.Book)
                .Where(r => r.Email == userEmail)
                .ToList();

            return View(reservations);
        }

        // نمایش لیست رزروها برای ادمین
        [Authorize(Policy = "Admin")]

        [HttpGet]
        public IActionResult AdminViewReservations()
        {
            var reservations = _dbContext.Reservations
                .Include(r => r.Book)
                .Include(x => x.User)
                .Where(r => r.IsApproved == false && r.IsActive == true)
                .ToList();

            return View(reservations);
        }
    }
}
