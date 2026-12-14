using System.Globalization;
namespace KitRelay;
public partial class EditPage : ContentPage
{
    private readonly Loan? original;private readonly LoanStore store;private readonly string action;
    public EditPage(Loan? original,LoanStore store,string action)
    {
        this.original=original;this.store=store;this.action=action;InitializeComponent();
        Title=action=="Duplicated"?"Duplicate handoff":action is "Created" or "Checked out"?"New handoff":"Edit handoff";
        DateField.MaximumDate=new DateTime(2100,12,31);DateField.MinimumDate=new DateTime(1900,1,1);DateField.Date=original?.DueDate??DateTime.Today.AddDays(1);
        ItemField.Text=original?.Item;BorrowerField.Text=original?.Borrower;Qty.Text=(original?.Quantity??1).ToString(CultureInfo.InvariantCulture);
        TagField.Text=original?.Tag;CategoryField.Text=original?.Category;LocationField.Text=original?.Location;NotesField.Text=original?.Notes;
        PageChrome.Attach(this, Content ?? throw new InvalidOperationException("Editor layout missing."));
    }
    private async void SaveClicked(object? s,EventArgs e)
    {
        if(!Save.IsEnabled)return;Save.IsEnabled=false;
        try
        {
            if(DateField.Date is not DateTime date||!int.TryParse(Qty.Text,NumberStyles.None,CultureInfo.InvariantCulture,out var qty))throw new InvalidDataException("Enter a date and a whole-number quantity from 1 to 999.");
            var seed=original??new Loan(Guid.NewGuid(),"","",date,false);
            await store.SaveAsync(seed with {Item=ItemField.Text??"",Borrower=BorrowerField.Text??"",DueDate=date,Quantity=qty,Tag=TagField.Text??"",Category=CategoryField.Text??"",Location=LocationField.Text??"",Notes=NotesField.Text??""},action);
            if(Navigation.NavigationStack.LastOrDefault()==this)await Navigation.PopAsync();
        }
        catch(Exception ex){await DisplayAlertAsync("Could not save",ex.Message,"OK");}
        finally{Save.IsEnabled=true;}
    }
}
