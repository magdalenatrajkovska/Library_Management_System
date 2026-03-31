using Library.Domain.DTOs.Book;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Create(BookCreateDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok();
        }

        [HttpPost("from-isbn")]
        public async Task<IActionResult> CreateFromIsbn(
            [FromQuery] string isbn,
            [FromQuery] int totalCopies,
            [FromQuery] int authorId)
        {
            return Ok(await _service.CreateFromIsbnAsync(isbn, totalCopies));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, BookUpdateDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
