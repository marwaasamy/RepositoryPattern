using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.core;
using RepositoryPattern.core.Interfaces;
using RepositoryPattern.core.Models;

namespace RepositoryPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //without unitOfWork
        private readonly IGenericRepository<Book> _genericRepository;
        public BooksController(IGenericRepository<Book> genericRepository)
        {
            _genericRepository = genericRepository;
        }
        [HttpGet("GetByName")]
        public async Task<IActionResult> GetByName(string Name)
        {
            var book = await _genericRepository.GetAsync(b => b.Title == Name);
            return Ok(book);
        }

        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook(string title, int authorId)
        {
            var book = new Book { Title = title, AuthorId = authorId };
            await _genericRepository.AddAsync(book);
            await _genericRepository.SaveChanges();
            return CreatedAtAction(nameof(GetByName), new { Name = book.Title }, book);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var books = await _genericRepository.GetAllAsync(b => true);
            return Ok(books);
        }

        [HttpDelete("DeleteBook")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _genericRepository.GetAsync(x => x.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            await _genericRepository.DeleteAsync(book);
            await _genericRepository.SaveChanges();
            return Ok(new {message="Deleted"});
        }

    }
}
