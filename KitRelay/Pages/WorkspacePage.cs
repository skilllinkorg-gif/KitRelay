namespace KitRelay;
internal sealed class WorkspacePage : FormScreen
{
 private readonly Store store;
 public WorkspacePage(Store store):base("Tools",false){this.store=store;Draw();}
 protected override void OnAppearing(){base.OnAppearing();Draw();}
 private void Draw()
 {
  Reset();Add(Ui.Hero("DEVICE WORKSPACE","Operations tools","Reports, local data and preferences.","tools_mark.png"));
  Say("Review your workspace",true);
  Action("Operations report",()=>Push(new ReportsPage(store)),true);
  Action("Borrower directory",()=>Push(new BorrowersPage(store)));
  Action("Activity history",()=>Push(new HistoryPage(store)));
  Say("Data and appearance",true);
  Action("Backup, import and CSV reports",()=>Push(new TransferPage(store)));
  Action("Preferences and appearance",()=>Push(new PreferencePage()));
  Action("About and quick guide",()=>Push(new AboutPage()));
 }
}
internal sealed class TransferPage : FormScreen
{
 public TransferPage(Store store):base("Backup and export")
 {
  Reset();Add(Ui.Hero("PORTABLE DATA","Backup & export","Keep a copy outside this app before uninstalling.","files_mark.png"));
  Say("JSON backups include equipment and loans, not photos, settings, audit history or deletion markers. Files may contain borrower names and notes.");
  Action("Share JSON backup",async()=>await Sharing.ExportAsync(await store.SnapshotAsync()),true);
  Action("Import JSON backup",async()=>
  {
   var json=await Sharing.PickBackupAsync();if(json is null)return;
   if(!await DisplayAlertAsync("Merge backup?",$"Validated {json.Loans.Count} handoffs and {json.Catalog?.Count??0} catalog records. Existing IDs and tags will not be overwritten.","Merge","Cancel"))return;
   var result=await store.ImportAsync(json);await DisplayAlertAsync("Import complete",$"Added {result.Loans} handoffs and {result.Catalog} catalog entries. Existing or locally deleted records were skipped.","OK");
  });
  Say("Spreadsheet reports",true);
  Action("Share handoffs CSV",async()=>await Sharing.LoansCsv(await store.ReadAsync()));
  Action("Share inventory CSV",async()=>await Sharing.StockCsv(await store.InventoryAsync()));
 }
}
internal sealed class PreferencePage : FormScreen
{
 public PreferencePage():base("Preferences")
 {
  Reset();Add(Ui.Hero("PERSONALIZE","Preferences","These settings are stored only on this device.","tools_mark.png"));
  var theme=new Picker{ItemsSource=new[]{"System","Light","Dark"},SelectedIndex=Settings.Mode};
  Add(Ui.Card(Ui.Stack(Ui.Text("Appearance",16,true),theme)));
  var active=new Switch{IsToggled=Settings.Active};SemanticProperties.SetDescription(active,"Show active loans by default");
  var art=new Switch{IsToggled=Settings.Artwork};SemanticProperties.SetDescription(art,"Show decorative artwork");
  Add(Ui.Card(Ui.Stack(Ui.Pair(Ui.Text("Active loans by default"),active,true),Ui.Pair(Ui.Text("Show artwork"),art,true))));
  var look=Field("Due-soon window (1–30 days)",Settings.Days.ToString(),2,true);
  var defaultDue=Field("Default checkout length (1–90 days)",Settings.DefaultDays.ToString(),2,true);
  Action("Save preferences",async()=>
  {
   var horizon=Number(look.Text,1,30);var length=Number(defaultDue.Text,1,90);
   Settings.Mode=theme.SelectedIndex;Settings.Active=active.IsToggled;Settings.Artwork=art.IsToggled;Settings.Days=horizon;Settings.DefaultDays=length;Settings.Apply();await Back();
  },true);
  Action("Reset preferences",async()=>
  {
   if(!await DisplayAlertAsync("Reset preferences?","Loans, equipment and photos will be kept.","Reset","Cancel"))return;
   Settings.Mode=0;Settings.Active=false;Settings.Sort=0;Settings.Days=3;Settings.DefaultDays=1;Settings.Artwork=true;Settings.Apply();await Back();
  });
 }
}
internal sealed class AboutPage : FormScreen
{
 public AboutPage():base("About KitRelay")
 {
  Reset();Add(Ui.Hero("VERSION 4.0.0","KitRelay","An offline equipment desk for labs and student teams.","brand_mark.png"));
  Say("Get started",true);Say("1. Add a tagged pool of equipment in Stock.\n2. Check out equipment to a borrower from Loans or Stock.\n3. Open Agenda to see the next returns.\n4. Record a full or partial return on the handoff details page.\n5. Export a backup from Tools.");
  Say("Data stays on this device",true);Say("Records and audit entries live in SQLite. Preferences remember how the app opens. Photos are local files. Sharing opens the Android share sheet so you choose the destination.");
  Say("Switching tabs preserves each tab’s open page. Use Android Back or the in-content Back button to move up a level.");
 }
}
