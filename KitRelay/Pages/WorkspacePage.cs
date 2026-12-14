namespace KitRelay;
internal sealed class WorkspacePage : ToolPage
{
    public WorkspacePage(LoanStore store,AppSettings prefs):base("Workspace")
    {
        Body.Children.Add(KitDesign.Card(new VerticalStackLayout{Spacing=5,Children={KitDesign.Label("KitRelay workspace",23,true),KitDesign.Label("Equipment, returns, reports and local tools",14,false,true)}}));
        Text("Operations",true);
        Action("Equipment catalog",()=>Navigation.PushAsync(new InventoryPage(store)));
        Action("Return agenda",async()=>await Navigation.PushAsync(new AgendaPage(await store.ReadAsync(),prefs.Days,store)));
        Action("Reports",async()=>await Navigation.PushAsync(new ReportsPage(await store.ReadAsync(),prefs.Days)));
        Action("Activity history",async()=>await Navigation.PushAsync(new HistoryPage(await store.LogAsync())));
        Text("Data and preferences",true);
        Action("Backup and export",()=>Navigation.PushAsync(new TransferPage(store)));
        Action("Settings",()=>Navigation.PushAsync(new SettingsPage(prefs)));
        Action("About this device’s workspace",()=>DisplayAlertAsync("KitRelay 3.0","Works offline. Records and stock live in SQLite on this device. Preferences are local. Export a JSON backup to keep a copy elsewhere.","OK"));
    }
}
