using bookstore_inventory_api.Models;
using bookstore_inventory_api.Helpers;

namespace bookstore_inventory_api.Repositories.Interfaces
{
    public interface IBookRepository
    {
        Task<Result<IEnumerable<Book>>> GetBooks(int? page = null, int? pageSize = null);
        Task<Result<Book>> GetBookById(int id);
        Task<Result<Book>> GetBookByIsbn(string isbn);
        Task<Result<IEnumerable<Book>>> GetBooksByCategory(string category);
        Task<Result<IEnumerable<Book>>> GetLowStockBooks(int threshold);
        Task<Result<int>> CreateAsync(Book book);
        Task<Result<bool>> UpdateBook(Book book);
        Task<Result<bool>> DeleteBook(int id);
        Task<Result<bool>> UpdateSellingPriceAsync(int id, decimal sellingPrice);
    }
}
