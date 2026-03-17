using Bookstore.Data;
using Bookstore.Services;
using Bookstore.Entities;

class Program
{
    static BookstoreContext db = new BookstoreContext();
    static BookService books = new BookService(db);
    static AuthService auth = new AuthService(db);

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        db.Database.EnsureCreated();

        Console.WriteLine("=== bookstore v1.0 ===");

        while (!auth.IsLoggedIn)
        {
            Console.Write("login: "); var login = Console.ReadLine() ?? "";
            Console.Write("password: "); var pass = Console.ReadLine() ?? "";
            auth.Login(login, pass);
        }

        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine($"\n=== menu | {auth.CurrentUser?.FullName} ===");
            Console.WriteLine("1  all books          7  add promo");
            Console.WriteLine("2  add book            8  active promos");
            Console.WriteLine("3  edit book           9  reserve book");
            Console.WriteLine("4  delete book         10 reserved books");
            Console.WriteLine("5  sell book           11 search");
            Console.WriteLine("6  write off           12 reports");
            Console.WriteLine("13 users               0  exit");
            Console.Write("choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Clear();
                    books.GetAll().ForEach(Console.WriteLine);
                    Pause(); break;

                case "2":
                    Console.Clear();
                    var b = new Book
                    {
                        Title         = Read("title"),
                        Author        = Read("author"),
                        Publisher     = Read("publisher"),
                        PageCount     = ReadInt("page count"),
                        Genre         = Read("genre"),
                        YearPublished = ReadInt("year"),
                        CostPrice     = ReadDouble("cost price"),
                        SalePrice     = ReadDouble("sale price"),
                        IsSequel      = ReadBool("is sequel (y/n)"),
                        StockQuantity = ReadInt("stock quantity")
                    };
                    books.AddBook(b); Pause(); break;

                case "3":
                    Console.Clear();
                    books.GetAll().ForEach(Console.WriteLine);
                    books.UpdateBook(ReadGuid("book id"), book =>
                    {
                        var t = Read($"title [{book.Title}]"); if (t  != "") book.Title = t;
                        var a = Read($"author [{book.Author}]"); if (a  != "") book.Author = a;
                        var g = Read($"genre [{book.Genre}]"); if (g  != "") book.Genre = g;
                        var sp = Read($"sale price [{book.SalePrice}]");
                        if (double.TryParse(sp, out double p)) book.SalePrice = p;
                        var sq = Read($"stock [{book.StockQuantity}]");
                        if (int.TryParse(sq, out int q)) book.StockQuantity = q;
                    });
                    Pause(); break;

                case "4":
                    Console.Clear();
                    books.GetAll().ForEach(Console.WriteLine);
                    books.DeleteBook(ReadGuid("book id")); Pause(); break;

                case "5":
                    Console.Clear();
                    books.GetAll().ForEach(Console.WriteLine);
                    books.SellBook(ReadGuid("book id"), ReadInt("quantity")); Pause(); break;

                case "6":
                    Console.Clear();
                    books.GetAll().ForEach(Console.WriteLine);
                    books.WriteOff(ReadGuid("book id"), ReadInt("quantity")); Pause(); break;

                case "7":
                    Console.Clear();
                    books.GetAll().ForEach(Console.WriteLine);
                    books.AddPromotion(
                        ReadGuid("book id"), Read("promo name"),
                        ReadDouble("discount %"),
                        ReadDate("start date (dd.MM.yyyy)"),
                        ReadDate("end date (dd.MM.yyyy)"));
                    Pause(); break;

                case "8":
                    Console.Clear();
                    var promos = books.GetActivePromotions();
                    if (promos.Count == 0) Console.WriteLine("no active promos");
                    else promos.ForEach(Console.WriteLine);
                    Pause(); break;

                case "9":
                    Console.Clear();
                    books.GetAll().ForEach(Console.WriteLine);
                    var bookId = ReadGuid("book id");
                    auth.GetAllUsers().ForEach(Console.WriteLine);
                    var userId = ReadGuid("user id");
                    var user = auth.GetAllUsers().FirstOrDefault(u => u.Id == userId);
                    books.ReserveBook(bookId, userId, user?.FullName ?? "");
                    Pause(); break;

                case "10":
                    Console.Clear();
                    var reserved = books.GetReserved();
                    if (reserved.Count == 0) Console.WriteLine("no reserved books");
                    else reserved.ForEach(Console.WriteLine);
                    Pause(); break;

                case "11":
                    Console.Clear();
                    Console.WriteLine("1-title  2-author  3-genre");
                    Console.Write("choice: ");
                    var field = Console.ReadLine() switch { "1" => "title", "2" => "author", _ => "genre" };
                    books.Search(field, Read("query")).ForEach(Console.WriteLine);
                    Pause(); break;

                case "12":
                    Console.Clear();
                    Console.WriteLine("1-new arrivals  2-top books  3-top authors  4-top genres");
                    Console.Write("choice: ");
                    var rep = Console.ReadLine();
                    if (rep == "1") { books.GetNewArrivals().ForEach(Console.WriteLine); Pause(); break; }
                    Console.WriteLine("1-day  2-week  3-month  4-year");
                    Console.Write("choice: ");
                    var now = DateTime.Now;
                    var (from, to) = Console.ReadLine() switch
                    {
                        "1" => (now.Date, now),
                        "2" => (now.AddDays(-7), now),
                        "3" => (now.AddMonths(-1), now),
                        _ => (now.AddYears(-1), now)
                    };
                    Console.Clear();
                    if (rep == "2") books.PrintTopBooks(from, to);
                    else if (rep == "3") books.PrintTopAuthors(from, to);
                    else books.PrintTopGenres(from, to);
                    Pause(); break;

                case "13":
                    Console.Clear();
                    Console.WriteLine("1-list  2-register");
                    Console.Write("choice: ");
                    if (Console.ReadLine() == "1")
                        auth.GetAllUsers().ForEach(Console.WriteLine);
                    else
                        auth.Register(Read("login"), Read("password"), Read("full name"));
                    Pause(); break;

                case "0":
                    exit = true; break;
            }
        }
    }

    static void Pause() { Console.Write("\npress enter"); Console.ReadLine(); }

    static string Read(string p) { Console.Write($"{p}: "); return Console.ReadLine() ?? ""; }

    static int ReadInt(string p)
    {
        int r; Console.Write($"{p}: ");
        while (!int.TryParse(Console.ReadLine(), out r)) Console.Write($"{p}: ");
        return r;
    }

    static double ReadDouble(string p)
    {
        double r; Console.Write($"{p}: ");
        while (!double.TryParse(Console.ReadLine(), out r)) Console.Write($"{p}: ");
        return r;
    }

    static bool ReadBool(string p) { Console.Write($"{p}: "); return (Console.ReadLine() ?? "").ToLower() == "y"; }

    static Guid ReadGuid(string p)
    {
        Guid r; Console.Write($"{p}: ");
        while (!Guid.TryParse(Console.ReadLine(), out r)) Console.Write($"{p}: ");
        return r;
    }

    static DateTime ReadDate(string p)
    {
        DateTime r; Console.Write($"{p}: ");
        while (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out r))
            Console.Write($"{p}: ");
        return r;
    }
}