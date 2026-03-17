using Bookstore.Data;
using Bookstore.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services
{
    public class BookService
    {
        private readonly BookstoreContext _db;
        public BookService(BookstoreContext db) { _db = db; }

        public List<Book> GetAll() =>
            _db.Books.Where(b => b.DeletedAt == null).OrderBy(b => b.Title).ToList();

        public Book? GetById(Guid id) =>
            _db.Books.FirstOrDefault(b => b.Id == id && b.DeletedAt == null);

        public void AddBook(Book book)
        {
            book.Id = Guid.NewGuid();
            book.CreatedAt = DateTime.Now;
            _db.Books.Add(book);
            _db.SaveChanges();
            Console.WriteLine($"book \"{book.Title}\" added");
        }

        public void UpdateBook(Guid id, Action<Book> update)
        {
            var book = GetById(id);
            if (book == null) { Console.WriteLine("book not found"); return; }
            update(book);
            _db.SaveChanges();
            Console.WriteLine($"book \"{book.Title}\" updated");
        }

        public void DeleteBook(Guid id)
        {
            var book = GetById(id);
            if (book == null) { Console.WriteLine("book not found"); return; }
            book.DeletedAt = DateTime.Now;
            _db.SaveChanges();
            Console.WriteLine($"book \"{book.Title}\" deleted");
        }

        public void SellBook(Guid id, int qty)
        {
            var book = GetById(id);
            if (book == null) { Console.WriteLine("book not found"); return; }
            if (book.StockQuantity < qty) { Console.WriteLine($"not enough stock, available: {book.StockQuantity}"); return; }

            var promo = _db.Promotions.FirstOrDefault(p =>
                p.BookId == id && p.StartDate <= DateTime.Now && p.EndDate >= DateTime.Now);
            double price = promo != null ? book.SalePrice * (1 - promo.DiscountPercent / 100.0) : book.SalePrice;
            if (promo != null) Console.WriteLine($"promo \"{promo.Name}\" applied: -{promo.DiscountPercent}%");

            book.StockQuantity -= qty;
            _db.Sales.Add(new Sale { Id = Guid.NewGuid(), BookId = id, Quantity = qty, PriceAtSale = price, SoldAt = DateTime.Now });
            _db.SaveChanges();
            Console.WriteLine($"sold {qty} pcs at {price:F2} uah");
        }

        public void WriteOff(Guid id, int qty)
        {
            var book = GetById(id);
            if (book == null) { Console.WriteLine("book not found"); return; }
            if (book.StockQuantity < qty) { Console.WriteLine($"not enough stock, available: {book.StockQuantity}"); return; }
            book.StockQuantity -= qty;
            _db.SaveChanges();
            Console.WriteLine($"written off {qty} pcs of \"{book.Title}\"");
        }

        public void AddPromotion(Guid bookId, string name, double discount, DateTime start, DateTime end)
        {
            if (GetById(bookId) == null) { Console.WriteLine("book not found"); return; }
            _db.Promotions.Add(new Promotion { Id = Guid.NewGuid(), BookId = bookId, Name = name, DiscountPercent = discount, StartDate = start, EndDate = end });
            _db.SaveChanges();
            Console.WriteLine($"promo \"{name}\" added");
        }

        public List<Promotion> GetActivePromotions() =>
            _db.Promotions.Include(p => p.Book)
                .Where(p => p.StartDate <= DateTime.Now && p.EndDate >= DateTime.Now).ToList();

        public void ReserveBook(Guid bookId, Guid userId, string buyerName)
        {
            if (GetById(bookId) == null) { Console.WriteLine("book not found"); return; }
            _db.ReservedBooks.Add(new ReservedBook { Id = Guid.NewGuid(), BookId = bookId, UserId = userId, ReservedAt = DateTime.Now });
            _db.SaveChanges();
            Console.WriteLine($"book reserved for {buyerName}");
        }

        public List<ReservedBook> GetReserved() =>
            _db.ReservedBooks.Include(r => r.Book).Include(r => r.User).Where(r => r.IsActive).ToList();

        public List<Book> Search(string field, string value) => field switch
        {
            "title" => _db.Books.Where(b => b.DeletedAt == null && b.Title.Contains(value)).ToList(),
            "author" => _db.Books.Where(b => b.DeletedAt == null && b.Author.Contains(value)).ToList(),
            "genre" => _db.Books.Where(b => b.DeletedAt == null && b.Genre.Contains(value)).ToList(),
            _ => new List<Book>()
        };

        public List<Book> GetNewArrivals() =>
            _db.Books.Where(b => b.DeletedAt == null && b.CreatedAt >= DateTime.Now.AddDays(-30))
                .OrderByDescending(b => b.CreatedAt).ToList();

        public void PrintTopBooks(DateTime from, DateTime to) =>
            _db.Sales.Include(s => s.Book).Where(s => s.SoldAt >= from && s.SoldAt <= to)
                .GroupBy(s => s.Book!.Title)
                .Select(g => new { Title = g.Key, Total = g.Sum(s => s.Quantity) })
                .OrderByDescending(x => x.Total).Take(10).ToList()
                .ForEach(x => Console.WriteLine($"  {x.Total,4} pcs | {x.Title}"));

        public void PrintTopAuthors(DateTime from, DateTime to) =>
            _db.Sales.Include(s => s.Book).Where(s => s.SoldAt >= from && s.SoldAt <= to)
                .GroupBy(s => s.Book!.Author)
                .Select(g => new { Author = g.Key, Total = g.Sum(s => s.Quantity) })
                .OrderByDescending(x => x.Total).Take(10).ToList()
                .ForEach(x => Console.WriteLine($"  {x.Total,4} pcs | {x.Author}"));

        public void PrintTopGenres(DateTime from, DateTime to) =>
            _db.Sales.Include(s => s.Book).Where(s => s.SoldAt >= from && s.SoldAt <= to)
                .GroupBy(s => s.Book!.Genre)
                .Select(g => new { Genre = g.Key, Total = g.Sum(s => s.Quantity) })
                .OrderByDescending(x => x.Total).Take(10).ToList()
                .ForEach(x => Console.WriteLine($"  {x.Total,4} pcs | {x.Genre}"));
    }
}