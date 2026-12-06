# Changelog

## [Unreleased]
- Releases: `.github/workflows/release.yml` tests, builds, packages and publishes `KinetikStats.zip` and `KinetikStats-portable.zip` (with checksums). A `v*` tag makes a full release; a push to the `dev` branch makes a pre-release tagged `vX.Y.Z-dev.N`. `.github/` is no longer git-ignored.
- Portable mode: put a `portable.txt` file next to the exe (or use Settings → General → Portable mode) and settings, timeline, screen time, profiles and sessions are kept in `KinetikStats-data` beside the exe. Nothing is read from or written to the registry, `%LOCALAPPDATA%`, `%APPDATA%` or Documents (except the optional Run-at-startup entry and the suite's shared diagnostics and recovery folders).
- Settings window opens wide enough for its page column at any display scaling, and inside the screen, so it no longer needs resizing.
- Settings: text no longer clips at display scaling above 100%. Page titles, section headers, rows, toggles, sliders, buttons, input boxes, the Arrange list, theme tiles, accent dots, charts and the Timeline, Crashes and Screen time lists now scale with DPI, and each row's title and description are sized to their fonts.
- CPU fan speed: a new stat (rpm) read from the motherboard's Super I/O chip through PawnIO; needs admin and a board that reports a fan. Settings → Stats → Processor also has "Copy sensor report", which copies every CPU, motherboard and GPU sensor the app can see, for finding out why a reading (temperature, power, fan) is missing.
- Overlay: apps the overlay ignores. Right-click the overlay in a game and choose "Never show in <app>", or manage the list in Settings → Overlay → "Apps the overlay ignores". A listed app never counts as a game: no automatic overlay and no session log. Applies to automatic mode.
- Overlay: "Show automatically in games" now wins over "Show game overlay" (which turns off), so the overlay no longer stays up with no game open. The hotkey then hides or shows it for the current game only.
- Overlay: the frame time graph is now a line chart with a dashed 60 fps guide and amber dots on spikes (frames over 25 ms). The taskbar keeps bars.
- Project setup: `scripts/env.ps1`, `build-test.ps1` (tests then numbered exe in `test\`), `CLAUDE.md`.
