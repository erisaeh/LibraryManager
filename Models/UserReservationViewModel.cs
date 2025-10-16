using System.Collections.Generic;

namespace LibrarySystem.Models
{
    public class UserReservationViewModel
    {
        public string UserName { get; set; } // نام کاربر
        public string UserEmail { get; set; } // ایمیل کاربر

        public List<Reservation> ActiveReservations { get; set; } = new List<Reservation>();
        public List<BorrowRecord> PreviousBorrowedBooks { get; set; } = new List<BorrowRecord>();
    }
}
