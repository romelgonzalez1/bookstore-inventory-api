using bookstore_inventory_api.Helpers;

namespace bookstore_inventory_api.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; } 
        public string? Isbn { get; set; } 
        public decimal? CostUsd { get; set; }
        public decimal? SellingPriceLocal { get; set; } 
        public int? StockQuantity { get; set; }
        public string? Category { get; set; }
        public string? SupplierCountry { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Result<Book> Validate()
        {
            if (string.IsNullOrWhiteSpace(Title))
                return Result<Book>.Fail(400, "Title is required.");

            if (string.IsNullOrWhiteSpace(Author))
                return Result<Book>.Fail(400, "Author is required.");

            if (!CostUsd.HasValue || CostUsd.Value <= 0)
                return Result<Book>.Fail(400, "Cost USD must be greater than 0.");

            if (!StockQuantity.HasValue || StockQuantity.Value < 0)
                return Result<Book>.Fail(400, "Stock quantity cannot be negative.");

            //if (string.IsNullOrWhiteSpace(Isbn) ||
            //    !(Isbn.Length == 10 || Isbn.Length == 13) ||
            //    !Isbn.All(char.IsDigit))
            //{
            //    return Result<Book>.Fail(400, "ISBN must be exactly 10 or 13 digits.");
            //}

            if (string.IsNullOrWhiteSpace(SupplierCountry) || SupplierCountry.Length != 2)
                return Result<Book>.Fail(400, "Supplier country must be a 2-letter ISO code.");

            return Result<Book>.Success(this);
        }

        public Result<Book> ValidateUpdate()
        {
            if (Title != null && string.IsNullOrWhiteSpace(Title))
                return Result<Book>.Fail(400, "Title is required.");

            if (Author != null && string.IsNullOrWhiteSpace(Author))
                return Result<Book>.Fail(400, "Author is required.");

            if (CostUsd.HasValue && CostUsd.Value <= 0)
                return Result<Book>.Fail(400, "Cost USD must be greater than 0.");

            if (StockQuantity.HasValue && StockQuantity.Value < 0)
                return Result<Book>.Fail(400, "Stock quantity cannot be negative.");

            //if (string.IsNullOrWhiteSpace(Isbn) ||
            //    !(Isbn.Length == 10 || Isbn.Length == 13) ||
            //    !Isbn.All(char.IsDigit))
            //{
            //    return Result<Book>.Fail(400, "ISBN must be exactly 10 or 13 digits.");
            //}

            if (SupplierCountry != null && (string.IsNullOrWhiteSpace(SupplierCountry) || SupplierCountry.Length != 2))
                return Result<Book>.Fail(400, "Supplier country must be a 2-letter ISO code.");

            return Result<Book>.Success(this);
        }

        public void MergeWith(Book incomingBook)
        {
            if (incomingBook.Title != null) Title = incomingBook.Title;
            if (incomingBook.Author != null) Author = incomingBook.Author;
            if (incomingBook.Isbn != null) Isbn = incomingBook.Isbn;

            if (incomingBook.CostUsd.HasValue) CostUsd = incomingBook.CostUsd;
            if (incomingBook.StockQuantity.HasValue) StockQuantity = incomingBook.StockQuantity;

            if (incomingBook.Category != null) Category = incomingBook.Category;
            if (incomingBook.SupplierCountry != null) SupplierCountry = incomingBook.SupplierCountry;
        }
    }
}
