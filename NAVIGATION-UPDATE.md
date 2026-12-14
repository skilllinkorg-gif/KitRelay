# KitRelay v3 headless dashboard and shared back navigation

Run from the existing repository root:

```bash
python3 -m zipfile -e kitrelay-navigation-refresh.zip .
python3 apply-kitrelay-navigation.py
git diff --stat
bash build-apk.sh
```

The script validates its expected edit points before touching source files and can be run again safely. It leaves EquipmentDetailPage.cs, the storage layers, data and APK signing untouched. Your previous EquipmentDetailPage.cs syntax correction must already be present.

## Source paths

- Add `KitRelay/Design/PageChrome.cs`: centralized native-toolbar toggle, accessible Back control and shared themed heading.
- Patch `KitRelay/MainPage.xaml.cs`: hide native toolbar, keep the dashboard's own content and bottom destinations.
- Patch `KitRelay/EditPage.xaml.cs`: display shared header above existing scrollable editor.
- Patch `KitRelay/Pages/ToolPage.cs`: shared header above existing scroll body; also fixes an old C# Container preset if present.
- Patch `KitRelay/Pages/InventoryPage.cs`: shared header above existing filters and list.

## Phone checks

Check there is no duplicate toolbar on the dashboard. From Inventory, open an equipment detail and return to the same list with the in-app Back control. From a handoff, open Edit and verify both the in-app and Android Back controls return to the previous screen. Open the keyboard on Edit, check the input and Back layout in light and dark themes, and verify the Android status bar is still present. Core app data should be unchanged.

The patch application, rerun, and mismatched-source rejection were tested against representative source snippets. No full MAUI compile or Android UI test was performed here.
