using bookstore_inventory_api.Models;
using bookstore_inventory_api.Repositories;
using bookstore_inventory_api.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using bookstore_inventory_api.Helpers;
using bookstore_inventory_api.Services.Interfaces;

namespace bookstore_inventory_api.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {

        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? page = null, [FromQuery] int? pageSize = null)
        {
            var result = await _bookService.GetBooks(page, pageSize);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, new { message = result.Message });
            }

            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bookService.GetBookById(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, new { message = result.Message });
            }

            return Ok(result.Value);
        }

        [HttpGet("search")]
        public async Task<IActionResult> GetByCategory([FromQuery] string category)
        {
            var result = await _bookService.GetBooksByCategory(category);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, new { message = result.Message });
            }

            return Ok(result.Value);
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockBooks([FromQuery] int threshold)
        {
            var result = await _bookService.GetLowStockBooks(threshold);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, new { message = result.Message });
            }

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            var vaidationResult = book.Validate();

            if (!vaidationResult.IsSuccess)
            {
                return StatusCode(vaidationResult.StatusCode ?? 400, new { message = vaidationResult.Message });
            }

            var result = await _bookService.CreateBook(book);

            if (result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 200, new { value = result.Value });

            }

            return StatusCode(result.StatusCode ?? 500, new { message = result.Message });


        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book book)
        {
            var validationResult = book.ValidateUpdate();

            if (!validationResult.IsSuccess)
            {
                return StatusCode(validationResult.StatusCode ?? 400, new { message = validationResult.Message });
            }

            book.Id = id;

            var result = await _bookService.UpdateBook(book);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, new { message = result.Message });
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bookService.DeleteBook(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, new { message = result.Message });
            }

            return Ok(result.Value);
        }

        [HttpGet("{id}/calculate-price")]
        public async Task<IActionResult> CalculatePrice(int id)
        {
            var result = await _bookService.CalculatePrice(id);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, new { message = result.Message });
            }

            return Ok(result.Value);
        }

    }
}
        