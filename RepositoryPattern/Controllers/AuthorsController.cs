using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.core;
using RepositoryPattern.core.Interfaces;
using RepositoryPattern.core.Models;

namespace RepositoryPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        //with UnitOfWork
        private readonly IUnitOfWork _unitOfWork;
        public AuthorsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            return  Ok(await _unitOfWork.Authors.GetAsync(x => x.Id == id));
        }

        [HttpPost("AddAuthor")]
        public async Task<IActionResult> AddAuthor(string name)
        {
            var author = new Author { Name = name };
            await _unitOfWork.Authors.AddAsync(author);
            _unitOfWork.complete();
            return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _unitOfWork.Authors.GetAllAsync();
            return Ok(authors);
        }

        [HttpDelete("DeleteAuthor")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _unitOfWork.Authors.GetAsync(x => x.Id == id);
            if (author == null)
            {
                return NotFound();
            }
            await _unitOfWork.Authors.DeleteAsync(author);
            _unitOfWork.complete(); 
            return Ok(new { message = "Deleted" });
        }
    }
}
