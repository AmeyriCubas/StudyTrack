using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyTrack.API.Extensions;
using StudyTrack.Application.Features.Auth;
using StudyTrack.Application.Features.Auth.GetCurrentStudent;
using StudyTrack.Application.Features.Auth.Login;
using StudyTrack.Application.Features.Auth.Register;

namespace StudyTrack.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] RegisterCommand command,
        [FromServices] RegisterHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginCommand command,
        [FromServices] LoginHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<CurrentStudentResponse>> Me(
        [FromServices] GetCurrentStudentHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);
        return result.ToActionResult(this);
    }
}
