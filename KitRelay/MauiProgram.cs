using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;

namespace KitRelay;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder().UseMauiApp<App>();
        builder.Services.AddSingleton<LoanStore>();
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}
