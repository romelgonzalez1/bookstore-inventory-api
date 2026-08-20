using bookstore_inventory_api.Models;

namespace bookstore_inventory_api.Repositories.Interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<int> CreateAsync(Book book);
    }
}
