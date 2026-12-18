using BookStore.Api.Extensions;
using BookStore.Application.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Api.Controllers;

[ApiController, Route("api/books/{bookId:guid}/reviews")]
public sealed class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviews;
    public ReviewsController(IReviewService reviews) => _reviews = reviews;

    [HttpGet, AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> List(Guid bookId, CancellationToken ct)
        => Ok(await _reviews.GetForBookAsync(bookId, ct));

    [HttpPost, Authorize]
    public async Task<ActionResult<ReviewDto>> Create(Guid bookId, [FromBody] CreateReviewRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var review = await _reviews.CreateAsync(User.GetUserId(), bookId, request, ct);
        return CreatedAtAction(nameof(List), new { bookId }, review);
    }
}
