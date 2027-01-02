namespace ScheduleSync.Backend.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddBackend();

        var app = builder.Build();

        app.MapBackend();

        app.Run();
    }
}
