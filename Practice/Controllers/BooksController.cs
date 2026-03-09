using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice.Models;
using Practice.Data;
using System.Runtime.Serialization;

namespace Practice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationContext _context;


        public BooksController(ApplicationContext context)
        {
            _context = context;

            if (!_context.Books.Any())
            {
                _context.Books.AddRange(
                    new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Classic", Price = 10.99m, Description = "A classic American novel set in the Jazz Age" },
                    new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", Genre = "Classic", Price = 8.99m, Description = "A gripping tale of racial injustice and childhood innocence" },
                    new Book { Title = "1984", Author = "George Orwell", Genre = "Dystopian", Price = 9.99m, Description = "A dystopian social science fiction novel and cautionary tale" }
                );
                _context.SaveChanges();
            }
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> Get(
            [FromQuery] string? title,
            [FromQuery] string? author,
            [FromQuery] string? genre)
        {
            var query = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(b => b.Title.Contains(title));
            }

            if (!string.IsNullOrEmpty(author))
            {
                query = query.Where(b => b.Author.Contains(author));
            }

            if (!string.IsNullOrEmpty(genre))
            {
                query = query.Where(b => b.Genre.Contains(genre));
            }

            var books = await query.ToListAsync();

            if (!books.Any())
            {
                return NotFound();
            }

            return new ObjectResult(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> Get(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return new ObjectResult(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> Post(Book book)
        {
            if (book == null)
            {
                ModelState.AddModelError("Book", "Book cannot be null.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return Ok(book);
        }

        [HttpPut]
        public async Task<ActionResult<Book>> Put(Book book)
        {
            if (book == null)
            {
                ModelState.AddModelError("Book", "Book cannot be null.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingBook = await _context.Books.FindAsync(book.Id);
            if (existingBook == null)
            {
                return NotFound();
            }
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Genre = book.Genre;
            existingBook.Price = book.Price;
            existingBook.Description = book.Description;
            _context.Books.Update(existingBook);
            await _context.SaveChangesAsync();
            return Ok(existingBook);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }
    }
}