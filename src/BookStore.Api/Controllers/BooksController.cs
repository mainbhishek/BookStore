using BookStore.Application.Books;
using BookStore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BookStore.Api.Controllers;
[ApiController, Route("api/[controller]")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookService _books; public BooksController(IBookService books) => _books = books;
    [HttpGet, AllowAnonymous] public async Task<ActionResult<IReadOnlyList<BookDto>>> Search([FromQuery] string? search, CancellationToken ct) => Ok(await _books.SearchAsync(search, ct));
    [HttpGet("{id:guid}"), AllowAnonymous] public async Task<ActionResult<BookDto>> Get(Guid id, CancellationToken ct) => Ok(await _books.GetAsync(id, ct));
    [HttpPost, Authorize(Roles = Roles.Admin)] public async Task<ActionResult<BookDto>> Create([FromBody] UpsertBookRequest request, CancellationToken ct)
    { if (!ModelState.IsValid) return ValidationProblem(ModelState); var book = await _books.CreateAsync(request, ct); return CreatedAtAction(nameof(Get), new { id = book.Id }, book); }
    [HttpPut("{id:guid}"), Authorize(Roles = Roles.Admin)] public async Task<ActionResult<BookDto>> Update(Guid id, [FromBody] UpsertBookRequest request, CancellationToken ct)
    { if (!ModelState.IsValid) return ValidationProblem(ModelState); return Ok(await _books.UpdateAsync(id, request, ct)); }
    [HttpDelete("{id:guid}"), Authorize(Roles = Roles.Admin)] public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    { await _books.DeleteAsync(id, ct); return NoContent(); }
}