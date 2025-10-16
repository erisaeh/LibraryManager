using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.Models
{
    public class Book
    {
        
        public int Id { get; set; } // Primary Key

        [Required(ErrorMessage = "Book name is required.")]
        public string Name { get; set; } // Book Name

        [Required(ErrorMessage = "Book description is required.")]
        public string Description { get; set; } // Book Description

        public string? ImagePath { get; set; }// Path to Book Image doare
        [NotMapped] 
        public IFormFile? ImageFile { get; set; }
        
        [Required(ErrorMessage = "Stock is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock must be a non-negative number.")]
        public int Stock { get; set; } // Stock Quantity

        public ICollection<Reservation>? Reservations { get; set; } = new List<Reservation>();
    }
}
