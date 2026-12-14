# KitRelay: Project Documentation

**Course:** Intermediate Mobile Programming  
**Team:** [Member 1], [Member 2], [Member 3], [Member 4]  
**Device / Android version:** [Fill in after testing]  
**Build commit and test date:** [Fill in after testing]

## Purpose

KitRelay records equipment handoffs for school labs and student teams. It shows which items are on loan, returned, or overdue, without a login or network connection. Its scope is one device; it does not synchronize records, reserve items, or send notifications.

## Storage and app design

- **File I/O:** The app serializes the loan list to `kitrelay-loans.json` inside its private app-data directory. Writes go to a temporary file before replacing the saved list. Add, edit, return, reopen and delete all use the same storage path.
- **Preferences:** `active-only` remembers whether returned records should be hidden. It does not delete or modify records.
- **Export:** A JSON copy of all records, including returned items, is written to the cache and handed to Android's share sheet. The app does not provide import or restore. Treat exported names as personal data.
- **Concepts implemented:** C# records, nullable types, LINQ, async file I/O, JSON serialization, XAML controls, compiled data binding, events, input validation, navigation, Android packaging, and local preferences. Compare this list against your actual syllabus and add any missing required concepts before submitting.

## Source code and settings inventory

- `KitRelay/MainPage.xaml` and `.xaml.cs`: dashboard, list, filter, status actions and share flow.
- `KitRelay/EditPage.xaml` and `.xaml.cs`: form, date selection and validation.
- `KitRelay/Loan.cs`: record and source-generated JSON metadata.
- `KitRelay/LoanStore.cs`: app-private file reads, writes and export.
- `KitRelay/App.cs` and `MauiProgram.cs`: navigation root and dependency registration.
- `KitRelay/Platforms/Android/`: Android entry points and manifest.
- `KitRelay/KitRelay.csproj`: framework, app identity, MAUI dependency and APK format.
- `build-apk.sh`: Codespaces SDK setup, Release publishing and APK verification.
- UI uses native controls and XAML styles; no custom fonts or external image assets are required.

The full source and build settings are included in the appendix below. Keep the listings in sync with any team changes.

## User manual

1. Launch KitRelay and tap **New handoff**.
2. Enter an equipment name and borrower, choose a return date, then tap **Save handoff**.
3. Tap a record to edit it, mark it returned, reopen it or delete it. Deletion asks for confirmation.
4. Turn on **Show active loans only** to hide returned items. Overdue means the return date is before today and the record is still open.
5. Tap **Export JSON** and pick an available share destination. This exports all records regardless of the current filter.

## Four-person module ownership

| Member | Module | Evidence of own contribution |
|---|---|---|
| 1 | Dashboard, list presentation, active filter and preferences | UI/control changes plus persistence demo |
| 2 | Handoff editor, validation and navigation | Form changes plus validation and edit test |
| 3 | JSON model, storage and lifecycle actions | Storage code changes plus reopen/return/delete tests |
| 4 | Export, Codespaces build and installation guide | Export and release changes plus phone verification |

These are proposed assignments, not claims of completed work. Replace with your actual names, commits and contributions.

## Working UI and test evidence

Create `docs/screenshots/` and add real Android screenshots after testing. Record the observed result, not just the expected result.

1. `01-dashboard.png`: saved on-loan and overdue records, with dashboard totals.
2. `02-handoff-form.png`: completed form with demo values before saving.
3. `03-returned-filter.png`: returned record visible with active-only off. Pair with an active-only screenshot if required.
4. `04-json-export.png`: Android share sheet for the exported file. Crop or obscure contacts and private data.

For each screenshot, insert the image into your submitted document and add a caption explaining the action being verified. Attach the signed APK, source archive/repository, manual, module ownership, and actual phone test results per your instructor's submission rules.

## Appendix: Initial source and settings

### `KitRelay/App.cs`

```csharp
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace KitRelay;

public sealed class App(MainPage mainPage) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
        => new(new NavigationPage(mainPage));
}
```

### `KitRelay/EditPage.xaml`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="KitRelay.EditPage" Title="Handoff details"
             SafeAreaEdges="Container" BackgroundColor="{AppThemeBinding Light=#EFF5F3, Dark=#102421}">
    <ScrollView>
        <VerticalStackLayout Padding="20" Spacing="10">
            <Label Text="Equipment" FontAttributes="Bold" />
            <Entry x:Name="ItemField" Placeholder="e.g., HDMI adapter" MaxLength="80"
                   SemanticProperties.Description="Equipment name" />
            <Label Text="Borrower" FontAttributes="Bold" />
            <Entry x:Name="BorrowerField" Placeholder="e.g., Demo Borrower" MaxLength="80"
                   SemanticProperties.Description="Borrower name" />
            <Label Text="Target return date" FontAttributes="Bold" />
            <DatePicker x:Name="DueField" SemanticProperties.Description="Target return date" />
            <Button x:Name="SaveButton" Text="Save handoff" Margin="0,10,0,0"
                    BackgroundColor="#006453" TextColor="White" Clicked="SaveClicked" />
        </VerticalStackLayout>
    </ScrollView>
</ContentPage>
```

### `KitRelay/EditPage.xaml.cs`

```csharp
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
```

### `KitRelay/KitRelay.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0-android</TargetFramework>
    <SupportedOSPlatformVersion>24.0</SupportedOSPlatformVersion>
    <OutputType>Exe</OutputType>
    <RootNamespace>KitRelay</RootNamespace>
    <UseMaui>true</UseMaui>
    <SingleProject>true</SingleProject>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <ApplicationTitle>KitRelay</ApplicationTitle>
    <ApplicationId>ph.edu.kitrelay.mobile</ApplicationId>
    <ApplicationDisplayVersion>1.0.0</ApplicationDisplayVersion>
    <ApplicationVersion>1</ApplicationVersion>
    <AndroidPackageFormats>apk</AndroidPackageFormats>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />
  </ItemGroup>
</Project>
```

### `KitRelay/Loan.cs`

```csharp
using System.Text.Json.Serialization;

namespace KitRelay;

public sealed record Loan(Guid Id, string Item, string Borrower, DateTime DueDate, bool Returned)
{
    [JsonIgnore] public string Detail => $"{Borrower}  |  Due {DueDate:dd MMM yyyy}";
    [JsonIgnore] public string Status => Returned ? "RETURNED" :
        DueDate.Date < DateTime.Today ? "OVERDUE" : "ON LOAN";
}

[JsonSerializable(typeof(List<Loan>))]
internal partial class LoanJsonContext : JsonSerializerContext { }
```

### `KitRelay/LoanStore.cs`

```csharp
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace KitRelay;

public sealed class LoanStore
{
    private string DataPath => Path.Combine(FileSystem.AppDataDirectory, "kitrelay-loans.json");

    public async Task<List<Loan>> ReadAsync()
    {
        try
        {
            await using var stream = File.OpenRead(DataPath);
            return await JsonSerializer.DeserializeAsync(stream, LoanJsonContext.Default.ListLoan)
                ?? throw new JsonException("The records file contains no list.");
        }
        catch (FileNotFoundException) { return []; }
    }

    public async Task SaveAsync(List<Loan> loans)
    {
        Directory.CreateDirectory(FileSystem.AppDataDirectory);
        var temp = DataPath + ".tmp";
        try
        {
            await using (var stream = File.Create(temp))
                await JsonSerializer.SerializeAsync(stream, loans, LoanJsonContext.Default.ListLoan);
            File.Move(temp, DataPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    public async Task<string> CreateExportAsync(List<Loan> loans)
    {
        var name = $"kitrelay-export-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.json";
        var path = Path.Combine(FileSystem.CacheDirectory, name);
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, loans, LoanJsonContext.Default.ListLoan);
        return path;
    }
}
```

### `KitRelay/MainPage.xaml`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:KitRelay" x:Class="KitRelay.MainPage"
             Title="KitRelay" SafeAreaEdges="Container" BackgroundColor="{AppThemeBinding Light=#EFF5F3, Dark=#102421}">
    <Grid RowDefinitions="Auto,Auto,Auto,*" RowSpacing="8" Padding="16,12">
        <VerticalStackLayout Spacing="2">
            <Label Text="EQUIPMENT HANDOFF LOG" FontAttributes="Bold" FontSize="12" />
            <Label x:Name="Summary" FontSize="21" FontAttributes="Bold" />
        </VerticalStackLayout>
        <Grid Grid.Row="1" ColumnDefinitions="*,*" ColumnSpacing="8">
            <Button Text="New handoff" BackgroundColor="#006453" TextColor="White" Clicked="AddClicked" />
            <Button Grid.Column="1" Text="Export JSON" Clicked="ExportClicked" />
        </Grid>
        <HorizontalStackLayout Grid.Row="2" Spacing="10">
            <Switch x:Name="ActiveOnly" Toggled="FilterChanged" SemanticProperties.Description="Show active loans only" />
            <Label Text="Show active loans only" VerticalOptions="Center" />
        </HorizontalStackLayout>
        <CollectionView Grid.Row="3" x:Name="LoanList" SelectionMode="Single"
                        SelectionChanged="LoanSelected" EmptyView="No handoffs to show.">
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="local:Loan">
                    <Border Padding="13" Margin="0,0,0,8" Stroke="#619188"
                            BackgroundColor="{AppThemeBinding Light=White, Dark=#1A3630}">
                        <VerticalStackLayout Spacing="3">
                            <Label Text="{Binding Item}" FontSize="17" FontAttributes="Bold" />
                            <Label Text="{Binding Detail}" />
                            <Label Text="{Binding Status}" FontSize="12" FontAttributes="Bold" />
                        </VerticalStackLayout>
                    </Border>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>
    </Grid>
</ContentPage>
```

### `KitRelay/MainPage.xaml.cs`

```csharp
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
```

### `KitRelay/MauiProgram.cs`

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;

namespace KitRelay;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder().UseMauiApp<App>();
        builder.Services.AddSingleton<LoanStore>();
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}
```

### `KitRelay/Platforms/Android/AndroidManifest.xml`

```xml
<manifest xmlns:android="http://schemas.android.com/apk/res/android">
  <application android:allowBackup="false" android:supportsRtl="true" />
</manifest>
```

### `KitRelay/Platforms/Android/MainActivity.cs`

```csharp
using Android.App;
using Android.Content.PM;
using Microsoft.Maui;

namespace KitRelay;

[Activity(Theme = "@style/Maui.MainTheme", MainLauncher = true, Exported = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
    ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize |
    ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity { }
```

### `KitRelay/Platforms/Android/MainApplication.cs`

```csharp
using Android.App;
using Android.Runtime;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace KitRelay;

[Application]
public class MainApplication(nint handle, JniHandleOwnership ownership) : MauiApplication(handle, ownership)
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
```

### `build-apk.sh`

```bash
#!/usr/bin/env bash
set -Eeuo pipefail
trap 'printf "Build stopped at line %s. Read the error above.\n" "$LINENO" >&2' ERR
cd "$(dirname "$0")"
project="$PWD/KitRelay/KitRelay.csproj"
tfm=net10.0-android
out="$PWD/artifacts"
mkdir -p "$out"
rm -f "$out/KitRelay.apk" "$out/KitRelay.apk.sha256"

# Keep these outside Git and separate from the Codespaces image SDK.
export DOTNET_ROOT="$HOME/.kitrelay/dotnet10"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export PATH="$DOTNET_ROOT:$PATH"
sdk="$HOME/.kitrelay/android-sdk"
jdk="$HOME/.kitrelay/jdk"
mkdir -p "$DOTNET_ROOT" "$sdk" "$jdk"

if [[ ! -x "$DOTNET_ROOT/dotnet" ]]; then
  curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$HOME/.kitrelay/dotnet-install.sh"
  bash "$HOME/.kitrelay/dotnet-install.sh" --channel 10.0 --quality GA --install-dir "$DOTNET_ROOT"
fi
# Ignore an unrelated global.json that might exist above the repository.
cd "$HOME/.kitrelay"
dotnet --version
dotnet workload install maui-android --skip-manifest-update
# Microsoft target installs both SDKs. Paths must be absolute.
dotnet build "$project" -t:InstallAndroidDependencies -f "$tfm" \
  -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$jdk" \
  -p:AcceptAndroidSDKLicenses=True

java_bin="$(find "$jdk" -type f -path '*/bin/java' | sort | head -n 1)"
if [[ ! -x "$java_bin" ]]; then
  echo "Java executable not found under $jdk" >&2
  exit 1
fi
export JAVA_HOME="$(dirname "$(dirname "$java_bin")")"
export PATH="$JAVA_HOME/bin:$PATH"

key="$HOME/.kitrelay/classroom.p12"
# Local classroom key only. Never upload it or use it for production.
if [[ ! -f "$key" ]]; then
  (umask 077; keytool -genkeypair -noprompt -storetype PKCS12 -keystore "$key" \
    -storepass kitrelay-classroom -keypass kitrelay-classroom -alias kitrelay \
    -keyalg RSA -keysize 2048 -validity 3650 -dname 'CN=KitRelay Classroom')
fi
publish_dir="$out/.publish"
rm -rf "$publish_dir"
dotnet publish "$project" -f "$tfm" -c Release -o "$publish_dir" \
  -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$JAVA_HOME" \
  -p:AndroidPackageFormats=apk -p:AndroidKeyStore=true \
  -p:AndroidSigningKeyStore="$key" -p:AndroidSigningKeyAlias=kitrelay \
  -p:AndroidSigningKeyPass=kitrelay-classroom -p:AndroidSigningStorePass=kitrelay-classroom

shopt -s nullglob nocaseglob
signed_files=("$publish_dir"/*-signed.apk)
if [[ ${#signed_files[@]} -ne 1 ]]; then
  echo "Expected one signed APK in $publish_dir" >&2
  exit 1
fi
signed="${signed_files[0]}"
signer="$(find "$sdk/build-tools" -type f -name apksigner | sort -V | tail -n 1)"
if [[ ! -x "$signer" ]]; then
  echo 'Android apksigner not found.' >&2
  exit 1
fi
"$signer" verify --verbose "$signed"
cp "$signed" "$out/KitRelay.apk"
(cd "$out" && sha256sum KitRelay.apk > KitRelay.apk.sha256)
ls -lh "$out/KitRelay.apk"
printf 'Ready: artifacts/KitRelay.apk\n'
```
