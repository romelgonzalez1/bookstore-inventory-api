using bookstore_inventory_api.Gateways.Interfaces;
using bookstore_inventory_api.Helpers;
using bookstore_inventory_api.Models;
using bookstore_inventory_api.Repositories.Interfaces;
using bookstore_inventory_api.Services.Interfaces;
using System.Reflection.Metadata.Ecma335;

namespace bookstore_inventory_api.Services
{
    public class BookService : IBookService
    {

        private IBookRepository _bookRepository;
        private IExchangeRateClient _exchangeRateClient;

        public BookService(IBookRepository bookRepository, IExchangeRateClient exchangeRateClient)
        {
            _bookRepository = bookRepository;
            _exchangeRateClient = exchangeRateClient;
        }

        public async Task<Result<IEnumerable<Book>>> GetBooks(int? page = null, int? pageSize = null)
        {

            if ((page.HasValue && !pageSize.HasValue) || (!page.HasValue && pageSize.HasValue))
            {
                return Result<IEnumerable<Book>>.Fail(400, "Both 'page' and 'pageSize' are required for pagination.");
            }

            if (page.HasValue && pageSize.HasValue && (page.Value <= 0 || pageSize.Value <= 0))
            {
                return Result<IEnumerable<Book>>.Fail(400, "Page and PageSize must be greater than zero.");
            }

            var books = await _bookRepository.GetBooks(page, pageSize);

            return Result<IEnumerable<Book>>.Success(books.Value);

        }

        public async Task<Result<Book>> GetBookById(int id)
        {
            if(id <= 0)
            {
                return Result<Book>.Fail(400, "Invalid book ID.");
            }

            var result = await _bookRepository.GetBookById(id);

            return result;
        }

        public async Task<Result<IEnumerable<Book>>> GetBooksByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return Result<IEnumerable<Book>>.Fail(400, "Category cannot be null or empty.");
            }
            var result = await _bookRepository.GetBooksByCategory(category);
            return result;
        }

        public async Task<Result<IEnumerable<Book>>> GetLowStockBooks(int threshold)
        {
            if (threshold <= 0)
            {
                return Result<IEnumerable<Book>>.Fail(400, "Threshold must be a positive integer.");
            }
            var result = await _bookRepository.GetLowStockBooks(threshold);
            return result;
        }

        public async Task<Result<int>> CreateBook(Book book)
        {

            var bookByIsbn = await _bookRepository.GetBookByIsbn(book.Isbn);

            if (bookByIsbn.IsSuccess)
            {
                return Result<int>.Fail(409, "A book with the same ISBN already exists.");
            }

            var result = await _bookRepository.CreateAsync(book);

            return result;

        }

        public async Task<Result<bool>> UpdateBook(Book book)
        {
            
            var bookToUpdate = await _bookRepository.GetBookById(book.Id);

            if (!bookToUpdate.IsSuccess)
            {
                return Result<bool>.Fail(404, "Book not found.");
            }

            if(book.Isbn != null)
            {
                var bookByIsbn = await _bookRepository.GetBookByIsbn(book.Isbn);

                if (bookByIsbn.IsSuccess)
                {
                    return Result<bool>.Fail(409, "A book with the same ISBN already exists.");
                }
            }

            bookToUpdate.Value.MergeWith(book);

            var result = await _bookRepository.UpdateBook(bookToUpdate.Value);

            return result;

        }

        public async Task<Result<bool>> DeleteBook(int id)
        {
            if (id <= 0)
            {
                return Result<bool>.Fail(400, "Invalid book ID.");
            }
            var bookToDelete = await _bookRepository.GetBookById(id);
            if (!bookToDelete.IsSuccess)
            {
                return Result<bool>.Fail(404, "Book not found.");
            }
            var result = await _bookRepository.DeleteBook(id);
            return result;
        }

        public async Task<Result<PriceCalculationResult>> CalculatePrice(int id)
        {
            try
            {
                if(id <= 0)
                {
                    return Result<PriceCalculationResult>.Fail(400, "Invalid book ID.");
                }

                // Validate the book existence
                var book = await _bookRepository.GetBookById(id);
                if (!book.IsSuccess)
                {
                    return Result<PriceCalculationResult>.Fail(404, "Book not found.");
                }

                // Get the currency code based on the supplier country, defaulting to USD if not specified
                var currency = CurrencyHelper.GetCurrencyCode(book.Value.SupplierCountry ?? "US");

                // Get the exchange rate for the currency
                var rate = await _exchangeRateClient.GetExchangeRate(currency);

                var costUsd = book.Value.CostUsd;
                if(costUsd != null && costUsd < 0)
                {
                    return Result<PriceCalculationResult>.Fail(400, "Cost in USD cannot be negative.");
                }
                var costLocal = Math.Round(costUsd.Value * rate, 2);

                const int marginPercentage = 40;

                // Calculate the selling price in local currency
                var sellingPriceLocal = Math.Round(costLocal * (1 + marginPercentage / 100m), 2);

                // Update the selling price in the database
                var bookUpdateResult = await _bookRepository.UpdateSellingPriceAsync(id, sellingPriceLocal);
                if (!bookUpdateResult.IsSuccess)
                {
                    return Result<PriceCalculationResult>.Fail(bookUpdateResult.Error, bookUpdateResult.StatusCode.Value, bookUpdateResult.Message);
                }

                var result = new PriceCalculationResult(
                    BookId: id,
                    CostUsd: costUsd.Value,
                    ExchangeRate: rate,
                    CostLocal: costLocal,
                    MarginPercentage: marginPercentage,
                    SellingPriceLocal: sellingPriceLocal,
                    Currency: currency,
                    CalculationTimestamp: DateTime.UtcNow
                );

                return Result<PriceCalculationResult>.Success(result, 200);
            }
            catch (Exception ex)
            {
                return Result<PriceCalculationResult>.Fail(ex, 500, "An error occurred while calculating the price.");
            }
        }
    }
}
