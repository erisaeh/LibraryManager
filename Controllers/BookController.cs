using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


public class BookController : Controller
{
    private readonly MyDBContext _dbContext;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ILogger<BookController> _logger;

    public BookController(MyDBContext dbContext, IWebHostEnvironment webHostEnvironment, ILogger<BookController> logger)
    {
        _dbContext = dbContext;
        _webHostEnvironment = webHostEnvironment;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var books = _dbContext.Books.Where(b => b.Stock > 0).ToList(); // کتاب‌هایی که موجودی دارند نمایش داده می‌شوند
        _logger.LogInformation($"Retrieved {books.Count} available books from the database.");
        return View(books);
    }

    [Authorize(Policy = "Admin")]

    public IActionResult AddBook()
    {
        return View();
    }


    [HttpPost]
    public IActionResult AddBook(Book book)
    {
        

        if (ModelState.IsValid)
        {
            if (book.ImageFile != null && book.ImageFile.Length > 0)
            {
                try
                {
                    var fileName = Path.GetFileNameWithoutExtension(book.ImageFile.FileName);
                    var extension = Path.GetExtension(book.ImageFile.FileName);
                    var newFileName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                    var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", newFileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        book.ImageFile.CopyTo(stream);
                    }

                    book.ImagePath = $"/images/{newFileName}";
                    _logger.LogInformation("Image saved successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error while saving the image: {ex.Message}");
                    ModelState.AddModelError("", "There was an error saving the image.");
                    return View(book);
                }
            }

            
                _dbContext.Books.Add(book); // کتاب به دیتابیس اضافه می‌شود
                _dbContext.SaveChanges(); // تغییرات ذخیره می‌شود
                _logger.LogInformation($"Book '{book.Name}' added successfully to the database.");
                return RedirectToAction("Index"); // به صفحه لیست کتاب‌ها بازمی‌گردد
            
            //catch (Exception ex)
            //{
            //    _logger.LogError($"Error while saving the book: {ex.Message}");
            //    ModelState.AddModelError("", "خطایی در ذخیره اطلاعات کتاب رخ داد.");
            //}
        }
        else
        {
            //_logger.LogWarning("Invalid model state while adding a book.");
            foreach (var modelState in ModelState.Values)
            {
                foreach (var error in modelState.Errors)
                {
                    ViewBag.Message = error.ErrorMessage;
                    return View("add_book");
                }
            }
        }

        return View(book);
    }

}
