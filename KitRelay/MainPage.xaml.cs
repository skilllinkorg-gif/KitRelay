namespace KitRelay;

public partial class MainPage : ContentPage
{
    private readonly LoanStore store;
    private readonly AppSettings prefs;
    private List<Loan> rows = [];
    private bool ready, updating, busy, loaded, reloadPending, visible;
    private bool activePreference;
    private int searchRevision;

    public MainPage(LoanStore store, AppSettings prefs)
    {
        this.store = store;
        this.prefs = prefs;
        InitializeComponent();
        StatusFilter.ItemsSource = new[] { "All current", "Active only", "Overdue", "Due soon", "Returned", "Favorites", "Archived" };
        Sort.ItemsSource = new[] { "Due date", "Recently changed", "Equipment name", "Borrower name" };
        CategoryFilter.ItemsSource = new[] { "All categories" };
        CategoryFilter.SelectedIndex = 0;
        activePreference = prefs.Active;
        StatusFilter.SelectedIndex = activePreference ? 1 : 0;
        Sort.SelectedIndex = prefs.Sort;
        ready = true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        visible = true;
        await RequestReloadAsync();
    }

    protected override void OnDisappearing()
    {
        visible = false;
        ++searchRevision;
        base.OnDisappearing();
    }

    private Task RequestReloadAsync()
    {
        if (busy)
        {
            reloadPending = true;
            return Task.CompletedTask;
        }
        return RunAsync(ReloadAsync, "Loading handoffs…");
    }

    private async Task RunAsync(Func<Task> action, string message)
    {
        if (busy) return;
        busy = true;
        ++searchRevision;
        SetActionsEnabled(false);
        StatusLine.Text = message;
        try
        {
            await action();
            while (visible && reloadPending)
            {
                reloadPending = false;
                await ReloadAsync();
            }
        }
        catch (Exception e)
        {
            if (visible) await DisplayAlertAsync("KitRelay", e.Message, "OK");
        }
        finally
        {
            busy = false;
            SetActionsEnabled(true);
            if (visible) Render();
        }
    }

    private void SetActionsEnabled(bool enabled)
    {
        AddButton.IsEnabled = enabled;
        RefreshButton.IsEnabled = enabled;
        InventoryButton.IsEnabled = enabled;
        AgendaButton.IsEnabled = enabled;
        WorkspaceButton.IsEnabled = enabled;
    }

    private async Task ReloadAsync()
    {
        StatusLine.Text = "Loading handoffs…";
        var latest = await store.ReadAsync();
        if (!visible) return;
        rows = latest;
        updating = true;
        try
        {
            if (activePreference != prefs.Active)
            {
                activePreference = prefs.Active;
                StatusFilter.SelectedIndex = activePreference ? 1 : 0;
            }
            Sort.SelectedIndex = prefs.Sort;
            var previous = CategoryFilter.SelectedIndex > 0 ? CategoryFilter.SelectedItem as string : null;
            var categories = new[] { "All categories" }.Concat(rows.Select(x => x.Category)
                .Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x)).ToList();
            CategoryFilter.ItemsSource = categories;
            CategoryFilter.SelectedIndex = previous is null ? 0 : Math.Max(0,
                categories.FindIndex(1, x => string.Equals(x, previous, StringComparison.OrdinalIgnoreCase)));
            loaded = true;
        }
        finally { updating = false; }
    }

    private void Render()
    {
        if (!ready || updating || busy) return;
        var matches = LoanQuery.Filter(rows, StatusFilter.SelectedIndex, Sort.SelectedIndex, Search.Text,
            CategoryFilter.SelectedIndex > 0 ? CategoryFilter.SelectedItem as string : null, prefs.Days);
        Results.ItemsSource = matches;
        ActiveMetric.Text = $"{rows.Count(x => !x.Archived && !x.Returned)} active";
        OverdueMetric.Text = $"{rows.Count(x => x.State == "Overdue")} overdue";
        SoonMetric.Text = $"{rows.Count(x => LoanQuery.Soon(x, prefs.Days))} due soon";
        StatusLine.Text = loaded ? $"{matches.Count} shown  /  {rows.Count} total" : "Records not loaded. Tap Refresh to retry.";
        FilterToggle.Text = StatusFilter.SelectedIndex > 0 || CategoryFilter.SelectedIndex > 0 || Sort.SelectedIndex > 0
            ? "Filters •" : "Filters";
        EmptyHint.IsVisible = loaded && matches.Count == 0;
        EmptyHint.Text = rows.Count == 0 ? "No handoffs yet. Tap New handoff to get started."
            : "No matches. Try fewer search terms or clear the filters.";
    }

    private async void SearchChanged(object? sender, TextChangedEventArgs e)
    {
        if (!ready || updating) return;
        var revision = ++searchRevision;
        await Task.Delay(180);
        if (revision == searchRevision && visible) Render();
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!ready || updating) return;
        if (sender == StatusFilter && StatusFilter.SelectedIndex is 0 or 1)
        {
            activePreference = StatusFilter.SelectedIndex == 1;
            prefs.Active = activePreference;
        }
        if (sender == Sort && Sort.SelectedIndex >= 0) prefs.Sort = Sort.SelectedIndex;
        Render();
    }

    private void ToggleFilters(object? sender, EventArgs e) => FilterPanel.IsVisible = !FilterPanel.IsVisible;

    private void Clear(object? sender, EventArgs e)
    {
        ++searchRevision;
        updating = true;
        try
        {
            Search.Text = string.Empty;
            StatusFilter.SelectedIndex = 0;
            CategoryFilter.SelectedIndex = 0;
            Sort.SelectedIndex = 0;
            activePreference = false;
            prefs.Active = false;
            prefs.Sort = 0;
        }
        finally { updating = false; }
        Render();
    }

    private void QuickOverdue(object? sender, EventArgs e) => StatusFilter.SelectedIndex = 2;
    private async void Refresh(object? sender, EventArgs e) => await RequestReloadAsync();
    private async void Add(object? sender, EventArgs e) => await RunAsync(
        () => Navigation.PushAsync(new EditPage(null, store, "Created")), "Opening editor…");
    private async void OpenLoan(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: Loan row })
            await RunAsync(() => Navigation.PushAsync(new LoanDetailPage(row, store)), "Opening handoff…");
    }
    private async void OpenInventory(object? sender, EventArgs e) => await RunAsync(
        () => Navigation.PushAsync(new InventoryPage(store)), "Opening inventory…");
    private async void OpenAgenda(object? sender, EventArgs e) => await RunAsync(async () =>
        await Navigation.PushAsync(new AgendaPage(await store.ReadAsync(), prefs.Days, store)), "Loading agenda…");
    private async void OpenWorkspace(object? sender, EventArgs e) => await RunAsync(
        () => Navigation.PushAsync(new WorkspacePage(store, prefs)), "Opening workspace…");
}
