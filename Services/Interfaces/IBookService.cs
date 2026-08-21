using bookstore_inventory_api.Helpers;
using bookstore_inventory_api.Models;

namespace bookstore_inventory_api.Services.Interfaces
{
    public interface IBookService
    {
        Task<Result<IEnumerable<Book>>> GetBooks(int? page = null, int? pageSize = null);
        Task<Result<Book>> GetBookById(int id);
        Task<Result<IEnumerable<Book>>> GetBooksByCategory(string category);
        Task<Result<IEnumerable<Book>>> GetLowStockBooks(int threshold);
        Task<Result<int>> CreateBook(Book book);
        Task<Result<bool>> UpdateBook(Book book);
        Task<Result<bool>> DeleteBook(int id);
        Task<Result<PriceCalculationResult>> CalculatePrice(int id);
    }
}
