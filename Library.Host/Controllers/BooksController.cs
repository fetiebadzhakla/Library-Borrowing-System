using Library.BL.Services;
using Library.Host.Contracts.Books;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace Library.Host.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public BooksController(IBookService bookService, IMapper mapper)
        {
            _bookService = bookService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<BookResponse>> Create([FromBody] CreateBookRequest request, CancellationToken cancellationToken)
        {
            var book = _mapper.Map<Library.Models.Book>(request);
            var created = await _bookService.CreateAsync(book, cancellationToken);
            var response = _mapper.Map<BookResponse>(created);

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookResponse>> GetById(string id, CancellationToken cancellationToken)
        {
            var book = await _bookService.GetByIdAsync(id, cancellationToken);
            if (book == null)
            {
                return NotFound(new ProblemDetails { Title = "Book not found" });
            }

            return Ok(_mapper.Map<BookResponse>(book));
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<BookResponse>>> List(CancellationToken cancellationToken)
        {
            var books = await _bookService.GetAllAsync(cancellationToken);
            var response = books.Select(_mapper.Map<BookResponse>).ToList();
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateBookRequest request, CancellationToken cancellationToken)
        {
            var book = _mapper.Map<Library.Models.Book>(request);
            book.Id = id;

            var updated = await _bookService.UpdateAsync(book, cancellationToken);
            if (!updated)
            {
                return NotFound(new ProblemDetails { Title = "Book not found" });
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
        {
            var deleted = await _bookService.DeleteAsync(id, cancellationToken);
            if (!deleted)
            {
                return NotFound(new ProblemDetails { Title = "Book not found" });
            }

            return NoContent();
        }
    }
}
