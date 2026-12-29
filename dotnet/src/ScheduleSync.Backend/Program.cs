namespace ScheduleSync.Backend;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddOpenApi();
        builder.Services.AddProblemDetails();

        var app = builder.Build();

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

        app.Run();
    }
}
