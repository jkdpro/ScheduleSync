using ScheduleSync.Backend.Api;
using ScheduleSync.Frontend.RazorPages;

namespace ScheduleSync.Host.Combined;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddFrontend();
        builder.Services.AddBackend();

        var app = builder.Build();

        app.MapBackend();
        app.MapFrontend();

        app.Run();
    }
}
