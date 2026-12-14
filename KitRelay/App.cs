using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
using AndroidPlatform=Microsoft.Maui.Controls.PlatformConfiguration.Android;
namespace KitRelay;
public sealed class App : Microsoft.Maui.Controls.Application
{
 private readonly Store store=new();
 public App()=>UserAppTheme=Settings.Theme;
 protected override Microsoft.Maui.Controls.Window CreateWindow(IActivationState? activationState)
 {
  var tabs=new Microsoft.Maui.Controls.TabbedPage();
  tabs.On<AndroidPlatform>().SetToolbarPlacement(ToolbarPlacement.Bottom);
  tabs.On<AndroidPlatform>().DisableSwipePaging();
  tabs.SetAppThemeColor(Microsoft.Maui.Controls.TabbedPage.BarBackgroundColorProperty,Colors.White,Color.FromArgb("#152637"));
  tabs.SetAppThemeColor(Microsoft.Maui.Controls.TabbedPage.SelectedTabColorProperty,Color.FromArgb("#05645E"),Color.FromArgb("#73E7D3"));
  tabs.SetAppThemeColor(Microsoft.Maui.Controls.TabbedPage.UnselectedTabColorProperty,Color.FromArgb("#526379"),Color.FromArgb("#B3C5D9"));
  
  void Add(ContentPage page, string title, string icon)
    {
        // Hide the native top bar on the tab's first page.
        Microsoft.Maui.Controls.NavigationPage.SetHasNavigationBar(page, false);

        var navigation = new Microsoft.Maui.Controls.NavigationPage(page)
        {
            Title = title,
            IconImageSource = icon
        };

        // Apply the same rule to detail and edit pages opened in this tab.
        navigation.Pushed += (_, args) =>
            Microsoft.Maui.Controls.NavigationPage.SetHasNavigationBar(args.Page, false);

        tabs.Children.Add(navigation);
    }
  Add(new LoansPage(store),"Loans","nav_loans.png");
  Add(new InventoryPage(store),"Stock","nav_stock.png");
  Add(new AgendaPage(store),"Agenda","nav_agenda.png");
  Add(new WorkspacePage(store),"Tools","nav_tools.png");
  var window=new Microsoft.Maui.Controls.Window(tabs);
  Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.Application.SetWindowSoftInputModeAdjust(window,WindowSoftInputModeAdjust.Resize);
  return window;
 }
}
