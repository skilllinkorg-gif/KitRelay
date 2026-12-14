namespace KitRelay;
internal sealed class LoansPage : TileScreen
{
 private readonly Store store;
 private readonly SearchBar search=new(){Placeholder="Search items, borrowers, tags or notes"};
 private readonly Picker status=new(){Title="Status",ItemsSource=new[]{"All current","Active only","Overdue","Due soon","Returned","Favorites","Archived"}};
 private readonly Picker sort=new(){Title="Sort",ItemsSource=new[]{"Due date","Last changed","Equipment name","Borrower name"}};
 private readonly Picker categories=new(){Title="Category"};
 private readonly Label stats=Ui.Text("Loading handoffs…",14,true),result=Ui.Text("",13,false,true);
 private readonly VerticalStackLayout intro=new();
 private List<Loan> rows=[];
 private bool updating,activePreference;
 public LoansPage(Store store):base("Loans")
 {
  this.store=store;activePreference=Settings.Active;status.SelectedIndex=activePreference?1:0;sort.SelectedIndex=Settings.Sort;
  var filters=Ui.Card(Ui.Stack(Ui.Pair(status,sort),categories,Act("Reset search and filters",()=>{Clear();return Task.CompletedTask;})));filters.IsVisible=false;
  var toggle=Ui.Button("Filters");toggle.Clicked+=(_,_)=>{filters.IsVisible=!filters.IsVisible;toggle.Text=filters.IsVisible?"Hide filters":"Filters";};
  Top.Children.Add(intro);Top.Children.Add(Ui.Card(Ui.Stack(stats,Ui.Pair(Act("Overdue",()=>{status.SelectedIndex=2;return Task.CompletedTask;}),Act("Due soon",()=>{status.SelectedIndex=3;return Task.CompletedTask;})))));
  Top.Children.Add(search);Top.Children.Add(Ui.Pair(Act("+ New handoff",()=>Push(new LoanEditor(store,null)),true),toggle));Top.Children.Add(filters);
  Top.Children.Add(Ui.Pair(result,Act("Refresh",Load,false,false,"Loading loans…"),true));
  search.TextChanged+=(_,_)=>Debounce(Render);
  status.SelectedIndexChanged+=(_,_)=>{if(!updating&&status.SelectedIndex is 0 or 1){activePreference=status.SelectedIndex==1;Settings.Active=activePreference;}Render();};
  sort.SelectedIndexChanged+=(_,_)=>{if(!updating&&sort.SelectedIndex>=0)Settings.Sort=sort.SelectedIndex;Render();};
  categories.SelectedIndexChanged+=(_,_)=>Render();
  Show([],"Loading your local workspace.");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(Load,message:"Loading loans…");}
 private async Task Load()
 {
  var latest=await store.ReadAsync();rows=latest;
  intro.Children.Clear();intro.Children.Add(Ui.Hero("KITRELAY  /  LAB OPERATIONS","Loan desk","Track who has what, what’s due, and what came back.","brand_mark.png"));
  updating=true;
  try
  {
   if(activePreference!=Settings.Active){activePreference=Settings.Active;status.SelectedIndex=activePreference?1:0;}
   sort.SelectedIndex=Settings.Sort;
   var previous=categories.SelectedIndex>0?categories.SelectedItem as string:null;
   var cats=new[]{"All categories"}.Concat(rows.Select(x=>x.Category).Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x)).ToList();
   categories.ItemsSource=cats;categories.SelectedIndex=previous is null?0:Math.Max(0,cats.FindIndex(1,x=>string.Equals(x,previous,StringComparison.OrdinalIgnoreCase)));
  }
  finally{updating=false;}
  Render();
 }
 private void Clear()
 {
  updating=true;try{search.Text="";status.SelectedIndex=0;sort.SelectedIndex=0;categories.SelectedIndex=0;Settings.Active=activePreference=false;Settings.Sort=0;}finally{updating=false;}
  Render();
 }
 private void Render()
 {
  if(updating)return;
  var today=DateTime.Today;
  bool Soon(Loan x)=>!x.Returned&&!x.Archived&&x.DueDate>=today&&x.DueDate<=today.AddDays(Settings.Days);
  stats.Text=$"{rows.Count(x=>!x.Returned&&!x.Archived)} active  ·  {rows.Count(x=>x.State=="Overdue")} overdue  ·  {rows.Count(Soon)} due soon";
  var q=rows.Where(x=>status.SelectedIndex switch{1=>!x.Archived&&!x.Returned,2=>x.State=="Overdue",3=>Soon(x),4=>!x.Archived&&x.Returned,5=>!x.Archived&&x.Favorite,6=>x.Archived,_=>!x.Archived});
  if(categories.SelectedIndex>0&&categories.SelectedItem is string category)q=q.Where(x=>string.Equals(x.Category,category,StringComparison.OrdinalIgnoreCase));
  foreach(var word in (search.Text??"").Split(' ',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries))
   q=q.Where(x=>new[]{x.Item,x.Borrower,x.Tag,x.Category,x.Location,x.Notes}.Any(t=>t.Contains(word,StringComparison.OrdinalIgnoreCase)));
  var list=(sort.SelectedIndex switch{1=>q.OrderByDescending(x=>x.Changed,StringComparer.Ordinal),2=>q.OrderBy(x=>x.Item),3=>q.OrderBy(x=>x.Borrower),_=>q.OrderBy(x=>x.DueDate)}).ThenBy(x=>x.Id).ToList();
  result.Text=$"{list.Count} shown / {rows.Count} stored";
  Show(list.Select(x=>LoanTile(x,()=>Push(new LoanDetail(store,x.Id)))),rows.Count==0?"Create your first handoff to start tracking equipment.":"Try a different search or clear the filters.");
 }
 internal static Tile LoanTile(Loan x,Func<Task> action)=>new((x.Favorite?"★ ":"")+x.Item,$"{x.Borrower} · {x.Quantity} unit(s) · {x.DueDate:dd MMM yyyy}"+(x.Tag.Length>0?$" · {x.Tag}":""),x.Returned?"return_mark.png":"loan_mark.png",action,x.State);
}
