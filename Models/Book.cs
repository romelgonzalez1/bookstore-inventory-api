namespace bookstore_inventory_api.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public decimal CostUsd { get; set; }
        public decimal? SellingPriceLocal { get; set; } 
        public int StockQuantity { get; set; }
        public string Category { get; set; } = string.Empty;
        public string SupplierCountry { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
