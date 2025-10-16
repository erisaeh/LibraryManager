using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibrarySystem.Data
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("YourConnectionStringHere")
                              .LogTo(Console.WriteLine, LogLevel.Information); // Enables SQL logging
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.ToTable("Books");
                entity.HasKey(b => b.Id); // Primary key
                entity.Property(b => b.Name).IsRequired(); // Required field
                entity.Property(b => b.Description).IsRequired(); // Required field
                entity.Property(b => b.ImagePath).HasMaxLength(500); // Optional field with length limit
                entity.Property(b => b.Stock).IsRequired(); // Stock Quantity
            });


            // User Entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Email); // Email as the primary key
                entity.Property(u => u.FirstName).IsRequired();
                entity.Property(u => u.LastName).IsRequired();
                entity.Property(u => u.Email).IsRequired();
                entity.Property(u => u.Password).IsRequired();
            });

            // Reservation Entity
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.ToTable("Reservations");
                entity.HasKey(r => r.Id); // Reservation.Id as the primary key
                entity.Property(r => r.ReservationDate).IsRequired();
                entity.Property(r => r.IsActive).IsRequired();

                // Map Reservation.Email to User.Email
                entity.HasOne(r => r.User)
                      .WithMany()
                      .HasForeignKey(r => r.Email) // Map Reservation.Email to User.Email
                      .OnDelete(DeleteBehavior.Cascade);

                // Map Reservation.BookId to Book.Id
                entity.HasOne(r => r.Book)
                      .WithMany(b => b.Reservations)
                      .HasForeignKey(r => r.BookId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // BorrowRecord Entity
            modelBuilder.Entity<BorrowRecord>(entity =>
            {
                entity.ToTable("BorrowRecords");
                entity.HasKey(br => br.Id); // BorrowRecord.Id as the primary key

                // Map BorrowRecord.BookId to Book.Id
                entity.HasOne(br => br.Book)
                      .WithMany()
                      .HasForeignKey(br => br.BookId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Map BorrowRecord.Email to User.Email
                entity.HasOne(br => br.User)
                      .WithMany()
                      .HasForeignKey(br => br.Email) // Map BorrowRecord.Email to User.Email
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(br => br.BorrowDate).IsRequired();
                entity.Property(br => br.ReturnDate);
                entity.Property(br => br.IsReturned).HasDefaultValue(false);
            });

            
        }
    }
}
