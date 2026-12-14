namespace KitRelay;
internal sealed class LoanDetail(Store store,Guid id) : FormScreen("Handoff details")
{
 protected override async void OnAppearing(){base.OnAppearing();await Work(Draw,message:"Loading handoff…");}
 private async Task Draw()
 {
  var x=await store.FindAsync(id);Reset();
  if(x is null){Say("Handoff no longer exists",true);return;}
  Add(Ui.Hero(x.State.ToUpperInvariant(),x.Item,$"{x.Quantity} unit(s) · {x.Borrower}",x.Returned?"return_mark.png":"loan_mark.png"));
  Add(Ui.Card(Ui.Stack(Ui.Text($"Return due: {x.DueDate:dddd, dd MMM yyyy}",16,true),
   Ui.Text($"Tag: {Ui.Present(x.Tag)}\nCategory: {Ui.Present(x.Category)}\nLocation: {Ui.Present(x.Location)}"),Ui.Text($"Notes: {Ui.Present(x.Notes)}",14,false,true))));
  if(!x.Returned)
  {
   Action("Return all units",async()=>
   {
    if(!await DisplayAlertAsync("Confirm return",$"Mark all {x.Quantity} unit(s) returned?","Return","Cancel"))return;
    await store.ReturnAsync(id,x.Quantity,x.Changed);await Draw();
   },true);
   if(x.Quantity>1)Action("Record partial return",async()=>
   {
    var count=await DisplayPromptAsync("Partial return",$"How many of the {x.Quantity} units were returned?",accept:"Record",cancel:"Cancel",keyboard:Keyboard.Numeric,maxLength:3);
    if(count is null)return;
    await store.ReturnAsync(id,Number(count,1,x.Quantity-1),x.Changed);await Draw();
   });
   if(!x.Archived)Action("Extend due date by 7 days",()=>Apply(x with{DueDate=(x.DueDate<DateTime.Today?DateTime.Today:x.DueDate).AddDays(7)},"Extended by 7 days"));
  }
  else if(!x.Archived)Action("Reopen handoff",()=>Apply(x with{Returned=false},"Reopened handoff"));
  Say("Manage record",true);
  Action("Edit handoff",()=>Push(new LoanEditor(store,x,false)));
  Action("Duplicate as a new handoff",()=>Push(new LoanEditor(store,x with{Id=Guid.NewGuid(),Borrower="",Returned=false,Archived=false,Favorite=false,Changed="",DueDate=DateTime.Today.AddDays(Settings.DefaultDays)})));
  Action(x.Favorite?"Remove favorite":"Add to favorites",()=>Apply(x with{Favorite=!x.Favorite},x.Favorite?"Removed favorite":"Favorited"));
  Action(x.Archived?"Restore to current loans":"Archive handoff",async()=>
  {
   if(!x.Archived&&!await DisplayAlertAsync("Archive handoff?",x.Returned?"Find this record under Archived.":"This hides it from the agenda, but the outstanding units still reserve stock.","Archive","Cancel"))return;
   await Apply(x with{Archived=!x.Archived},x.Archived?"Restored from archive":"Archived");
  });
  Action("Share handoff summary",()=>Sharing.ShareReceiptAsync(x));
  Action("View record history",()=>Push(new HistoryPage(store,id)));
  Action("Delete permanently",async()=>
  {
   if(!await DisplayAlertAsync("Delete this handoff?","Use Archive if you might need it later. Deleting an open loan releases its stock reservation.","Delete","Cancel"))return;
   await store.DeleteAsync(x);await Back();
  },danger:true);
 }
 private async Task Apply(Loan x,string action){await store.SaveAsync(x,action);await Draw();}
}
