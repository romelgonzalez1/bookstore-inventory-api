using bookstore_inventory_api.Models;
using bookstore_inventory_api.Repositories;
using bookstore_inventory_api.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace bookstore_inventory_api.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {

        private readonly IBookRepository _bookRepository;

        public BooksController(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookRepository.GetAllAsync();
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            try
            {
                var newId = await _bookRepository.CreateAsync(book);
                book.Id = newId;

                return CreatedAtAction(nameof(GetAll), new { id = newId }, book);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
        