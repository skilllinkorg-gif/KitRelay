using System.Globalization;
namespace KitRelay;
internal sealed class SettingsPage : ToolPage
{
    public SettingsPage(AppSettings prefs):base("Settings")
    {
        Text("Theme",true);var theme=new Picker{ItemsSource=new[]{"System","Light","Dark"},SelectedIndex=prefs.Theme};Body.Children.Add(theme);
        Text("Default status filter");var active=new Picker{ItemsSource=new[]{"All current","Active only"},SelectedIndex=prefs.Active?1:0};Body.Children.Add(active);
        Text("Due-soon window (1–30 days)");var days=new Entry{Text=prefs.Days.ToString(CultureInfo.InvariantCulture),Keyboard=Keyboard.Numeric,MaxLength=2};Body.Children.Add(days);
        Action("Save preferences",async()=>
        {
            if(!int.TryParse(days.Text,NumberStyles.None,CultureInfo.InvariantCulture,out var n)||n is <1 or >30)throw new InvalidDataException("Enter a whole number from 1 to 30.");
            prefs.Theme=theme.SelectedIndex;prefs.Active=active.SelectedIndex==1;prefs.Days=n;prefs.ApplyTheme();await Navigation.PopAsync();
        });
        Action("Reset preferences",async()=>
        {
            if(!await DisplayAlertAsync("Reset preferences?","This will not change your handoff records.","Reset","Cancel"))return;
            prefs.Theme=0;prefs.Active=false;prefs.Days=3;prefs.Sort=0;prefs.ApplyTheme();await Navigation.PopAsync();
        });
    }
}
