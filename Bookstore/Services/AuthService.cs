using Bookstore.Data;
using Bookstore.Entities;
using System.Security.Cryptography;
using System.Text;

namespace Bookstore.Services
{
    public class AuthService
    {
        private readonly BookstoreContext _db;
        public AppUser? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;

        public AuthService(BookstoreContext db) { _db = db; }

        private string Hash(string password)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(password)))
                .Replace("-", "").ToLower();
        }

        public bool Login(string login, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Login == login && u.Password == Hash(password));
            if (user != null) { CurrentUser = user; Console.WriteLine($"welcome {user.FullName}"); return true; }
            Console.WriteLine("invalid login or password");
            return false;
        }

        public void Register(string login, string password, string fullName)
        {
            if (_db.Users.Any(u => u.Login == login)) { Console.WriteLine("login already taken"); return; }
            _db.Users.Add(new AppUser
            {
                Id = Guid.NewGuid(),
                Login = login,
                Password = Hash(password),
                FullName = fullName,
                CreatedAt = DateTime.Now
            });
            _db.SaveChanges();
            Console.WriteLine($"user \"{fullName}\" registered");
        }

        public List<AppUser> GetAllUsers() => _db.Users.OrderBy(u => u.FullName).ToList();
    }
}