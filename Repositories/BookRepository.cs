using bookstore_inventory_api.Helpers;
using bookstore_inventory_api.Models;
using bookstore_inventory_api.Repositories.Interfaces;
using Dapper;
using Npgsql;
using System.Data;

namespace bookstore_inventory_api.Repositories
{
    public class BookRepository : IBookRepository
    {

        private readonly IDbConnection _dbConnection;

        public BookRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Result<IEnumerable<Book>>> GetBooks(int? page = null, int? pageSize = null)
        {
            try
            {
                if (page.HasValue && pageSize.HasValue)
                {
                    var offset = (page.Value - 1) * pageSize.Value;
                    var sql = "SELECT * FROM book ORDER BY id LIMIT @PageSize OFFSET @Offset";
                    var books = await _dbConnection.QueryAsync<Book>(sql, new { PageSize = pageSize.Value, Offset = offset });
                    if (books != null)
                    {
                        return Result<IEnumerable<Book>>.Success(books, 200);
                    }
                    return Result<IEnumerable<Book>>.Fail(new Exception("No books found."), 404, "No books found.");
                }
                else
                {

                    var sql = "SELECT * FROM book";
                    var books = await _dbConnection.QueryAsync<Book>(sql);

                    if (books != null)
                    {
                        return Result<IEnumerable<Book>>.Success(books);
                    }

                    return Result<IEnumerable<Book>>.Fail(new Exception("No books found."), 404, "No books found.");

                }
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Book>>.Fail(ex, 500, "An unexpected error occurred while retrieving books.");
            }


        }

        public async Task<Result<Book>> GetBookById(int id)
        {
            var sql = "SELECT * FROM book WHERE id = @Id";
            try
            {
                var book = await _dbConnection.QuerySingleOrDefaultAsync<Book>(sql, new { Id = id });
                if (book != null)
                {
                    return Result<Book>.Success(book);
                }
                return Result<Book>.Fail(new Exception("Book not found."), 404, "Book not found.");
            }
            catch (Exception ex)
            {
                return Result<Book>.Fail(ex, 500, "An unexpected error occurred while retrieving the book.");
            }
        }

        public async Task<Result<Book>> GetBookByIsbn(string isbn)
        {
            var sql = "SELECT * FROM book WHERE isbn = @Isbn";
            try
            {
                var book = await _dbConnection.QuerySingleOrDefaultAsync<Book>(sql, new { Isbn = isbn });
                if (book != null)
                {
                    return Result<Book>.Success(book);
                }
                return Result<Book>.Fail(new Exception("Book not found."), 404, "Book not found.");
            }
            catch (Exception ex)
            {
                return Result<Book>.Fail(ex, 500, "An unexpected error occurred while retrieving the book.");
            }
        }

        public async Task<Result<IEnumerable<Book>>> GetBooksByCategory(string category)
        {
            var sql = "SELECT * FROM book WHERE category = @Category";
            try
            {
                var books = await _dbConnection.QueryAsync<Book>(sql, new { Category = category });
                if (books != null)
                {
                    return Result<IEnumerable<Book>>.Success(books);
                }
                return Result<IEnumerable<Book>>.Fail(new Exception("No books found in this category."), 404, "No books found in this category.");
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Book>>.Fail(ex, 500, "An unexpected error occurred while retrieving the book.");
            }
        }

        public async Task<Result<IEnumerable<Book>>> GetLowStockBooks(int threshold)
        {
            var sql = "SELECT * FROM book WHERE stock_quantity < @Threshold";
            try
            {
                var books = await _dbConnection.QueryAsync<Book>(sql, new { Threshold = threshold });
                if (books != null)
                {
                    return Result<IEnumerable<Book>>.Success(books);
                }
                return Result<IEnumerable<Book>>.Fail(new Exception("No books found below the specified stock threshold."), 404, "No books found below the specified stock threshold.");
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Book>>.Fail(ex, 500, "An unexpected error occurred while retrieving the book.");
            }
        }

        public async Task<Result<int>> CreateAsync(Book book)
        {
            var sql = @"
                INSERT INTO book (title, author, isbn, cost_usd, stock_quantity, category, supplier_country) 
                VALUES (@Title, @Author, @Isbn, @CostUsd, @StockQuantity, @Category, @SupplierCountry) 
                RETURNING id;";

            try
            {
                var id = await _dbConnection.ExecuteScalarAsync<int>(sql, book);

                return Result<int>.Success(id, 201);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                return Result<int>.Fail(ex, 400, "A book with this ISBN already exists.");
            }
            catch (Exception ex)
            {
                return Result<int>.Fail(ex, 500, "An unexpected error occurred while creating the book.");
            }

        }

        public async Task<Result<bool>> UpdateBook(Book book)
        {
            var sql = @"
                        UPDATE book 
                        SET title = @Title, 
                            author = @Author, 
                            isbn = @Isbn, 
                            cost_usd = @CostUsd, 
                            stock_quantity = @StockQuantity, 
                            category = @Category, 
                            supplier_country = @SupplierCountry,
                            updated_at = CURRENT_TIMESTAMP
                        WHERE id = @Id;";

            try
            {

                var rowsAffected = await _dbConnection.ExecuteAsync(sql, book);

                return Result<bool>.Success(rowsAffected > 0);

            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                return Result<bool>.Fail(ex, 400, "A book with this ISBN already exists.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail(ex, 500, "An unexpected error occurred while updating the book.");
            }
        }

        public async Task<Result<bool>> DeleteBook(int id)
        {
            var sql = "DELETE FROM book WHERE id = @Id";
            try
            {
                var rowsAffected = await _dbConnection.ExecuteAsync(sql, new { Id = id });
                if (rowsAffected > 0)
                {
                    return Result<bool>.Success(true);
                }
                else
                {
                    return Result<bool>.Fail(new Exception("Book not found."), 404, "Book not found.");
                }
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail(ex, 500, "An unexpected error occurred while deleting the book.");
            }

        }

        public async Task<Result<bool>> UpdateSellingPriceAsync(int id, decimal sellingPrice)
        {
            try
            {
                var sql = "UPDATE book SET selling_price_local = @Price, updated_at = CURRENT_TIMESTAMP WHERE id = @Id;";
                var rowsAffected = await _dbConnection.ExecuteAsync(sql, new { Id = id, Price = sellingPrice });

                if(rowsAffected > 0)
                {
                    return Result<bool>.Success(true);
                }

                return Result<bool>.Fail(new Exception("Book not found."), 404, "Book not found.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail(ex, 500, "An unexpected error occurred while updating the selling price.");
            }

        }
    }
}
