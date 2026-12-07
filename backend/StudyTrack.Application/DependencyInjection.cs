using Microsoft.Extensions.DependencyInjection;
using StudyTrack.Application.Features.Auth.GetCurrentStudent;
using StudyTrack.Application.Features.Auth.Login;
using StudyTrack.Application.Features.Auth.Register;
using StudyTrack.Application.Features.Subjects.CreateSubject;
using StudyTrack.Application.Features.Subjects.DeleteSubject;
using StudyTrack.Application.Features.Subjects.GetSubjects;
using StudyTrack.Application.Features.Subjects.UpdateSubject;
using StudyTrack.Application.Features.Tasks.CreateTask;
using StudyTrack.Application.Features.Tasks.DeleteTask;
using StudyTrack.Application.Features.Tasks.GetTasks;
using StudyTrack.Application.Features.Tasks.UpdateTask;
using StudyTrack.Application.Features.Tasks.UpdateTaskStatus;

namespace StudyTrack.Application;

/// <summary>
/// Registers Application layer use case handlers into the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<RegisterHandler>();
        services.AddScoped<LoginHandler>();
        services.AddScoped<GetCurrentStudentHandler>();

        services.AddScoped<CreateSubjectHandler>();
        services.AddScoped<GetSubjectsHandler>();
        services.AddScoped<UpdateSubjectHandler>();
        services.AddScoped<DeleteSubjectHandler>();

        services.AddScoped<CreateTaskHandler>();
        services.AddScoped<GetTasksHandler>();
        services.AddScoped<UpdateTaskHandler>();
        services.AddScoped<UpdateTaskStatusHandler>();
        services.AddScoped<DeleteTaskHandler>();

        return services;
    }
}
