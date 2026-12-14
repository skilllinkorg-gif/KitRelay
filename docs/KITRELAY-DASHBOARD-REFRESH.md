# KitRelay v3 dashboard refresh

Use with the **existing v3 repository**. Overwrites only `KitRelay/MainPage.xaml` and `KitRelay/MainPage.xaml.cs`. The native toolbar is hidden on the dashboard. Existing subpage headers, SQL, Preferences keys, File I/O, signing, and data remain unchanged. Keep the earlier corrections to `EquipmentDetailPage.cs` and `ToolPage.cs`.

## GitHub Codespaces

Back up or commit your current dashboard changes. Upload this ZIP into the repository root, next to `build-apk.sh`. If the browser added words to its filename, rename the entire filename in Explorer to `kitrelay-dashboard-refresh.zip` first.

```bash
cd "$(git rev-parse --show-toplevel)" &&
python3 -m zipfile -t kitrelay-dashboard-refresh.zip &&
python3 -m zipfile -e kitrelay-dashboard-refresh.zip . &&
bash build-apk.sh
```

The existing build script still labels the APK as v3.0.0. Download `artifacts/KitRelay.apk` only after the new build finishes. Use the same Codespace to keep the signing key and update the app without uninstalling.

## Android acceptance checks

1. Rotate into landscape or increase the display/font size. The dashboard title and filters should scroll with the list; Inventory, Agenda and Workspace stay at the bottom.
2. Type quickly in Search. The results should update after the 180 ms quiet period. Expand Filters, choose a category/status/sort, and use Clear. Clear also resets the saved default status and sort.
3. Tap a record's Open button quickly twice. Only one detail page should open. Return, edit a real demo record and check that the dashboard reloads. Check Inventory, Agenda, and Workspace still open.
4. Tap Refresh and verify visible loading text. Test both light and dark mode, the Android keyboard, and a longer list. The patch does not diagnose stalls inside other pages.

Validation: XML parsing, XAML handler cross-reference and ZIP integrity were checked here. Build, scroll behavior and touch response require phone verification.
