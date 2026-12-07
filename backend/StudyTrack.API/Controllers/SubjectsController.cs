using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyTrack.API.Extensions;
using StudyTrack.Application.Features.Subjects;
using StudyTrack.Application.Features.Subjects.CreateSubject;
using StudyTrack.Application.Features.Subjects.DeleteSubject;
using StudyTrack.Application.Features.Subjects.GetSubjects;
using StudyTrack.Application.Features.Subjects.UpdateSubject;

namespace StudyTrack.API.Controllers;

[Authorize]
[ApiController]
[Route("api/subjects")]
public sealed class SubjectsController : ControllerBase
{
    public sealed record SubjectRequest(string Name, string? Code);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SubjectResponse>>> GetAll(
        [FromServices] GetSubjectsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost]
    public async Task<ActionResult<SubjectResponse>> Create(
        [FromBody] SubjectRequest request,
        [FromServices] CreateSubjectHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateSubjectCommand(request.Name, request.Code);
        var result = await handler.HandleAsync(command, cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SubjectResponse>> Update(
        [FromRoute] Guid id,
        [FromBody] SubjectRequest request,
        [FromServices] UpdateSubjectHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSubjectCommand(id, request.Name, request.Code);
        var result = await handler.HandleAsync(command, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        [FromServices] DeleteSubjectHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);
        return result.ToNoContentResult(this);
    }
}
