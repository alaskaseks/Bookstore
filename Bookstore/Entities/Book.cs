namespace Bookstore.Entities
{
    public class Book
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int YearPublished { get; set; }
        public double CostPrice { get; set; }
        public double SalePrice { get; set; }
        public bool IsSequel { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public List<Sale>? Sales { get; set; }
        public List<Promotion>? Promotions { get; set; }
        public List<ReservedBook>? ReservedBooks { get; set; }

        public override string ToString() =>
            $"[{Id}] \"{Title}\" - {Author} | {Genre} | {SalePrice} uah | stock: {StockQuantity}";
    }
}