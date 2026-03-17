namespace Bookstore.Entities
{
    public class Promotion
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double DiscountPercent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Book? Book { get; set; }

        public override string ToString() =>
            $"promo \"{Name}\" on \"{Book?.Title}\" -{DiscountPercent}% ({StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy})";
    }
}