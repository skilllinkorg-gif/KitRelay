namespace KitRelay;

internal static class PageChrome
{
    public static void HideNativeBar(ContentPage page)
        => NavigationPage.SetHasNavigationBar(page, false);

    public static void Attach(ContentPage page, View body)
    {
        HideNativeBar(page);
        KitDesign.Theme(page);

        var back = KitDesign.Button("‹  Back");
        back.HorizontalOptions = LayoutOptions.Start;
        SemanticProperties.SetDescription(back, "Go back to the previous page");
        back.Clicked += async (_, _) =>
        {
            if (!back.IsEnabled) return;
            var stack = page.Navigation.NavigationStack;
            if (stack.Count < 2 || stack.LastOrDefault() != page) return;
            back.IsEnabled = false;
            try { await page.Navigation.PopAsync(); }
            catch (InvalidOperationException) when (page.Navigation.NavigationStack.LastOrDefault() != page)
            { /* The Android back action already moved away from this page. */ }
            finally { back.IsEnabled = true; }
        };

        var title = KitDesign.Label(page.Title ?? "KitRelay", 20, true);
        title.LineBreakMode = LineBreakMode.TailTruncation;
        title.VerticalOptions = LayoutOptions.Center;
        SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);

        var header = new Grid { ColumnSpacing = 12, Padding = new Thickness(14, 6, 14, 6) };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        header.Children.Add(back);
        header.Children.Add(title);
        Grid.SetColumn(title, 1);

        var layout = new Grid();
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
        page.Content = null;
        layout.Children.Add(header);
        layout.Children.Add(body);
        Grid.SetRow(body, 1);
        page.Content = layout;
    }
}
