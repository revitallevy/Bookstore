using BookStore.Api.Models.Common;
using BookStore.Api.Models.DTOs;
using BookStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBooksService _booksService;

        public BooksController(IBooksService booksService)
        {
            _booksService = booksService;
        }

        /// <summary>
        /// Retrieves all books from the XML file.
        /// </summary>
        /// <returns>List of books</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<BookResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<BookResponse>>> GetAll()
        {
            var books = await _booksService.GetAllAsync();
            return Ok(books);
        }

        /// <summary>
        /// Retrieves a specific book by its ISBN.
        /// </summary>
        /// <param name="isbn">Unique ISBN identifier</param>
        /// <returns>Book details</returns>
        [HttpGet("{isbn}")]
        [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookResponse>> GetByIsbn(string isbn)
        {
            var book = await _booksService.GetByIsbnAsync(isbn);
            return Ok(book);
        }

        /// <summary>
        /// Creates a new book record.
        /// </summary>
        /// <param name="request">Book details to create</param>
        /// <returns>The created book</returns>
        [HttpPost]
        [ProducesResponseType(typeof(BookResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookResponse>> Create([FromBody] CreateBookRequest request)
        {
            var createdBook = await _booksService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetByIsbn),
                new { isbn = createdBook.Isbn },
                createdBook);
        }

        /// <summary>
        /// Updates an existing book by its ISBN.
        /// </summary>
        /// <param name="isbn">Unique ISBN identifier</param>
        /// <param name="request">Updated book details</param>
        /// <returns>The updated book</returns>
        [HttpPut("{isbn}")]
        [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookResponse>> Update(string isbn, [FromBody] UpdateBookRequest request)
        {
            var updatedBook = await _booksService.UpdateAsync(isbn, request);
            return Ok(updatedBook);
        }

        /// <summary>
        /// Deletes a book by its ISBN.
        /// </summary>
        /// <param name="isbn">Unique ISBN identifier</param>
        /// <returns>No content if deletion succeeded</returns>
        [HttpDelete("{isbn}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(string isbn)
        {
            await _booksService.DeleteAsync(isbn);
            return NoContent();
        }
    }
}
