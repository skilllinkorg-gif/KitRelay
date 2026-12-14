namespace KitRelay;
internal sealed class EquipmentDetailPage(LoanStore store,string tag) : ToolPage("Equipment details")
{
    protected override async void OnAppearing(){base.OnAppearing();await Guard(RenderAsync);}
    private async Task RenderAsync()
    {
        var stock=(await store.InventoryAsync()).FirstOrDefault(x=>string.Equals(x.Item.Tag,tag,StringComparison.OrdinalIgnoreCase));
        Body.Children.Clear();
        if(stock is null){Text("Equipment entry not found.");return;}
        var e=stock.Item;
        Body.Children.Add(KitDesign.Card(new VerticalStackLayout{Spacing=5,Children={KitDesign.Label(e.Name,24,true),
            KitDesign.Label($"{e.Tag}  ·  {(stock.Low?"Low stock":"Stock ready")}",13,true),
            KitDesign.Label($"{stock.Available} available  ·  {stock.Out} out  ·  {e.Service} in service"),
            KitDesign.Label($"{e.Total} total  ·  Low threshold: {e.Reorder}",13,false,true)}}));
        Text($"Category: {IfEmpty(e.Category)}");
        Text($"Location: {IfEmpty(e.Location)}");
        Text($"Note: {IfEmpty(e.Note)}");
        if(stock.Available>0)
            Action("Start a handoff",()=>Navigation.PushAsync(new EditPage(new Loan(Guid.NewGuid(),e.Name,"",DateTime.Today.AddDays(1),false){Tag=e.Tag,Category=e.Category,Location=e.Location},store,"Checked out")));
        Action("Edit equipment",()=>Navigation.PushAsync(new EquipmentEditorPage(store,e)));
        var rows=(await store.ReadAsync()).Where(x=>!x.Returned&&string.Equals(x.Tag,e.Tag,StringComparison.OrdinalIgnoreCase)).OrderBy(x=>x.DueDate).Take(20).ToList();
        Text("Outstanding handoffs",true);
        if(rows.Count==0)Text("No units checked out.");
        foreach(var x in rows)Action($"{x.Borrower} · {x.Quantity} · {x.DueDate:dd MMM}"+(x.Archived?" · Archived":""),()=>Navigation.PushAsync(new LoanDetailPage(x,store)));
        Action("Remove catalog entry",async()=>
        {
            if(!await DisplayAlertAsync("Remove equipment?","Past handoffs keep their tags and history. Outstanding stock must be returned first.","Remove","Keep"))return;
            await store.RemoveEquipmentAsync(e);await Navigation.PopAsync();
        });
    }
    private static string IfEmpty(string? s)=>string.IsNullOrWhiteSpace(s)?"Not set":s;
}
