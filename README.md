# KitRelay: Equipment Handoff Log

KitRelay is an Android-only .NET MAUI project for tracking lab equipment handoffs offline. Confirm the project idea is not already taken by another team before submitting.

## Build entirely in GitHub Codespaces

1. Create a GitHub repository named `kitrelay` and initialize it with a README. Open **Code > Codespaces > Create codespace on main**. Use the browser editor; no local IDE, emulator, Android Studio, or GitHub Actions is needed.
2. Upload `kitrelay-codespaces.zip` into the repository root using the Explorer context menu. In the integrated Bash terminal, run the following from the repository root. This overwrites the starter README with this project README.

   ```bash
   cd "$(git rev-parse --show-toplevel)"
   python3 -m zipfile -e kitrelay-codespaces.zip .
   bash build-apk.sh
   ```

3. Wait for `Ready: artifacts/KitRelay.apk`. The first build downloads the .NET 10 SDK, Android workload, JDK and Android SDK into the codespace and can take several minutes. Do not download an unsigned intermediate package. The script verifies the APK signature before copying the file to `artifacts/`.
4. In Explorer, expand `artifacts`, right-click `KitRelay.apk`, and select **Download**. If opening Codespaces from your computer, transfer the APK to your Android phone using your preferred file transfer. On the phone, open the downloaded file; if Android prompts, allow installs from that specific source just long enough to install the app. This classroom test APK is signed with a local classroom key generated inside this codespace, not a production key.
5. Launch **KitRelay**. Use Android 7.0 (API 24) or later. If a rebuild from a different codespace is refused due to a signing conflict, use the original codespace, or export test records and uninstall the old app before reinstalling. Uninstalling clears the local records and filter setting. JSON export is not an in-app restore feature.

## What to test

- Tap **New handoff** and try saving blank fields. Expect a validation message and no new record.
- Save a demo item and borrower. Choose yesterday to test **OVERDUE**, or tomorrow for **ON LOAN**.
- Tap the item and choose **Edit**. Save a different due date and check the list.
- Force-stop and reopen the app. Verify the record and edited values remain.
- Tap the item and choose **Mark returned**. Turn on **Show active loans only** and verify the returned item disappears. Force-stop and reopen again; verify the switch remains on. Turn it off to reveal the returned item.
- Tap **Export JSON** and verify the Android share sheet opens. Send the file only to a trusted destination; the file includes borrower names. Use demo data for class screenshots.
- Delete a record, confirm, and reopen the app to verify it stays deleted.
- Repeat the primary create/edit/return flow with airplane mode enabled to demonstrate local-only storage.

See [PROJECT-DOCUMENTATION.md](PROJECT-DOCUMENTATION.md) for the source inventory, manual, four-person split, and evidence checklist. Runtime behavior needs to be verified on an Android phone; the signature check alone does not verify UI or persistence.
