using Microsoft.Maui.Hosting;
namespace KitRelay;
public static class MauiProgram
{
 public static MauiApp CreateMauiApp()=>MauiApp.CreateBuilder().UseMauiApp<App>().Build();
}
