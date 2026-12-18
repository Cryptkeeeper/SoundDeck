# SoundDeck

Kolton's replacement for SteelSeries Sonar: per-app audio channels (Game, Chat, Media, Aux), mic processing, EQ, GoXLR support and a Stream Deck plugin. C# (.NET Framework `csc`), build with `build.bat`. Source on GitHub `Cryptkeeeper/SoundDeck` (public); friends auto-update from its Releases.

## Running and restarting

- The user runs the DEV copy (`SoundDeck.exe` next to `SoundDeck.cs`). It never self-updates; installed copies live in `%LOCALAPPDATA%\Programs\SoundDeck`.
- Never launch SoundDeck from the agent shell: it would read and save the sandbox's private settings copy (see root CLAUDE.md).
- Close: send the line `quit` to `127.0.0.1:47123` (can take ~10 s; confirm the process is gone before building).
- Start: `explorer.exe C:\Users\kolton\Documents\CLAUD\sd-probe\SoundDeck-autostart.lnk`.
- If a setting seems to vanish, check the real settings through WMI before trusting the shell's view.

## Publishing a release (ask the user first; they say "Yes, publish it")

1. Close SoundDeck (above).
2. `Installer\publish-update.ps1 -Version x.y.z -Notes "a|b"` run with NO `-NoOpen` (that switch builds without uploading; `-UploadOnly` uploads a built folder). Never lower the version. Notes are compiled into the exe ("What's new") and prepended to `ReleaseNotes.txt`.
3. Verify with `sd-probe\verify-release.ps1` (signature, zip hash, inner exe version, installer hash). It never loads SoundDeck.exe.
4. Relaunch via the explorer shortcut.
5. `push-source.bat "message"` uploads the source as one commit. A one-off GitHub 422 "not a valid blob" is fixed by an immediate rerun.

Details and constraints:
- The upload token is DPAPI-encrypted at `%USERPROFILE%\.sounddeck-signing\github-token.txt`. `connect-github.bat` must be run by the user, not by Claude.
- `update.txt` is RSA-SHA256 signed with `%USERPROFILE%\.sounddeck-signing\update-signing-key.xml`. Never share or commit it. Losing it means installed copies cannot update. The public key is embedded in `Updater.cs`.
- The update zip also carries `plugin.zip`; the Updater replaces the Stream Deck plugin, so friends never reinstall it.
- `SoundDeckSetup.exe` bundles `redist\rnnoise_mono.dll` (gitignored; `build-installer.bat` stops if it is missing or not the official v1.10 file). VBCABLE is not committed (license).
- Never reflection-load `SoundDeck.exe` in PowerShell (locks the file, breaks the next build). Keep testable logic in standalone files (MicFilters.cs, MicDevices.cs, Addons.cs) and compile a small test exe with `csc`.

## Conventions

- Anything a friend should get needs a version bump through publish-update.
- Temporary Testing page (`Testing.cs`): add a `TestItems` entry for each new feature and bump its `Since` version when the feature changes. Remove it only when the user says testing is done (delete Testing.cs, drop it from build.bat, the nav names array, `BuildTesting()` and the last `NavGroups` entry in Layout.cs). The user's results are in `%APPDATA%\SoundDeck\test-results.txt` (real AppData; read via WMI).
- Audio devices are matched by NAME (`MicDevices.PlainName`, `SameMic`, `OutputMoves`) because the Arctis keeps getting new IDs. Don't flag that Game/Media on the LG monitor and Chat on the Arctis is intentional.
- Features run on friends' GoXLRs and Stream Deck dials too; keep them working for several users, not just this PC.
- Moonlight/Remote Play streams: apps follow Steam Streaming Speakers while streaming (1.9.8).
- Mic: skip Windows effects (raw mic is the real echo fix); echo removal and the breath/vape filter (Breath.cs) are opt-in.
