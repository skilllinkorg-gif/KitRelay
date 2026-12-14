namespace KitRelay;
public partial class MainPage : ContentPage
{
    private readonly LoanStore store;private readonly AppSettings prefs;private List<Loan> rows=[];
    private bool ready,busy,updating,active;
    public MainPage(LoanStore store,AppSettings prefs)
    {
        this.store=store;this.prefs=prefs;InitializeComponent();
        StatusFilter.ItemsSource=new[]{"All current","Active only","Overdue","Due soon","Returned","Favorites","Archived"};
        Sort.ItemsSource=new[]{"Due date","Recently changed","Equipment name","Borrower name"};
        active=prefs.Active;StatusFilter.SelectedIndex=active?1:0;Sort.SelectedIndex=prefs.Sort;ready=true;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if(active!=prefs.Active){active=prefs.Active;StatusFilter.SelectedIndex=active?1:0;}
        Sort.SelectedIndex=prefs.Sort;await Run(Reload);
    }
    private async Task Run(Func<Task> action)
    {
        if(busy)return;busy=true;
        try{await action();}catch(Exception e){await DisplayAlertAsync("KitRelay",e.Message,"OK");}finally{busy=false;}
    }
    private async Task Reload()
    {
        rows=await store.ReadAsync();updating=true;
        try
        {
            var previous=CategoryFilter.SelectedIndex>0?CategoryFilter.SelectedItem as string:null;
            var options=new[]{"All categories"}.Concat(rows.Select(x=>x.Category).Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x)).ToList();
            CategoryFilter.ItemsSource=options;CategoryFilter.SelectedIndex=previous is null?0:Math.Max(0,options.FindIndex(1,x=>string.Equals(x,previous,StringComparison.OrdinalIgnoreCase)));
        }
        finally{updating=false;}
        Render();
    }
    private void Render()
    {
        if(!ready||updating)return;
        ActiveMetric.Text=$"{rows.Count(x=>!x.Returned&&!x.Archived)} active";
        OverdueMetric.Text=$"{rows.Count(x=>x.State=="Overdue")} overdue";
        SoonMetric.Text=$"{rows.Count(x=>LoanQuery.Soon(x,prefs.Days))} due soon";
        var visible=LoanQuery.Filter(rows,StatusFilter.SelectedIndex,Sort.SelectedIndex,Search.Text,CategoryFilter.SelectedIndex>0?CategoryFilter.SelectedItem as string:null,prefs.Days);
        Results.ItemsSource=visible;ResultCount.Text=$"{visible.Count} shown / {rows.Count} total";
    }
    private void Changed(object? s,EventArgs e)=>Render();
    private void FilterChanged(object? s,EventArgs e){if(ready&&StatusFilter.SelectedIndex is 0 or 1){active=StatusFilter.SelectedIndex==1;prefs.Active=active;}Render();}
    private void SortChanged(object? s,EventArgs e){if(ready&&Sort.SelectedIndex>=0)prefs.Sort=Sort.SelectedIndex;Render();}
    private async void Add(object? s,EventArgs e)=>await Run(()=>Navigation.PushAsync(new EditPage(null,store,"Created")));
    private async void Selected(object? s,SelectionChangedEventArgs e)
    {
        if(e.CurrentSelection.FirstOrDefault() is not Loan x)return;
        Results.SelectedItem=null;await Run(()=>Navigation.PushAsync(new LoanDetailPage(x,store)));
    }
    private async void Tools(object? s,EventArgs e)=>await Run(()=>Navigation.PushAsync(new WorkspacePage(store,prefs)));
    private async void OpenInventory(object? s,EventArgs e)=>await Run(()=>Navigation.PushAsync(new InventoryPage(store)));
    private async void OpenAgenda(object? s,EventArgs e)=>await Run(async()=>await Navigation.PushAsync(new AgendaPage(await store.ReadAsync(),prefs.Days,store)));
    private void QuickOverdue(object? s,EventArgs e){StatusFilter.SelectedIndex=2;}
}
