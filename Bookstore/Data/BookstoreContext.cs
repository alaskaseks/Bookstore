using Bookstore.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Data
{
    public class BookstoreContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<ReservedBook> ReservedBooks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseSqlServer(
                @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=BookstoreDB;Integrated Security=True");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Book).WithMany(b => b.Sales).HasForeignKey(s => s.BookId);
            modelBuilder.Entity<Promotion>()
                .HasOne(p => p.Book).WithMany(b => b.Promotions).HasForeignKey(p => p.BookId);
            modelBuilder.Entity<ReservedBook>()
                .HasOne(r => r.Book).WithMany(b => b.ReservedBooks).HasForeignKey(r => r.BookId);
            modelBuilder.Entity<ReservedBook>()
                .HasOne(r => r.User).WithMany(u => u.ReservedBooks).HasForeignKey(r => r.UserId);

            modelBuilder.Entity<AppUser>().HasData(new AppUser
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Login = "MiSolo3",
                Password = "337e2852fe3870e11d03aea49a12d21d11ebb129428f22756a95006603730939",
                FullName = "administrator",
                CreatedAt = new DateTime(2025, 1, 1)
            });

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = Guid.Parse("AAAAAAAA-AAAA-AAAA-AAAA-AAAAAAAAAAAA"), Title = "the great gatsby", Author = "f scott fitzgerald", Publisher = "scribner", PageCount = 180, Genre = "fiction", YearPublished = 1925, CostPrice = 80, SalePrice = 150, IsSequel = false, StockQuantity = 10, CreatedAt = new DateTime(2025, 1, 1) },
                new Book { Id = Guid.Parse("BBBBBBBB-BBBB-BBBB-BBBB-BBBBBBBBBBBB"), Title = "to kill a mockingbird", Author = "harper lee", Publisher = "lippincott", PageCount = 281, Genre = "fiction", YearPublished = 1960, CostPrice = 60, SalePrice = 120, IsSequel = false, StockQuantity = 7, CreatedAt = new DateTime(2025, 1, 1) },
                new Book { Id = Guid.Parse("CCCCCCCC-CCCC-CCCC-CCCC-CCCCCCCCCCCC"), Title = "harry potter and the philosopher s stone", Author = "j k rowling", Publisher = "bloomsbury", PageCount = 320, Genre = "fantasy", YearPublished = 1997, CostPrice = 120, SalePrice = 250, IsSequel = false, StockQuantity = 15, CreatedAt = new DateTime(2025, 1, 1) },
                new Book { Id = Guid.Parse("DDDDDDDD-DDDD-DDDD-DDDD-DDDDDDDDDDDD"), Title = "harry potter and the chamber of secrets", Author = "j k rowling", Publisher = "bloomsbury", PageCount = 368, Genre = "fantasy", YearPublished = 1998, CostPrice = 120, SalePrice = 250, IsSequel = true, StockQuantity = 12, CreatedAt = new DateTime(2025, 1, 1) },
                new Book { Id = Guid.Parse("EEEEEEEE-EEEE-EEEE-EEEE-EEEEEEEEEEEE"), Title = "clean code", Author = "robert martin", Publisher = "prentice hall", PageCount = 464, Genre = "programming", YearPublished = 2008, CostPrice = 200, SalePrice = 380, IsSequel = false, StockQuantity = 5, CreatedAt = new DateTime(2025, 1, 1) }
            );
        }
    }
}