using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MMP.Api.Common;
using MMP.Api.Contracts;
using MMP.Application.Abstractions.Messaging;
using MMP.Application.Auth;

namespace MMP.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(
    ICommandHandler<RegisterUserCommand, AuthResult> registerUser,
    ICommandHandler<LoginUserCommand, AuthResult> loginUser) : ControllerBase
    {
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResult), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AuthResult>> Register(RegisterRequest request, CancellationToken ct)
        {
            var result = await registerUser.Handle(
                new RegisterUserCommand(request.Email, request.DisplayName, request.Password), ct);

            return CreatedAtAction(nameof(Me), result);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResult>> Login(LoginRequest request, CancellationToken ct) =>
            Ok(await loginUser.Handle(new LoginUserCommand(request.Email, request.Password), ct));

        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<object> Me() => Ok(new
        {
            UserId = User.GetUserId(),
            Email = User.Identity?.Name ?? string.Empty
        });
    }
}
