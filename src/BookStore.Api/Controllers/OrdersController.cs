using BookStore.Api.Extensions;
using BookStore.Application.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BookStore.Api.Controllers;
[ApiController, Authorize, Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orders; public OrdersController(IOrderService orders) => _orders = orders;
    [HttpPost("checkout")] public async Task<ActionResult<OrderDto>> Checkout(CancellationToken ct) => Ok(await _orders.CheckoutAsync(User.GetUserId(), ct));
    [HttpGet] public async Task<ActionResult<IReadOnlyList<OrderDto>>> Mine(CancellationToken ct) => Ok(await _orders.GetMineAsync(User.GetUserId(), ct));
    [HttpGet("{id:guid}")] public async Task<ActionResult<OrderDto>> Get(Guid id, CancellationToken ct) => Ok(await _orders.GetMineAsync(User.GetUserId(), id, ct));
}