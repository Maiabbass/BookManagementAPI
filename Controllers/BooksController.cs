using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookManagementAPI.Data;
using BookManagementAPI.Models;
using BookManagementAPI.DTOs;

namespace BookManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Constructor with dependency injection for database context
        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/books - Retrieve all books from the database
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetBooks()
        {
            // Retrieve all books from database and convert to DTOs
            var books = await _context.Books.ToListAsync();
            var bookDtos = books.Select(book => new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate,
                Description = book.Description,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            });

            return Ok(bookDtos);
        }

        // GET: api/books/5 - Retrieve a specific book by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<BookResponseDto>> GetBook(int id)
        {
            // Find book by primary key
            var book = await _context.Books.FindAsync(id);

            // Return 404 Not Found if book doesn't exist
            if (book == null)
            {
                return NotFound();
            }

            // Convert entity to DTO for response
            var bookDto = new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate,
                Description = book.Description,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };

            return Ok(bookDto);
        }

        // POST: api/books - Create a new book
        [HttpPost]
        public async Task<ActionResult<BookResponseDto>> PostBook(BookDto bookDto)
        {
            // Validate model state automatically from Data Annotations
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Create new book entity from DTO
            var book = new Book
            {
                Title = bookDto.Title,
                Author = bookDto.Author,
                ISBN = bookDto.ISBN,
                PublishedDate = bookDto.PublishedDate,
                Description = bookDto.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                // Add book to database context and save changes
                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                // Create response DTO
                var responseDto = new BookResponseDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    PublishedDate = book.PublishedDate,
                    Description = book.Description,
                    CreatedAt = book.CreatedAt,
                    UpdatedAt = book.UpdatedAt
                };

                // Return 201 Created with location header pointing to the new resource
                return CreatedAtAction(nameof(GetBook), new { id = book.Id }, responseDto);
            }
            catch (DbUpdateException ex)
            {
                // Handle database errors (e.g., duplicate ISBN)
                return BadRequest(new { error = "An error occurred while saving the book. Please check the data and try again." });
            }
        }

        // DELETE: api/books/5 - Delete a book by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            // Find book by primary key
            var book = await _context.Books.FindAsync(id);
            
            // Return 404 Not Found if book doesn't exist
            if (book == null)
            {
                return NotFound();
            }

            // Remove book from database context and save changes
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            // Return 204 No Content for successful deletion
            return NoContent();
        }
    }
}