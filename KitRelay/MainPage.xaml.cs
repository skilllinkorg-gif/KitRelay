using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace KitRelay;

public partial class MainPage : ContentPage
{
    private const string FilterKey = "active-only";
    private readonly LoanStore store;
    private List<Loan> loans = [];
    private bool loaded;
    private bool busy;

    public MainPage(LoanStore store)
    {
        this.store = store;
        InitializeComponent();
        ActiveOnly.IsToggled = Preferences.Default.Get(FilterKey, false);
        Refresh();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (loaded || busy) return;
        await RunAsync(async () =>
        {
            loans = await store.ReadAsync();
            loaded = true;
            Refresh();
        });
    }

    private void Refresh()
    {
        Summary.Text = $"{loans.Count(x => !x.Returned)} on loan  •  " +
                       $"{loans.Count(x => x.Status == "OVERDUE")} overdue";
        LoanList.ItemsSource = loans.Where(x => !ActiveOnly.IsToggled || !x.Returned)
            .OrderBy(x => x.Returned).ThenBy(x => x.DueDate).ToList();
    }

    private void FilterChanged(object? sender, ToggledEventArgs e)
    {
        Preferences.Default.Set(FilterKey, e.Value);
        if (LoanList is not null) Refresh();
    }

    private async Task RunAsync(Func<Task> work)
    {
        if (busy) return;
        busy = true;
        try { await work(); }
        catch (Exception ex)
        {
            await DisplayAlertAsync("KitRelay", ex.Message, "OK");
        }
        finally { busy = false; }
    }

    private async Task CommitAsync(List<Loan> updated)
    {
        await store.SaveAsync(updated);
        loans = updated;
        Refresh();
    }

    private async void AddClicked(object? sender, EventArgs e)
    {
        if (!loaded || busy) return;
        await RunAsync(() => OpenEditorAsync(null));
    }

    private Task OpenEditorAsync(Loan? existing) => Navigation.PushAsync(new EditPage(existing, loan =>
        CommitAsync(existing is null ? [.. loans, loan] : loans.Select(x => x.Id == loan.Id ? loan : x).ToList())));

    private async void LoanSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Loan loan) return;
        LoanList.SelectedItem = null;
        if (!loaded || busy) return;
        await RunAsync(async () =>
        {
            var changeStatus = loan.Returned ? "Reopen loan" : "Mark returned";
            var action = await DisplayActionSheetAsync(loan.Item, "Cancel", "Delete", "Edit", changeStatus);
            if (action == "Edit") await OpenEditorAsync(loan);
            else if (action == changeStatus)
                await CommitAsync(loans.Select(x => x.Id == loan.Id ? x with { Returned = !x.Returned } : x).ToList());
            else if (action == "Delete" && await DisplayAlertAsync("Delete handoff?", "This cannot be undone.", "Delete", "Keep"))
                await CommitAsync(loans.Where(x => x.Id != loan.Id).ToList());
        });
    }

    private async void ExportClicked(object? sender, EventArgs e)
    {
        if (!loaded || busy) return;
        await RunAsync(async () =>
        {
            var path = await store.CreateExportAsync(loans);
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Share KitRelay handoff records",
                File = new ShareFile(path, "application/json")
            });
        });
    }
}
