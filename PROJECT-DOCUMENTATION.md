# KitRelay 3.0 | Project documentation

**Team:**
- A 
**Device, Android version, build commit and test date:**
-

## User manual

1. Select **New** to record equipment, borrower, due date and quantity. Add optional tag, category, location and notes.
2. Search from the dashboard, narrow records by category or status and change the sort order. Tap a record to edit, duplicate, favorite, return, reopen, extend, archive, restore, review history, or delete. Use **Archived** to see archived records.
3. Open **Tools → Reports** for outstanding units and upcoming due dates; open **Activity history** for the latest 200 actions.
4. Open **Tools → Settings** for the theme, default status and due-soon window. The app remembers the last sort automatically.
5. Open **Tools → Backup and export** for CSV reporting and JSON backup or import. Keep the JSON somewhere outside the app. Imports skip IDs already present or deleted on the current installation. Backup files contain borrower data, so avoid public destinations.

## Storage and course concepts

- SQLite: schema, indexes, parameter binding, inserts, updates, deletes, deduplication, transactional writes, audit history and legacy migration.
- File I/O: app-private legacy JSON, bounded backup import through Android's picker, JSON serialization, spreadsheet-compatible CSV, and Android share sheet.
- Preferences: last sort, default status, due-soon window and light/dark/system appearance.
- More concepts: C#/XAML, records, LINQ, dependency injection, event handlers, asynchronous operations, input validation, navigation, accessibility through native controls, and packaging. Compare this list against your actual syllabus.

## Suggested module ownership

1. Main dashboard, XAML binding, search/filter and report screens.
2. Editor, detail screen, lifecycle actions and validation.
3. SQLite schema, migration, history, transaction and deduplication tests.
4. Preferences, file transfers, Codespaces publishing and installation tests.

## Submission evidence

Use real screenshots from the installed APK: dashboard with demo records, edit form, overdue filter, activity history, reports, settings and JSON share screen. Record actual test results using the checklist in `docs/KITRELAY-V3-UPDATE.md`. The archive contains the complete Android project source. Submit the full repository, verified APK and documentation as required by your instructor.

## Version 3 additions

- Inventory workspace: create, search, filter, edit, and remove equipment catalog records; track stock in service and low-stock limits. Catalog tags match handoffs without changing earlier handoff IDs.
- Return agenda: follow overdue, today, upcoming and later returns. The dashboard provides immediate access to Inventory, Agenda and Workspace.
- Stock changes and loans use SQLite transactions, and v3 JSON file transfers include the catalog. Preferences retain theme, sorting, default status and the due-soon window.
- See the update guide for the exact file inventory, backup limitations and phone acceptance checklist.
