namespace ScheduleSync.Frontend.RazorPages;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddFrontend();

        var app = builder.Build();

        app.MapFrontend();

        app.Run();
    }
}
