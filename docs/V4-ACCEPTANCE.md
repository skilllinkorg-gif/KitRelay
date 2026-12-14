# KitRelay v4 | Phone acceptance checklist

Record phone model, Android version, orientation and exact observed outcome. Run on demo records before using class data.

| Check | Expected outcome |
|---|---|
| Open each of Loans, Stock, Agenda and Tools; open a child in each, then switch between tabs | Bottom tabs remain present on normal app pages and switching back keeps that tab’s stack. No top native toolbar appears. |
| On New handoff, open the keyboard, rotate to landscape and scroll to Save; then repeat with a larger system font | Save remains reachable by scrolling; no fixed overlay covers it. Verify gesture and three-button Android modes if available. |
| Scroll long Stock, Agenda and History lists | Last row opens; bottom tabs do not move with the list. |
| Try a double tap on Open and Save | A single navigation or write occurs. Busy feedback shows during database work. |
| Set theme, artwork, 7-day default checkout and active-only; force stop and reopen | Settings persist and new checkout defaults use 7 days. |
| Set up `KIT-DEMO`: 5 total, 1 in service, threshold 1, then lend 3 | 1 available, low-stock badge appears. An additional checkout of 2 is rejected. |
| Partially return 1 of 3 | Original record has 2 open; returned filter contains a separate 1-unit receipt; available becomes 2; audit shows both actions. |
| Archive an outstanding item and inspect Agenda’s Archived open filter | Record remains discoverable and still holds units until returned. |
| Attach a JPEG or PNG, force stop, reopen, replace, remove | Photo persists until removed. An oversized file is refused. |
| Open Tools → Borrower directory and Operations report | Borrower grouping and stock/overdue metrics reflect the test transactions. |
| Share each CSV and JSON; re-import JSON; try a malformed file | Existing IDs and tags are skipped; malformed input writes nothing. Keep exports out of public repositories. |
| Upgrade from existing v3 in the same Codespace without uninstalling | Your earlier equipment, loan records and Preferences remain in place. Back up first. |
| Repeat checkout and returns in airplane mode | Internal app workflows run offline; external share destinations may require connectivity. |

Verification included with the archive: SQLite statement smoke tests, XML/asset-reference checks, ZIP integrity, Bash syntax, archive installation into a scratch Git repo, and source lexical checks. An actual Android build and device interaction were not run here.
