using bookstore_inventory_api.Models;
using bookstore_inventory_api.Repositories.Interfaces;
using Dapper;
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

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            var sql = "SELECT * FROM book";
            return await _dbConnection.QueryAsync<Book>(sql);
        }

        public async Task<int> CreateAsync(Book book)
        {
            var sql = @"
                INSERT INTO book (title, author, isbn, cost_usd, stock_quantity, category, supplier_country) 
                VALUES (@Title, @Author, @Isbn, @CostUsd, @StockQuantity, @Category, @SupplierCountry) 
                RETURNING id;";

            return await _dbConnection.ExecuteScalarAsync<int>(sql, book);
        }

    }
}
