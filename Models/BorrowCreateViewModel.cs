namespace LibrarySystem.Models
{
    public class BorrowCreateViewModel
    {
        public int BookId { get; set; }
        public string NationalId { get; set; }
        public DateTime BorrowDate { get; set; }
        public IEnumerable<Book>? Books { get; set; }
        public IEnumerable<User>? Users { get; set; }
    }
}
