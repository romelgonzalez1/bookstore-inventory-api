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

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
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
    }
}
