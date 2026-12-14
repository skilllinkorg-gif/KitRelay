using System.Globalization;
namespace KitRelay;
internal sealed class ReportsPage(Store store) : FormScreen("Operations report")
{
 protected override async void OnAppearing(){base.OnAppearing();await Work(Draw,message:"Calculating report…");}
 private async Task Draw()
 {
  var data=await store.SnapshotAsync();var rows=data.Loans;var catalog=data.Catalog??[];var open=rows.Where(x=>!x.Returned).ToList();var date=DateTime.Today;
  Reset();Add(Ui.Hero("OPERATIONS REPORT","Stock and returns","A current snapshot of the records on this device.","report_mark.png"));
  Add(Ui.Pair(Ui.Stat("Units out",open.Sum(x=>(long)x.Quantity).ToString()),Ui.Stat("Overdue records",open.Count(x=>x.DueDate<date).ToString())));
  Add(Ui.Pair(Ui.Stat("Catalog pools",catalog.Count.ToString()),Ui.Stat("In service",catalog.Sum(x=>(long)x.Service).ToString())));
  Add(Ui.Pair(Ui.Stat("Returned records",rows.Count(x=>x.Returned).ToString()),Ui.Stat("Archived open",open.Count(x=>x.Archived).ToString())));
  var total=catalog.Sum(x=>(long)x.Total);var service=catalog.Sum(x=>(long)x.Service);
  var tags=catalog.Select(x=>x.Tag).ToHashSet(StringComparer.OrdinalIgnoreCase);var tracked=open.Where(x=>tags.Contains(x.Tag)).Sum(x=>(long)x.Quantity);
  Add(Ui.Stat("Usable catalog units checked out",total>service?$"{tracked} / {total-service}":"No usable catalog stock",total>service?(double)tracked/(total-service):null));
  Say("Checked out by category",true);
  var groups=open.GroupBy(x=>string.IsNullOrWhiteSpace(x.Category)?"Uncategorized":x.Category,StringComparer.OrdinalIgnoreCase)
   .Select(g=>new{g.Key,Units=g.Sum(x=>(long)x.Quantity)}).OrderByDescending(g=>g.Units).Take(20).ToList();
  if(groups.Count==0)Say("No outstanding units.");
  foreach(var g in groups)Add(Ui.Stat(g.Key,$"{g.Units} unit(s)",groups[0].Units>0?(double)g.Units/groups[0].Units:null));
  Action("Open export options",()=>Push(new TransferPage(store)));
 }
}
internal sealed class HistoryPage : TileScreen
{
 private readonly Store store;private readonly Guid? id;
 public HistoryPage(Store store,Guid? id=null):base("Activity history")
 {
  this.store=store;this.id=id;Top.Children.Add(BackButton());Top.Children.Add(Ui.Hero("AUDIT TRAIL","Activity history","The most recent 200 actions, newest first.","report_mark.png"));Show([],"Loading activity.");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(Load);}
 private async Task Load()=>Show((await store.HistoryAsync(id)).Select(x=>new Tile(x.Action,x.Item+" · "+Local(x.Utc),"report_mark.png")),"No activity recorded.");
 private static string Local(string text)=>DateTimeOffset.TryParse(text,CultureInfo.InvariantCulture,DateTimeStyles.None,out var d)?d.ToLocalTime().ToString("dd MMM yyyy, HH:mm"):text;
}
internal sealed class BorrowersPage : TileScreen
{
 private readonly Store store;
 private readonly SearchBar search=new(){Placeholder="Find a borrower by name"};private List<Loan> rows=[];
 public BorrowersPage(Store store):base("Borrower directory")
 {
  this.store=store;Top.Children.Add(BackButton());Top.Children.Add(Ui.Hero("LOAN DIRECTORY","Borrowers","Groups are based on saved borrower names. Matching names are grouped together.","people_mark.png"));Top.Children.Add(search);
  search.TextChanged+=(_,_)=>Debounce(Draw);Show([],"Loading borrower records.");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(async()=>{rows=await store.ReadAsync();Draw();});}
 private void Draw()=>Show(rows.GroupBy(x=>x.Borrower,StringComparer.OrdinalIgnoreCase).Where(g=>g.Key.Contains(search.Text??"",StringComparison.OrdinalIgnoreCase)).OrderBy(g=>g.Key)
  .Select(g=>new Tile(g.Key,$"{g.Where(x=>!x.Returned).Sum(x=>(long)x.Quantity)} unit(s) out · {g.Count()} handoff(s)","people_mark.png",()=>Push(new BorrowerDetail(store,g.Key)))),"No matching borrowers.");
}
internal sealed class BorrowerDetail : TileScreen
{
 private readonly Store store;private readonly string name;
 public BorrowerDetail(Store store,string name):base("Borrower handoffs")
 {
  this.store=store;this.name=name;Top.Children.Add(BackButton());Top.Children.Add(Ui.Hero("BORROWER HANDOFFS",name,"Includes archived and returned records.","people_mark.png"));Show([],"Loading handoffs.");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(async()=>Show((await store.ReadAsync()).Where(x=>string.Equals(x.Borrower,name,StringComparison.OrdinalIgnoreCase)).OrderBy(x=>x.Returned).ThenBy(x=>x.DueDate).Select(x=>LoansPage.LoanTile(x,()=>Push(new LoanDetail(store,x.Id)))),"No matching handoffs."));}
}
