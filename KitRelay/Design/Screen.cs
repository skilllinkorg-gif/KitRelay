using System.Globalization;
namespace KitRelay;
internal abstract class Screen : ContentPage
{
 private bool running;
 private readonly ActivityIndicator spinner=new(){IsVisible=false};
 private readonly Label feedback=Ui.Text("",13,false,true);
 protected Screen(string title)
 {
  Title=title;NavigationPage.SetHasNavigationBar(this,false);
  SafeAreaEdges=global::Microsoft.Maui.SafeAreaEdges.All;Ui.Canvas(this);
 }
 protected void Mount(View content)
 {
  var grid=new Grid{Padding=new Thickness(12,4,12,0),RowSpacing=4};
  grid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Star});
  grid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  var loading=new HorizontalStackLayout{Spacing=8,Children={spinner,feedback},IsVisible=false};
  spinner.PropertyChanged+=(_,e)=>{if(e.PropertyName==nameof(ActivityIndicator.IsRunning))loading.IsVisible=spinner.IsRunning;};
  grid.Children.Add(content);grid.Children.Add(loading);Grid.SetRow(loading,1);Content=grid;
 }
 protected async Task Work(Func<Task> action,Button? origin=null,string message="Working…")
 {
  if(running)return;running=true;
  if(origin is not null)origin.IsEnabled=false;
  feedback.Text=message;spinner.IsVisible=true;spinner.IsRunning=true;
  try{await action();}
  catch(Exception e){await DisplayAlertAsync("KitRelay",e.Message,"OK");}
  finally{spinner.IsRunning=false;spinner.IsVisible=false;running=false;if(origin is not null)origin.IsEnabled=true;}
 }
 protected Button Act(string title,Func<Task> action,bool primary=false,bool danger=false,string message="Working…")
 {
  var b=Ui.Button(title,primary,danger);b.Clicked+=async(_,_)=>await Work(action,b,message);return b;
 }
 protected Task Push(Page page)=>Navigation.PushAsync(page,false);
 protected async Task Back()
 {
  if(Navigation.NavigationStack.Count>1&&Navigation.NavigationStack.LastOrDefault()==this)await Navigation.PopAsync(false);
 }
 protected Button BackButton()=>Act("‹ Back",Back);
}
internal abstract class FormScreen : Screen
{
 protected readonly VerticalStackLayout Body=new(){Spacing=10,Padding=new Thickness(0,8,0,24)};
 private readonly bool back;
 protected FormScreen(string title,bool back=true):base(title)
 {
  this.back=back;
  Mount(new ScrollView{Content=Body});
 }
 protected void Reset(){Body.Children.Clear();if(back)Body.Children.Add(BackButton());}
 protected void Add(View view)=>Body.Children.Add(view);
 protected void Say(string text,bool title=false)=>Add(Ui.Text(text,title?21:15,title,!title));
 protected void Action(string title,Func<Task> action,bool primary=false,bool danger=false)=>Add(Act(title,action,primary,danger));
 protected Entry Field(string label,string? value,int length=80,bool numeric=false)
 {
  var e=new Entry{Text=value,MaxLength=length,Keyboard=numeric?Keyboard.Numeric:Keyboard.Default,MinimumHeightRequest=48,Placeholder=label};
  SemanticProperties.SetDescription(e,label);Add(Ui.Card(Ui.Stack(Ui.Text(label,13,true),e),10));return e;
 }
 protected static int Number(string? s,int minimum,int maximum)
 {
  if(!int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out var value)||value<minimum||value>maximum)throw new InvalidDataException($"Enter a whole number from {minimum} to {maximum}.");return value;
 }
}
internal sealed record Tile(string Title,string Detail,string Icon,Func<Task>? Open=null,string? Badge=null);
internal abstract class TileScreen : Screen
{
 protected readonly VerticalStackLayout Top=new(){Spacing=9,Padding=new Thickness(0,5,0,10)};
 private readonly CollectionView list=new(){SelectionMode=SelectionMode.None,ItemsUpdatingScrollMode=ItemsUpdatingScrollMode.KeepScrollOffset};
 private int revision;
 protected TileScreen(string title):base(title)
 {
  list.Header=Top;
  list.Footer=new BoxView{HeightRequest=24,Opacity=0,InputTransparent=true};
  list.ItemTemplate=new DataTemplate(()=>new TileView(this));
  Mount(list);
 }
 protected void Show(IEnumerable<Tile> rows,string empty)
 {
  var items=rows.ToList();if(items.Count==0)items.Add(new Tile("Nothing to show",empty,"empty_mark.png"));list.ItemsSource=items;
 }
 protected async void Debounce(Action update)
 {
  var stamp=++revision;await Task.Delay(170);if(stamp==revision)update();
 }
 private sealed class TileView : ContentView
 {
  private readonly Label title=Ui.Text("",16,true),detail=Ui.Text("",13,false,true),badge=Ui.Text("",13,true);
  private readonly Image icon=Ui.Icon("empty_mark.png",38);
  private readonly Button open=Ui.Button("Open");
  public TileView(TileScreen screen)
  {
   var description=Ui.Stack(title,badge,detail);
   var group=Ui.Pair(description,icon,true);
   Content=Ui.Card(Ui.Stack(group,open));Margin=new Thickness(0,0,0,8);
   open.Clicked+=async(_,_)=>{if(BindingContext is Tile {Open:{ } action})await screen.Work(action,open,"Opening…");};
  }
  protected override void OnBindingContextChanged()
  {
   base.OnBindingContextChanged();if(BindingContext is not Tile row)return;
   title.Text=row.Title;detail.Text=row.Detail;badge.Text=row.Badge;badge.IsVisible=!string.IsNullOrEmpty(row.Badge);
   icon.Source=row.Icon;icon.IsVisible=Settings.Artwork;open.IsVisible=row.Open is not null;
   SemanticProperties.SetDescription(open,$"Open {row.Title}");
  }
 }
}
