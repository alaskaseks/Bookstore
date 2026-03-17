namespace Bookstore.Entities
{
    public class AppUser
    {
        public Guid Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<ReservedBook>? ReservedBooks { get; set; }

        public override string ToString() => $"[{Id}] {FullName} (login: {Login})";
    }
}