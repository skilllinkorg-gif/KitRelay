namespace KitRelay;
internal sealed class AgendaPage : TileScreen
{
 private readonly Store store;private readonly Picker window=new(){ItemsSource=new[]{"All open","Overdue","Today","Coming up","Later","Archived open"},SelectedIndex=0};
 private readonly VerticalStackLayout summary=new();private List<Loan> rows=[];
 public AgendaPage(Store store):base("Agenda")
 {
  this.store=store;Top.Children.Add(summary);Top.Children.Add(Ui.Pair(window,Act("Refresh",Load,false,false,"Loading agenda…")));window.SelectedIndexChanged+=(_,_)=>Draw();Show([],"Loading returns.");
 }
 protected override async void OnAppearing(){base.OnAppearing();await Work(Load,message:"Loading agenda…");}
 private async Task Load(){rows=(await store.ReadAsync()).Where(x=>!x.Returned).ToList();Draw();}
 private void Draw()
 {
  var today=DateTime.Today;var limit=today.AddDays(Settings.Days);
  summary.Children.Clear();summary.Children.Add(Ui.Hero("DUE DATES", "Return agenda",$"{today:dddd, dd MMM} · {Settings.Days}-day lookahead","agenda_mark.png"));
  summary.Children.Add(Ui.Pair(Ui.Stat("Overdue",rows.Count(x=>!x.Archived&&x.DueDate<today).ToString()),Ui.Stat("Due today",rows.Count(x=>!x.Archived&&x.DueDate==today).ToString())));
  var list=rows.Where(x=>window.SelectedIndex switch{1=>!x.Archived&&x.DueDate<today,2=>!x.Archived&&x.DueDate==today,3=>!x.Archived&&x.DueDate>today&&x.DueDate<=limit,4=>!x.Archived&&x.DueDate>limit,5=>x.Archived,_=>!x.Archived});
  var tiles=new List<Tile>();
  foreach(var group in list.OrderBy(x=>x.DueDate).GroupBy(x=>x.DueDate))
  {
   tiles.Add(new Tile($"{group.Key:ddd, dd MMM yyyy}",$"{group.Count()} handoff(s)","agenda_mark.png"));
   tiles.AddRange(group.Select(x=>LoansPage.LoanTile(x,()=>Push(new LoanDetail(store,x.Id)))));
  }
  Show(tiles,"No outstanding handoffs in this window.");
 }
}
