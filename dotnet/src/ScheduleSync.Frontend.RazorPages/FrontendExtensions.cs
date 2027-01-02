namespace ScheduleSync.Frontend.RazorPages;

public static class FrontendExtensions
{
    public static IServiceCollection AddFrontend(this IServiceCollection services)
    {
        services.AddRazorPages().AddApplicationPart(typeof(Program).Assembly);
        return services;
    }

    public static WebApplication MapFrontend(this WebApplication app)
    {
        app.MapRazorPages();
        return app;
    }
}
