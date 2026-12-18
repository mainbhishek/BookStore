using BookStore.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BookStore.Api.Controllers;
[ApiController, Route("api/[controller]"), AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth; public AuthController(IAuthService auth) => _auth = auth;
    [HttpPost("register")] public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    { if (!ModelState.IsValid) return ValidationProblem(ModelState); return Created(string.Empty, await _auth.RegisterAsync(request, ct)); }
    [HttpPost("login")] public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    { if (!ModelState.IsValid) return ValidationProblem(ModelState); return Ok(await _auth.LoginAsync(request, ct)); }
}