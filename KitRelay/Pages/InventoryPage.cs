namespace KitRelay;
internal sealed class InventoryPage : ContentPage
{
    private readonly LoanStore store;
    private readonly SearchBar search=new(){Placeholder="Find by tag, name, or location"};
    private readonly Picker view=new(){ItemsSource=new[]{"All equipment","Available","Low stock","In service"},SelectedIndex=0};
    private readonly Label stats=KitDesign.Label("Loading equipment…",14,true);
    private readonly CollectionView list=new(){SelectionMode=SelectionMode.Single,EmptyView="No matching equipment."};
    private List<EquipmentStock> items=[];
    private bool busy;
    public InventoryPage(LoanStore store)
    {
        this.store=store;Title="Equipment catalog";SafeAreaEdges=SafeAreaEdges.All;KitDesign.Theme(this);
        var header=new VerticalStackLayout{Spacing=6,Children={KitDesign.Label("Inventory workspace",23,true),stats}};
        var create=KitDesign.Button("Add equipment",true);
        create.Clicked+=async(_,_)=>await Guard(()=>Navigation.PushAsync(new EquipmentEditorPage(store,null)));
        var controls=new VerticalStackLayout{Spacing=5,Children={header,search,view,create}};
        var layout=new Grid{Padding=14,RowSpacing=10};
        layout.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        layout.RowDefinitions.Add(new RowDefinition{Height=GridLength.Star});
        layout.Children.Add(controls);layout.Children.Add(list);Grid.SetRow(list,1);Content=layout;
        search.TextChanged+=(_,_)=>Render();view.SelectedIndexChanged+=(_,_)=>Render();
        list.ItemTemplate=new DataTemplate(()=>new EquipmentRow());
        list.SelectionChanged+=Selected;
    }
    protected override async void OnAppearing()
    {base.OnAppearing();await Guard(async()=>{items=await store.InventoryAsync();Render();});}
    private async Task Guard(Func<Task> action)
    {
        if(busy)return;busy=true;
        try{await action();}catch(Exception e){await DisplayAlertAsync("Equipment",e.Message,"OK");}finally{busy=false;}
    }
    private async void Selected(object? sender,SelectionChangedEventArgs e)
    {
        if(e.CurrentSelection.FirstOrDefault() is not EquipmentStock s)return;
        list.SelectedItem=null;
        await Guard(()=>Navigation.PushAsync(new EquipmentDetailPage(store,s.Item.Tag)));
    }
    private void Render()
    {
        stats.Text=$"{items.Count} catalog items  ·  {items.Sum(x=>x.Out)} checked out  ·  {items.Count(x=>x.Low)} low";
        var term=(search.Text??"").Trim();
        list.ItemsSource=items.Where(x=>(view.SelectedIndex switch{1=>x.Available>0,2=>x.Low,3=>x.Item.Service>0,_=>true})&&
            new[]{x.Item.Tag,x.Item.Name,x.Item.Category,x.Item.Location}.Any(t=>t.Contains(term,StringComparison.OrdinalIgnoreCase))).ToList();
    }
    private sealed class EquipmentRow : ContentView
    {
        private readonly Label title=KitDesign.Label("",17,true),stock=KitDesign.Label("",14,true),meta=KitDesign.Label("",12,false,true);
        public EquipmentRow()
        {
            Content=KitDesign.Card(new VerticalStackLayout{Spacing=4,Children={title,stock,meta}});
            Margin=new Thickness(0,0,0,8);
        }
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();if(BindingContext is not EquipmentStock x)return;
            title.Text=x.Item.Name;stock.Text=$"{x.Available} available  /  {x.Item.Total} total"+(x.Low?"  ·  LOW STOCK":"");
            meta.Text=$"{x.Item.Tag}  ·  {x.Out} out  ·  {x.Item.Service} in service";
        }
    }
}
