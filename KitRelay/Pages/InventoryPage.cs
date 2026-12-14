namespace KitRelay;
internal sealed class InventoryPage : TileScreen
{
 private readonly Store store;
 private readonly SearchBar search=new(){Placeholder="Search tags, equipment, location"};
 private readonly Picker filter=new(){ItemsSource=new[]{"All equipment","Available","Low stock","In service","Checked out"},SelectedIndex=0};
 private readonly Label count=Ui.Text("",13,false,true);
 private readonly VerticalStackLayout hero=new();
 private List<Stock> rows=[];
 public InventoryPage(Store store):base("Stock")
 {
  this.store=store;Top.Children.Add(hero);Top.Children.Add(search);
  Top.Children.Add(Ui.Pair(filter,Act("+ Add equipment",()=>Push(new EquipmentEditor(store,null)),true)));
  Top.Children.Add(Ui.Pair(count,Act("Refresh",Load,false,false,"Loading stock…"),true));
  filter.SelectedIndexChanged+=(_,_)=>Draw();search.TextChanged+=(_,_)=>Debounce(Draw);Show([],"Loading stock.");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(Load,message:"Loading stock…");}
 private async Task Load()
 {
  rows=await store.InventoryAsync();hero.Children.Clear();
  hero.Children.Add(Ui.Hero("STOCKROOM","Equipment catalog",$"{rows.Sum(x=>x.Available)} available · {rows.Count(x=>x.Low)} low-stock items","stock_mark.png"));Draw();
 }
 private void Draw()
 {
  var term=(search.Text??"").Trim();
  var view=rows.Where(x=>(filter.SelectedIndex switch{1=>x.Available>0,2=>x.Low,3=>x.Item.Service>0,4=>x.Out>0,_=>true})&&
   new[]{x.Item.Name,x.Item.Tag,x.Item.Location,x.Item.Category}.Any(t=>t.Contains(term,StringComparison.OrdinalIgnoreCase))).ToList();
  count.Text=$"{view.Count} shown / {rows.Count} catalog entries";
  Show(view.Select(x=>new Tile(x.Item.Name,$"{x.Item.Tag} · {x.Available}/{x.Item.Total} available · {x.Out} out · {x.Item.Service} in service","stock_mark.png",()=>Push(new EquipmentDetail(store,x.Item.Tag)),x.Low?"Low stock":null)),"Add catalog equipment or try another filter.");
 }
}
internal sealed class EquipmentEditor : FormScreen
{
 public EquipmentEditor(Store store,Equipment? existing):base(existing is null?"Add equipment":"Edit equipment")
 {
  Reset();Add(Ui.Hero("STOCK MANAGEMENT",Title??"Equipment","Use one tag for each pool of interchangeable units.","stock_mark.png"));
  var tag=Field("Asset tag",existing?.Tag,40);tag.IsReadOnly=existing is not null;
  var name=Field("Equipment name",existing?.Name);var cat=Field("Category",existing?.Category,40);
  var location=Field("Location",existing?.Location,60);var total=Field("Total units",(existing?.Total??1).ToString(),4,true);
  var broken=Field("Units unavailable for service",(existing?.Service??0).ToString(),4,true);
  var threshold=Field("Low-stock threshold",(existing?.Reorder??1).ToString(),4,true);
  var notes=Field("Condition or storage note",existing?.Note,300);
  Action("Save equipment",async()=>
  {
   await store.SaveStockAsync(new Equipment(tag.Text??"",name.Text??"",cat.Text??"",location.Text??"",Number(total.Text,1,9999),Number(broken.Text,0,9999),Number(threshold.Text,0,9999)){Note=notes.Text},existing is null);
   await Back();
  },true);
 }
}
internal sealed class EquipmentDetail(Store store,string tag) : FormScreen("Equipment details")
{
 protected override async void OnAppearing(){base.OnAppearing();await Work(Draw,message:"Loading equipment…");}
 private async Task Draw()
 {
  var snapshot=await store.SnapshotAsync();var e=snapshot.Catalog?.FirstOrDefault(x=>string.Equals(x.Tag,tag,StringComparison.OrdinalIgnoreCase));Reset();
  if(e is null){Say("Equipment no longer exists.",true);return;}
  var loans=snapshot.Loans.Where(x=>!x.Returned&&string.Equals(x.Tag,tag,StringComparison.OrdinalIgnoreCase)).ToList();
  var stock=new Stock(e,loans.Sum(x=>(long)x.Quantity));
  Add(Ui.Hero(stock.Low?"LOW STOCK":"STOCK READY",e.Name,e.Tag,"stock_mark.png"));
  Add(Ui.Pair(Ui.Stat("Available",$"{stock.Available} / {e.Total}",(double)stock.Available/e.Total),Ui.Stat("Checked out",stock.Out.ToString())));
  Add(Ui.Pair(Ui.Stat("In service",e.Service.ToString()),Ui.Stat("Low threshold",e.Reorder.ToString())));
  Add(Ui.Card(Ui.Stack(Ui.Text($"Category: {Ui.Present(e.Category)}"),Ui.Text($"Location: {Ui.Present(e.Location)}"),Ui.Text($"Note: {Ui.Present(e.Note)}",14,false,true))));
  var photo=Photos.PathFor(tag);
  if(File.Exists(photo))Add(Ui.Card(new Image{Source=ImageSource.FromStream(()=>File.OpenRead(photo)),HeightRequest=210,Aspect=Aspect.AspectFit}));
  Action("Attach or replace photo",async()=>{if(await Photos.PickAsync(tag))await Draw();});
  if(File.Exists(photo))Action("Remove photo",async()=>{if(await DisplayAlertAsync("Remove this photo?","Stock and handoffs will be kept.","Remove","Cancel")){File.Delete(photo);await Draw();}});
  if(stock.Available>0)Action("Start checkout",()=>Push(new LoanEditor(store,null,linked:e)),true);
  Action("Edit equipment",()=>Push(new EquipmentEditor(store,e)));
  Say($"Outstanding handoffs · {loans.Count}",true);
  Action("View linked handoffs",()=>Push(new LinkedLoans(store,tag,e.Name)));
  Action("Remove catalog entry",async()=>
  {
   if(!await DisplayAlertAsync("Remove catalog entry?","Existing handoff history is kept. Outstanding units must be returned first.","Remove","Cancel"))return;
   await store.RemoveStockAsync(tag);if(File.Exists(photo))File.Delete(photo);await Back();
  },danger:true);
 }
}
internal sealed class LinkedLoans : TileScreen
{
 private readonly Store store;private readonly string tag;
 public LinkedLoans(Store store,string tag,string title):base("Linked handoffs")
 {
  this.store=store;this.tag=tag;Top.Children.Add(BackButton());Top.Children.Add(Ui.Hero("ASSET HISTORY",title,"Current, returned and archived handoffs","loan_mark.png"));Show([],"Loading…");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(async()=>Show((await store.ReadAsync()).Where(x=>string.Equals(x.Tag,tag,StringComparison.OrdinalIgnoreCase)).Select(x=>LoansPage.LoanTile(x,()=>Push(new LoanDetail(store,x.Id)))),"No linked handoffs."));}
}
