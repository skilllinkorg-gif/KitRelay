namespace KitRelay;
internal sealed class LoanDetailPage(Loan initial,LoanStore store) : ToolPage("Handoff details")
{
    private Loan current=initial;
    protected override async void OnAppearing()
    {
        base.OnAppearing();await Guard(async()=>
        {
            current=(await store.ReadAsync()).FirstOrDefault(x=>x.Id==current.Id)??current;Draw();
        });
    }
    private void Draw()
    {
        Body.Children.Clear();Text(current.Title,true);Text(current.Subtitle);
        Text($"Asset tag: {Show(current.Tag)}\nCategory: {Show(current.Category)}\nLocation: {Show(current.Location)}\nNotes: {Show(current.Notes)}");
        Action("Edit",()=>Navigation.PushAsync(new EditPage(current,store,"Edited")));
        Action("Duplicate",()=>Navigation.PushAsync(new EditPage(current with {Id=Guid.NewGuid(),Returned=false,Archived=false,Favorite=false,Changed="",DueDate=DateTime.Today.AddDays(1)},store,"Duplicated")));
        Action(current.Favorite?"Remove favorite":"Add favorite",()=>Save(current with {Favorite=!current.Favorite},current.Favorite?"Unfavorited":"Favorited"));
        if(!current.Archived||!current.Returned)
        {
            Action(current.Returned?"Reopen loan":"Mark returned",()=>Save(current with {Returned=!current.Returned},current.Returned?"Reopened":"Returned"));
            if(!current.Returned&&!current.Archived) Action("Extend due date by 7 days",()=>Save(current with {DueDate=(current.DueDate<DateTime.Today?DateTime.Today:current.DueDate).AddDays(7)},"Extended by 7 days"));
        }
        Action(current.Archived?"Restore from archive":"Archive",()=>Save(current with {Archived=!current.Archived},current.Archived?"Restored":"Archived"));
        Action("Record history",async()=>await Navigation.PushAsync(new HistoryPage(await store.LogAsync(current.Id))));
        Action("Delete permanently",async()=>
        {
            if(!await DisplayAlertAsync("Delete this handoff?","Use Archive if you might need it later. This removes the loan from the current device.","Delete","Cancel"))return;
            await store.DeleteAsync(current);await Navigation.PopAsync();
        });
    }
    private async Task Save(Loan next,string action){await store.SaveAsync(next,action);current=next;Draw();}
    private static string Show(string s)=>s.Length==0?"Not set":s;
}
