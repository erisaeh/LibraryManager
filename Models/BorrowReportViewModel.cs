namespace LibrarySystem.Models
{
    public class BorrowReportViewModel
    {
        internal DateTime? ReportDate;

        public DateTime? AfterDate { get; set; }
        public IEnumerable<BorrowRecord>? Records { get; set; }
    }
}
