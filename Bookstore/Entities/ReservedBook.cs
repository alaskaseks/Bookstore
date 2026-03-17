namespace Bookstore.Entities
{
    public class ReservedBook
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public Guid UserId { get; set; }
        public DateTime ReservedAt { get; set; }
        public bool IsActive { get; set; } = true;
        public Book? Book { get; set; }
        public AppUser? User { get; set; }

        public override string ToString() =>
            $"reserved: \"{Book?.Title}\" for {User?.FullName} | {ReservedAt:dd.MM.yyyy HH:mm}";
    }
}