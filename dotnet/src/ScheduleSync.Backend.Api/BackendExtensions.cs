namespace ScheduleSync.Backend.Api;

public static class BackendExtensions
{
    public static IServiceCollection AddBackend(this IServiceCollection services)
    {
        services.AddOpenApi();
        services.AddProblemDetails();
        return services;
    }

    public static WebApplication MapBackend(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapGet("/api/status", (CancellationToken cancellationToken) =>
                TypedResults.Text("ScheduleSync backend stub"))
            .WithName("GetStatus")
            .WithSummary("Get the backend stub status")
            .WithDescription("Returns a placeholder response while the backend is being developed.");

        return app;
    }
}
