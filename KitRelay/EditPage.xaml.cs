using Microsoft.Maui.Controls;

namespace KitRelay;

public partial class EditPage : ContentPage
{
    private readonly Loan? existing;
    private readonly Func<Loan, Task> save;

    public EditPage(Loan? existing, Func<Loan, Task> save)
    {
        this.existing = existing;
        this.save = save;
        InitializeComponent();
        Title = existing is null ? "New handoff" : "Edit handoff";
        ItemField.Text = existing?.Item;
        BorrowerField.Text = existing?.Borrower;
        DueField.Date = existing?.DueDate ?? DateTime.Today.AddDays(1);
    }

    private async void SaveClicked(object? sender, EventArgs e)
    {
        if (!SaveButton.IsEnabled) return;
        var item = ItemField.Text?.Trim();
        var borrower = BorrowerField.Text?.Trim();
        if (string.IsNullOrWhiteSpace(item) || string.IsNullOrWhiteSpace(borrower) || DueField.Date is not DateTime due)
        {
            await DisplayAlertAsync("Check the form", "Enter an equipment name, a borrower, and a due date.", "OK");
            return;
        }
        SaveButton.IsEnabled = false;
        try
        {
            await save(new Loan(existing?.Id ?? Guid.NewGuid(), item, borrower, due.Date, existing?.Returned ?? false));
            await Navigation.PopAsync();
        }
        catch (Exception ex) { await DisplayAlertAsync("Could not save", ex.Message, "OK"); }
        finally { SaveButton.IsEnabled = true; }
    }
}
