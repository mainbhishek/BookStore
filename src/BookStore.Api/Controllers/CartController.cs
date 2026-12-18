using BookStore.Api.Extensions;
using BookStore.Application.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BookStore.Api.Controllers;
[ApiController, Authorize, Route("api/[controller]")]
public sealed class CartController : ControllerBase
{
    private readonly ICartService _cart; public CartController(ICartService cart) => _cart = cart;
    [HttpGet] public async Task<ActionResult<CartDto>> Get(CancellationToken ct) => Ok(await _cart.GetAsync(User.GetUserId(), ct));
    [HttpPost("items")] public async Task<ActionResult<CartDto>> Add([FromBody] AddCartItemRequest request, CancellationToken ct)
    { if (!ModelState.IsValid) return ValidationProblem(ModelState); return Ok(await _cart.AddAsync(User.GetUserId(), request, ct)); }
    [HttpPut("items/{itemId:guid}")] public async Task<ActionResult<CartDto>> Update(Guid itemId, [FromBody] UpdateCartItemRequest request, CancellationToken ct)
    { if (!ModelState.IsValid) return ValidationProblem(ModelState); return Ok(await _cart.UpdateAsync(User.GetUserId(), itemId, request, ct)); }
    [HttpDelete("items/{itemId:guid}")] public async Task<IActionResult> Remove(Guid itemId, CancellationToken ct)
    { await _cart.RemoveAsync(User.GetUserId(), itemId, ct); return NoContent(); }
}