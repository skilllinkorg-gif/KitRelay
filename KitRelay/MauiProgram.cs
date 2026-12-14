using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;
namespace KitRelay;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var b=MauiApp.CreateBuilder().UseMauiApp<App>();
        b.Services.AddSingleton<LoanStore>();b.Services.AddSingleton<AppSettings>();b.Services.AddSingleton<MainPage>();return b.Build();
    }
}
