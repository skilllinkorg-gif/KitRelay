# KitRelay 3.0.0 | Codespaces update

This is the full Android app source. On an existing KitRelay repository the ZIP replaces only the paths it contains, and does not delete anything. Commit or back up your current changes first. Keep your existing `.gitignore` and the same Codespace to reuse the original APK signing key.

1. Upload `kitrelay-v3-update.zip` into the repository root, next to `build-apk.sh`.
2. In the Codespaces terminal:

   ```bash
   cd "$(git rev-parse --show-toplevel)"
   python3 -m zipfile -e kitrelay-v3-update.zip .
   git status --short
   bash build-apk.sh
   ```

3. Wait for `Ready: artifacts/KitRelay.apk (KitRelay 3.0.0)`. If the build fails, an older APK may still exist at that path; do not install it as v3. Download the verified APK and install it **over** your current KitRelay if it uses the same signing key. On a signing conflict, export the old app’s JSON first. Uninstalling clears the local database.
4. On a clean repo, if you want to track only the APK under `artifacts`, use `/artifacts/*` and `!/artifacts/KitRelay.apk` in `.gitignore`. Also ignore `**/bin/`, `**/obj/`, `*.p12` and the update ZIP. Never commit the signing key or real user exports.
5. The build remains Android ARM64. No Windows, iOS, external database server, or extra database package is required.

## How stock works

- A catalog tag identifies equipment stock, not a single unit. Tags use letters A–Z, digits, hyphen, underscore or period, case-insensitively.
- Available = total minus units in service minus outstanding handoff quantities for the matching tag. Archived but unreturned handoffs still hold stock and can be marked returned from their detail screen. A handoff without a catalog match works as a standalone handoff.
- The capacity checks and writes run within the same serialized database transaction. Saving a checkout, reopening a returned handoff, or editing a quantity cannot increase borrowing beyond available stock. Changing stock cannot leave existing outstanding quantities uncovered.
- The upgrade keeps the original application ID, signing key path, v2 database filename, loan schema and Preferences keys. The catalog table is added on open. If coming straight from v1, v2’s JSON migration still runs once and leaves its source untouched.
- JSON v3 adds the catalog. v1 array exports and v2 JSON backups are still accepted. Existing IDs/tags are not overwritten; an incompatible capacity cancels the merge. Backups omit audit history, Preferences and deletion markers. CSV remains a handoff report.

## Phone acceptance checks

1. Install over the previous version and verify an old handoff, archive state, theme and sort still exist. Open all three bottom destinations and test both system themes.
2. Register `CAM-A`, name `Tripod camera`, 4 total, 1 in service, low threshold 1. Verify 3 available. Borrow 2 from the equipment details; verify 1 available and low-stock status. Try borrowing 2 more and verify the app refuses it.
3. Archive the open loan and verify 1 remains available. Open the record from the catalog, return it, and verify 3 available. Reopen a return when stock is insufficient and verify rejection.
4. Try changing total below existing checked-out plus service count and removing a catalog entry that still has checked-out units. Both should be refused. Confirm the dashboard agenda and overdue chip route correctly.
5. Export and import JSON with catalog and handoffs. Reimport to confirm deduplication; try a backup with an over-capacity checkout and confirm no part of it is merged. Import a v2 backup to check compatibility. Try CSV sharing, then repeat basic stock flows offline after force-stop.
6. Capture genuine screenshots of the dashboard, stock catalog/detail, return agenda, and backup page with demo data; record observed results for submission.

Validation performed for the ZIP: XML structure, XAML event names, shell syntax, and representative SQL statements. No MAUI compilation or Android runtime test was performed here.

Reference: [MAUI border and round rectangle](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/border?view=net-maui-10.0), [MAUI safe areas](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/safe-area?view=net-maui-10.0).

## Exact repository paths

Files marked **Existing** overwrite prior KitRelay files. **New** means new since v2. Both categories are extracted to their listed relative paths.

- **Existing:** `KitRelay/App.cs`
- **New:** `KitRelay/Data/InventorySql.cs`
- **New:** `KitRelay/Data/LoanStore.Inventory.cs`
- **Existing:** `KitRelay/Data/SqlText.cs`
- **New:** `KitRelay/Design/KitDesign.cs`
- **New:** `KitRelay/Domain/Equipment.cs`
- **Existing:** `KitRelay/Domain/LoanQuery.cs`
- **Existing:** `KitRelay/Domain/LoanRules.cs`
- **Existing:** `KitRelay/EditPage.xaml`
- **Existing:** `KitRelay/EditPage.xaml.cs`
- **Existing:** `KitRelay/GlobalUsings.cs`
- **Existing:** `KitRelay/KitRelay.csproj`
- **Existing:** `KitRelay/Loan.cs`
- **Existing:** `KitRelay/LoanStore.cs`
- **Existing:** `KitRelay/MainPage.xaml`
- **Existing:** `KitRelay/MainPage.xaml.cs`
- **Existing:** `KitRelay/MauiProgram.cs`
- **New:** `KitRelay/Pages/AgendaPage.cs`
- **New:** `KitRelay/Pages/EquipmentDetailPage.cs`
- **New:** `KitRelay/Pages/EquipmentEditorPage.cs`
- **Existing:** `KitRelay/Pages/HistoryPage.cs`
- **New:** `KitRelay/Pages/InventoryPage.cs`
- **Existing:** `KitRelay/Pages/LoanDetailPage.cs`
- **Existing:** `KitRelay/Pages/ReportsPage.cs`
- **Existing:** `KitRelay/Pages/SettingsPage.cs`
- **Existing:** `KitRelay/Pages/ToolPage.cs`
- **Existing:** `KitRelay/Pages/TransferPage.cs`
- **New:** `KitRelay/Pages/WorkspacePage.cs`
- **Existing:** `KitRelay/Platforms/Android/AndroidManifest.xml`
- **Existing:** `KitRelay/Platforms/Android/MainActivity.cs`
- **Existing:** `KitRelay/Platforms/Android/MainApplication.cs`
- **Existing:** `KitRelay/Platforms/Android/Resources/xml/microsoft_maui_essentials_fileprovider_file_paths.xml`
- **Existing:** `KitRelay/Services/AppSettings.cs`
- **Existing:** `KitRelay/Services/TransferFiles.cs`
- **Existing:** `PROJECT-DOCUMENTATION.md`
- **Existing:** `build-apk.sh`
- **New:** `docs/KITRELAY-V3-UPDATE.md`
