namespace KitRelay;
internal sealed class LoanEditor : FormScreen
{
 public LoanEditor(Store store,Loan? original,bool create=true,Equipment? linked=null):base(create?"New handoff":"Edit handoff")
 {
  Reset();Add(Ui.Hero("CHECKOUT WORKFLOW",create?"New handoff":"Edit handoff","Capture the borrower, equipment and return date.","loan_mark.png"));
  var seed=original??new Loan(Guid.NewGuid(),linked?.Name??"","",DateTime.Today.AddDays(Settings.DefaultDays),false){Tag=linked?.Tag??"",Category=linked?.Category??"",Location=linked?.Location??""};
  if(create&&linked is null)Action("Choose from catalog",async()=>await Push(new CatalogPicker(store,chosen=>{itemRef!.Text=chosen.Name;tagRef!.Text=chosen.Tag;categoryRef!.Text=chosen.Category;locationRef!.Text=chosen.Location;})));
  var item=itemRef=Field("Equipment name",seed.Item);var borrower=Field("Borrower",seed.Borrower);
  var tag=tagRef=Field("Asset tag (optional)",seed.Tag,40);if(linked is not null)tag.IsReadOnly=true;
  var qty=Field("Quantity",seed.Quantity.ToString(),3,true);
  var date=new DatePicker{MinimumDate=new DateTime(1900,1,1),MaximumDate=new DateTime(2100,12,31),Date=seed.DueDate,MinimumHeightRequest=48};
  Add(Ui.Card(Ui.Stack(Ui.Text("Return due date",13,true),date)));
  var category=categoryRef=Field("Category",seed.Category,40);var location=locationRef=Field("Location",seed.Location,60);
  var notes=new Editor{Text=seed.Notes,MaxLength=800,MinimumHeightRequest=72,AutoSize=EditorAutoSizeOption.TextChanges,Placeholder="Condition, accessories or handoff notes"};
  SemanticProperties.SetDescription(notes,"Handoff notes");Add(Ui.Card(Ui.Stack(Ui.Text("Notes",13,true),notes)));
  Action("Save handoff",async()=>
  {
   if(date.Date is not DateTime due)throw new InvalidDataException("Select a return date.");
   var next=seed with{Item=item.Text??"",Borrower=borrower.Text??"",Tag=tag.Text??"",Quantity=Number(qty.Text,1,999),DueDate=due,Category=category.Text??"",Location=location.Text??"",Notes=notes.Text??""};
   await store.SaveAsync(next,create?"Created handoff":"Edited handoff",create);await Back();
  },true);
 }
 private Entry? itemRef,tagRef,categoryRef,locationRef;
}
internal sealed class CatalogPicker : TileScreen
{
 private readonly Store store;private readonly Action<Equipment> choose;
 private readonly SearchBar search=new(){Placeholder="Find available stock"};
 private List<Stock> rows=[];
 public CatalogPicker(Store store,Action<Equipment> choose):base("Select equipment")
 {
  this.store=store;this.choose=choose;Top.Children.Add(BackButton());Top.Children.Add(Ui.Hero("CATALOG","Choose equipment","Only equipment with available units appears here.","stock_mark.png"));Top.Children.Add(search);
  search.TextChanged+=(_,_)=>Debounce(Draw);Show([],"Loading stock.");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(async()=>{rows=await store.InventoryAsync();Draw();});}
 private void Draw()=>Show(rows.Where(x=>x.Available>0&&(x.Item.Name+" "+x.Item.Tag).Contains(search.Text??"",StringComparison.OrdinalIgnoreCase))
  .Select(x=>new Tile(x.Item.Name,$"{x.Item.Tag} · {x.Available} available","stock_mark.png",async()=>{choose(x.Item);await Back();})),"No matching available stock.");
}
