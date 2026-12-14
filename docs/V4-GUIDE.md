# KitRelay v4 | Codespaces upgrade and build

The bundle is a complete Android source tree, not another v3 patch. Use your original Codespace if at all possible: its classroom signing key at `~/.kitrelay/classroom.p12` lets Android install v4 over v3. Export a JSON backup from your old app before updating. Never commit or share the classroom key or real user exports.

## Existing repository

1. Upload the downloaded ZIP next to your current `build-apk.sh`. In Explorer rename the entire filename to `kitrelay-v4-complete.zip` if the browser changed it. Do not upload the ZIP as source to GitHub.
2. From the Codespaces repository root:

   ```bash
   cd /workspaces/KitRelay &&
   python3 -m zipfile -t kitrelay-v4-complete.zip &&
   stage="$(mktemp -d)" &&
   python3 -m zipfile -e kitrelay-v4-complete.zip "$stage" &&
   bash "$stage/install-source.sh" &&
   python3 docs/V4-SQL-CHECK.py &&
   bash build-apk.sh
   ```

   The installer saves your old project and build script outside the repo and shows the backup path. It replaces the complete `KitRelay/` source directory rather than leaving stale classes alongside v4. Existing README, Git history, APK, `.gitignore` and signing key are not replaced by the installer. The build replaces `artifacts/KitRelay.apk` only after verifying the new signature. Review `git status --short` before committing; add actual project and guide changes, not the source ZIP.

3. Wait for `Ready: artifacts/KitRelay.apk (KitRelay 4.0.0)`. If the script stops first, the APK in `artifacts/` might still be v3. Download the new file only after that success line. The build targets Android 7.0+ on ARM64. If downloaded through the GitHub repo, first commit and push the verified APK.
4. On Android, open the installer from Downloads. Install over your current copy. Do not uninstall to force an update: that erases the app’s records, preferences and photos. A different signing key cannot update an existing install. If you cannot use the old key, export from the old app first and only reinstall after verifying the exported file is safe outside the app.

## Fresh repository

Extract the ZIP to an empty GitHub Codespaces repo, then run `bash build-apk.sh`. No separate patch, Android Studio, desktop IDE, emulator, or external database is required. The first build downloads .NET, Java and Android workloads. The shell script creates a local classroom key only when one does not already exist.

## Screen map

| Tab | Flows |
|---|---|
| Loans | Search, due quick filters, sorting, category filters, create, catalog picker, edit, favorite, archive, restore, extend, duplicate, full/partial return, share summary, record history |
| Stock | Search and availability filters, create/edit stock pools, service units, low thresholds, stock progress, attach/replace/remove a JPEG or PNG, checkout, linked records |
| Agenda | Chronological return queue and overdue/today/soon/later/archived-open filters |
| Tools | Operations report, borrower directory, activity history, JSON import/export, separate loan and inventory CSV exports, preferences, and offline help |

## Implementation notes

- A native MAUI `TabbedPage` owns bottom navigation. Each destination has a separate `NavigationPage` stack. The top native app bar is explicitly disabled by the common screen base. On child pages Back is an in-content control. Android status/navigation indicators are intentionally not hidden.
- List screens use a finite grid row with a single `CollectionView`; filters scroll with the list. Forms use a single `ScrollView` with bottom spacing. Busy feedback lives beside, not over, the scroll area. Search uses a 170 ms quiet period; button operations prevent duplicate concurrent actions per page.
- SQLite uses the previous `kitrelay-v2.db`, SQL schema, legacy migration marker and deletion markers. A partial return makes one returned receipt row and reduces outstanding quantity in one transaction. Returned and archived record filters are distinct; archived open loans still reserve stock.
- Preferences retain the prior theme, sort, active-filter and due-window keys. The default checkout duration and artwork preference are new. JSON backup remains v3-compatible and excludes audit history, device preferences, deletion markers and photos. Original JSON backups (v1 array and v2 object) can be merged. Backups never overwrite matching records.
- Photo files are private to the app and not included in JSON, limited to JPEG/PNG, 8 MB and 20 megapixels. Retain originals outside the app if required. Stock photos are user-supplied, not generated evidence.
- The custom logo, launcher icon, tab icons and UI spot illustrations are included as offline SVG resources. See `docs/V4-FILES.txt` for paths.
- The archive is not a verified APK. The checks included here do not replace compiling the Android workload and testing on your phone.

## Companion documentation

- `docs/V4-ACCEPTANCE.md`: expected behaviors for phone testing.
- `docs/V4-SQL-CHECK.py`: portable smoke tests for the shipped SQL, using Python’s built-in SQLite.
- `docs/V4-FILES.txt`: complete archive inventory.
