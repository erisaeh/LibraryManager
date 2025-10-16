using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; } // Primary Key

        [Required]
        [ForeignKey("User")]
        public string Email { get; set; } // Foreign Key for User.Email

        [Required]
        [ForeignKey("Book")]
        public int BookId { get; set; } // Foreign Key for Book.Id

        [Required]
        public DateTime ReservationDate { get; set; } // Reservation Date

        [Required]
        public bool IsActive { get; set; } = true; // Default value: true
        [Required]
        public bool IsApproved { get; set; } = false; // Default: not approved

        public string? Reason { get; set; }

        // Navigation Properties
        public User User { get; set; } // Navigation property for User
        public Book? Book { get; set; } // Navigation property for Book
    }
}
