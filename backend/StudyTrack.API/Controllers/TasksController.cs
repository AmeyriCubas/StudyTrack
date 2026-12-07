using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyTrack.API.Extensions;
using StudyTrack.Application.Features.Tasks;
using StudyTrack.Application.Features.Tasks.CreateTask;
using StudyTrack.Application.Features.Tasks.DeleteTask;
using StudyTrack.Application.Features.Tasks.GetTasks;
using StudyTrack.Application.Features.Tasks.UpdateTask;
using StudyTrack.Application.Features.Tasks.UpdateTaskStatus;
using StudyTrack.Domain.Enums;

namespace StudyTrack.API.Controllers;

[Authorize]
[ApiController]
[Route("api/tasks")]
public sealed class TasksController : ControllerBase
{
    public sealed record TaskRequest(
        Guid SubjectId,
        string Title,
        string? Description,
        DateTime DueDate);

    public sealed record UpdateStatusRequest(TaskItemStatus Status);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetAll(
        [FromQuery] TaskItemStatus? status,
        [FromQuery] Guid? subjectId,
        [FromServices] GetTasksHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new GetTasksQuery(status, subjectId);
        var result = await handler.HandleAsync(query, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponse>> Create(
        [FromBody] TaskRequest request,
        [FromServices] CreateTaskHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateTaskCommand(
            request.SubjectId,
            request.Title,
            request.Description,
            request.DueDate);

        var result = await handler.HandleAsync(command, cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskResponse>> Update(
        [FromRoute] Guid id,
        [FromBody] TaskRequest request,
        [FromServices] UpdateTaskHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTaskCommand(
            id,
            request.SubjectId,
            request.Title,
            request.Description,
            request.DueDate);

        var result = await handler.HandleAsync(command, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<TaskResponse>> UpdateStatus(
        [FromRoute] Guid id,
        [FromBody] UpdateStatusRequest request,
        [FromServices] UpdateTaskStatusHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTaskStatusCommand(id, request.Status);
        var result = await handler.HandleAsync(command, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        [FromServices] DeleteTaskHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);
        return result.ToNoContentResult(this);
    }
}
