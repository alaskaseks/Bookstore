namespace Bookstore.Entities
{
    public class Sale
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public int Quantity { get; set; }
        public double PriceAtSale { get; set; }
        public DateTime SoldAt { get; set; }
        public Book? Book { get; set; }

        public override string ToString() =>
            $"sale: \"{Book?.Title}\" x{Quantity} at {PriceAtSale} uah | {SoldAt:dd.MM.yyyy HH:mm}";
    }
}