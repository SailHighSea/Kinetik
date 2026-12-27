# Changelog

## [Unreleased]
- About: a Get PkgMngr button. README: a new centred header with badges and buttons, and new Settings screenshots.
- Icons: an optional animated Pixel set (in stat colours, terminal green or amber) for the bar, overlay and widget, and three pixel tray icons (Prompt and cursor, Pixel chip, Load bars). The current icons stay the default.
- Settings: fixed the page column sitting left of centre, with a wider margin on the right.
- Updates: checks when Kinetik starts and then every 1, 6, 12 or 24 hours (12 by default), with a Windows notification once per new version. About has What's new, Skip this version and a download progress bar, and shows a failed install there with a Retry button.
- Settings: redesigned around a Home page instead of a sidebar. A card with an on/off switch for each of Taskbar stats, Game overlay, Desktop widget and Dashboard, then Alerts, This PC, Theme and General, each with tabs. Warning limits and notifications moved from General to Alerts, and taskbar behaviour options to Taskbar stats.
- Settings: search (Ctrl+F) across every option, changeable from the results.
- Settings: fixed overlapping drop-downs and search boxes on Screen time, Timeline and Crashes, and a cut-off hint on the overlay's contents, at display scaling above 100%.
- Benchmarks: a throttling check in the report, and a Game history view of average and 1% low FPS per session with graphics driver changes marked.
- About, the exe details and the README now say this version is modified by SailHighSea, beside the original copyright. README badges point to SailHighSea/Kinetik.
- Benchmarks: the report finds stutters, marks them on the frame-rate graph and lists the worst with what else was happening. The comparison shows stutters a minute.
- Benchmarks: a report window (Settings → Overlay → Open report) with averages, lows, a CPU or GPU limit verdict, frame-rate and frame-time graphs and temperatures, and a two-run comparison. Recording now also collects GPU busy.
- Updates: Settings now checks by itself (can be turned off) and says when a newer version is out, with a button to download and install it. Portable and renamed copies are replaced where they are, under the same file name.
- New icon: an orange chip with a bolt on graphite, for the app, tray, taskbar and desktop shortcut. The tray colour choices remain.
- Updates: "Check for updates" now looks at SailHighSea/Kinetik releases, and says so when there is no full release yet.
- Test builds show their build number after the version, for example "5.0.4 (b027)".
- FPS counter: no longer refuses to start without admin. It also works for accounts in Windows' "Performance Log Users" group, as do the overlay features that depend on it. CPU temperature and power still need admin.
- Overlay: position presets (top or bottom, left, centre or right) that stay put as the overlay changes size; dragging leaves the preset. They replace the "Reset position" button.
- Benchmarks: a second "… frames.csv" file records every frame time while recording.
- Overlay: optional "CPU busy line" in "Analysis", with CPU wait, split the way Intel's PresentMon does it (DirectX games). Both are also columns in the per-frame log.
- Overlay: optional "GPU busy line (estimate)" in "Analysis", also added as a column in the per-frame log. It is worked out from Windows' graphics queue events, can read high, and starts off.
- Overlay: "Analysis" draws every frame of the last 3 seconds in its frame-time box.
- Overlay: "Analysis" layout. A large frame rate along the top (left, centre or right), a 10-second frame-rate graph along the bottom and a 3-second frame-time box, covering the game window or screen and always click-through. An optional "CPU and GPU box" shows hardware stats top left. Needs admin, like the other FPS readings.
- Overlay: two panel layouts besides the strip. "Grouped" gathers stats under FPS, CPU, GPU and RAM; "List" names one stat per line. Both use text names, hide readings that have no value yet, and keep a darker background.
- Overlay: "Keep inside the game window" (on by default). In a windowed game the overlay is placed inside the window, scales with its size, wraps onto more rows in small windows, follows it when moved or resized, and in automatic mode hides as soon as another app is in front.
- Overlay: "Your games" (Settings → Overlay). Pick a running app, or type its process name, and it counts as a game even in a window: the automatic overlay shows while it is in front (adding one turns that mode on), with no admin rights needed. Session logs and follow/close-with-game apply to it too.
- PawnIO: the "Get PawnIO" button is now "Install PawnIO". After a confirmation it downloads the official installer from GitHub into an administrator-only temporary folder, runs it only if its signature is trusted and belongs to PawnIO's author, then offers to restart. Failures offer the website instead.
- Lower memory use (ported from upstream's v5 memory work, staying on .NET 8): the CPU name and rated clock come from the registry, so WMI only loads when something else needs it (the CPU clock reading may differ by a few MHz); the FPS meter no longer keeps closed processes forever; sensor lookups allocate less; memory is trimmed after the game overlay closes or the desktop widget is switched off; non-concurrent GC, GC ConserveMemory and no tiered PGO.
- Releases: `.github/workflows/release.yml` tests, builds, packages and publishes `KinetikStats.zip` and `KinetikStats-portable.zip` (with checksums). A `v*` tag makes a full release; a push to the `dev` branch makes a pre-release tagged `vX.Y.Z-dev.N`. `.github/` is no longer git-ignored.
- Portable mode: put a `portable.txt` file next to the exe (or use Settings → General → Portable mode) and settings, timeline, screen time, profiles and sessions are kept in `KinetikStats-data` beside the exe. Nothing is read from or written to the registry, `%LOCALAPPDATA%`, `%APPDATA%` or Documents (except the optional Run-at-startup entry and the suite's shared diagnostics and recovery folders).
- Settings window opens wide enough for its page column at any display scaling, and inside the screen, so it no longer needs resizing.
- Settings: text no longer clips at display scaling above 100%. Page titles, section headers, rows, toggles, sliders, buttons, input boxes, the Arrange list, theme tiles, accent dots, charts and the Timeline, Crashes and Screen time lists now scale with DPI, and each row's title and description are sized to their fonts.
- CPU fan speed: a new stat (rpm) read from the motherboard's Super I/O chip through PawnIO; needs admin and a board that reports a fan. Settings → Stats → Processor also has "Copy sensor report", which copies every CPU, motherboard and GPU sensor the app can see, for finding out why a reading (temperature, power, fan) is missing.
- Overlay: apps the overlay ignores. Right-click the overlay in a game and choose "Never show in <app>", or manage the list in Settings → Overlay → "Apps the overlay ignores". A listed app never counts as a game: no automatic overlay and no session log. Applies to automatic mode.
- Overlay: "Show automatically in games" now wins over "Show game overlay" (which turns off), so the overlay no longer stays up with no game open. The hotkey then hides or shows it for the current game only.
- Overlay: the frame time graph is now a line chart with a dashed 60 fps guide and amber dots on spikes (frames over 25 ms). The taskbar keeps bars.
- Project setup: `scripts/env.ps1`, `build-test.ps1` (tests then numbered exe in `test\`), `CLAUDE.md`.
- README shortened, with the game overlay first. Details moved to docs/GUIDE.md and docs/DEVELOPMENT.md, and the older version history into this file.

## v5.0.0

- **Now on .NET 8:** Kinetik Stats is one exe with the sensor library built in, so the `lib` folder is gone. It needs the free [.NET 8 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0), which Windows offers to get if it's missing. Settings, startup entries and data carry over.
- **New web dashboard:** a phone-first page for watching your stats while you game ([see above](docs/GUIDE.md#dashboard)). Every stat is a tile, in pages you build on the device itself (Game, Network and All to start): add, remove and reorder tiles, set columns per page, rename or add pages and swipe between them. The page has its own theme, graph span, text size, keep-screen-on and full-screen settings, and its layout is saved per device.
- **Smoother Now playing:** a scrolling title moves at 60 fps, whatever the animation rate.

## v4.1.0

- **Rounded menus:** right-click menus match the window's rounded corners, with a little more room around each item and a soft accent-tinted highlight under the mouse.

## v4.0.2

- **Fixed: AMD and Intel GPUs could go missing** when running as administrator if another sensor failed to start. The graphics card is now read even then.

## v4.0.1

- **QR code** for the web dashboard link, next to **Copy link** in Settings → Dashboard.

## v4.0.0: Kinetik Stats

- **New name:** Kinetik is now the name of the suite, and this app is **Kinetik Stats**: `KinetikStats.exe`, settings in `HKCU\Software\KinetikStats`, a `KinetikStats` startup task and `C:\Program Files\KinetikStats`. Updating carries everything over by itself; the old startup task is replaced the first time it runs as administrator.
- **Redesigned Settings:** grouped sidebar, page titles, settings that join into cards, and themed drop-downs, buttons and text boxes.
- **Themes** for the windows of every Kinetik app ([see above](docs/GUIDE.md#themes)), and new **OLED black**, **Mocha** and **Match app theme** widget themes.
- **Screen time:** daily screen time per app with processor, memory and disk use ([see above](docs/GUIDE.md#screen-time)).
- **Timeline** of what changed on the PC, and **Crashes** explained in plain words ([see above](docs/GUIDE.md#timeline-and-crashes)).
- **Restart as administrator** always closes the old copy, and a new **Graphite glass** app icon (the tray icon is unchanged).

## v3.1.3

- Fixed Settings reopening as soon as you closed it while Kinetik Stats' taskbar button was on.

## v3.1.2

- **Desktop widget:** dividers are now crisp and visible on every theme, a new **Divider thickness** setting (1–8 px), more options in the widget's right-click menu, and right-click menus close when you click elsewhere.
- **Safer updates:** the updater stages and checks the new files before swapping them in, and rolls back if anything fails.
- **Safer settings:** out-of-range values are backed up and corrected at startup, and settings that can't be read are never saved over.
- Default widget background opacity is now 95%.

## v3.1.0: dashboard and Now playing

- **Dashboard** as a window and a web page, with a layout editor and four themes ([see above](docs/GUIDE.md#dashboard)).
- **Now playing** on the taskbar, with cover art and playback controls ([see above](docs/GUIDE.md#now-playing)).
- **Settings backup** saved next to the exe, offered for restore on a fresh Windows install. Any installed font for the widget.
- **Companion apps** (such as a USB sensor-panel driver) can read Kinetik Stats' stats through shared memory that only your Windows account can open.
- **Faster:** bar frames take about 40% less time and full widget repaints about 45% less. Animations pause while the screen is off, the PC is locked or the widget is covered.
- **Fixed:** a window leak in the Profiles menu, a notification timer leak, and a crash when launching normally while an elevated copy was running.

## v3.0.0: gaming update

- **Game overlay:** base FPS before frame generation, 1% and 0.1% lows, a frame-time graph and render latency. It can show itself in games, move to the game's monitor and close with the game.
- **Session summaries** when a game closes, and **benchmark recording** to CSV with Ctrl+Shift+F11.
- **Notifications** for a hot CPU or GPU, low batteries, a full drive and high ping.
- **Hover graphs** on the bar with the top processes, and the bar on **every monitor's taskbar**.
- **14 new stats:** GPU hot spot and memory temperature, drive and RAM temperature, top network app, VPN status, public IP, time and date, plus the gaming stats above.
- **Profiles**, **backup and restore**, and **updates that install themselves** after checking the download's checksum.

## v2.0.4: zip download

- The download is now `Kinetik.zip`, with `Kinetik.exe` and a `lib` folder. The LibreHardwareMonitor DLLs are no longer packed inside the exe, a pattern antivirus software is wary of.
- Each DLL in `lib` is checked against the version Kinetik Stats was built with before it loads.

## v2.0.3: game overlay and FPS counter

- **New game overlay:** a slim, always-on-top strip of stats for gaming, with its own contents, text labels or icons, click-through lock, and a **Ctrl+Shift+F10** hotkey.
- **New FPS counter** for DirectX, OpenGL and Vulkan games, on the overlay, the bar or the widget (needs admin).
- **Fixed CPU power and temperature missing on some laptops:** they now fall back to Windows' own power meter and ACPI thermal zones, and Settings says when the PawnIO driver is missing.

## v2.0.2

- Fixed the widget's Background colour setting being cut off in Settings.

## v2.0.1: security fixes and update check

- Elevated startup now runs a protected copy in `C:\Program Files\Kinetik`, so other programs can't swap the exe to gain admin rights. Run Kinetik Stats once as administrator after updating to move an existing startup entry over.
- Native DLLs and helper programs load only from System32, and startup tasks are registered through the Task Scheduler API rather than a temporary file.
- New **Check for updates** button in Settings → About.

## v2.0.0: Kinetik Stats

- **New name: PC Stats Bar is now Kinetik Stats**, with a new logo. Your settings are carried over automatically the first time Kinetik Stats runs. If you had **Run at startup** on, start Kinetik Stats once as administrator (right-click → **Restart as administrator**) so it can replace the old startup entry.
- **Pixel icons (optional):** **Settings → Taskbar stats → Appearance → Icon set** (also under Game overlay → Look) switches every stat icon to an animated 12×12 pixel set, in your stat colours, terminal green or amber. **General → Tray and icon → Icon design** has three pixel tray icons.
- **Animated icons** on the bar and the widget: fans spin with fan speed, arrows stream with throughput, thermometers fill up, bolts crackle, gauges swing and more, all driven by live readings. Turn them on or off separately for the bar and the widget, and pick 15, 30 or 60 fps.
- **Tray icon:** the fan logo spins faster the busier your CPU is (can be turned off), and you can pick from 11 backgrounds. Optional taskbar button and desktop shortcut.
- **Fullscreen hiding is now per monitor:** a fullscreen game only hides the bar or widget on its own screen.

## v1.4.1: tray icon
- **New: tray icon.** PC Stats Bar now has an icon in the system tray, next to the clock.
  - Click it to open Settings
  - Right-click it for the same menu as the bar, so the menu is still reachable when the bar is hidden (for example by a fullscreen app)
  - Hover over it for a quick CPU / RAM / GPU summary
  - Turn it off in **Settings → General → Show tray icon**
  - Windows 11 puts new tray icons under the **^** arrow at first. Drag it onto the taskbar to keep it visible.

## v1.4.0: desktop widget
- **New: desktop widget.** A floating panel for your desktop, like LibreHardwareMonitor's gadget but more polished. Turn it on from the bar's right-click menu (**Desktop widget**) or **Settings → Desktop widget**.
  - Stats are grouped under headings (Processor, Graphics, Memory, Network, Storage, System, Battery) with your CPU and GPU model names
  - Each stat has a coloured usage bar and/or a scrolling history graph, and CPU cores get a per-thread bar chart
  - Four styles: Bars, Graphs, Bars and graphs, Minimal
  - Dark, light or match-Windows theme, with custom background colour, opacity, size, width, corner roundness, shadow and an optional title
  - Place it on the desktop behind your windows, as a normal window, or always on top
  - Drag it anywhere. It snaps to screen edges and remembers its position, and can be locked or made click-through.
  - Has its own list of stats and order (drag to rearrange, with dividers), while sharing icons, colours and warning limits with the bar
  - Graph history of 30 seconds to 5 minutes
- Stats are measured only when the bar or the widget shows them, so the widget costs nothing while it's off.

## v1.3.1
- **Run at startup no longer uses PowerShell.** The startup task is now created with Windows' built-in `schtasks` tool, so antivirus programs (such as Bitdefender) no longer flag it as suspicious. It works the same as before: it starts elevated at sign-in with no UAC prompt, runs on battery, and has no time limit. If you already had Run at startup on, you don't need to change anything.

## v1.3.0: license change
- PC Stats Bar is now free software under the **GNU General Public License v3.0** (or later). Versions up to and including v1.2.1 were released under the MIT License.
- The About tab shows the new license.

## v1.2.1
- The license and the exe's company details name Akila Sella Hennedige as the copyright holder.

## v1.2.0: About tab
- New **About** tab in Settings with the app icon, version number and copyright.
- The version shown at the bottom of the Settings sidebar includes the patch number (e.g. v1.2.0).

## v1.1.0: customisation and efficiency update

**Icon and colour picker**
- Click any stat's icon on the Arrange page to open a picker with 37 preset icons
- Choose **No icon** or a short **Text** label instead of an icon
- Give any single stat, or any divider, its own colour from 15 swatches or a custom colour

**Dividers**
- Add as many dividers as you want with **+ Add divider**, and remove them with ✕ or the Delete key. v1.0 had three fixed dividers.
- Four styles (line, dotted line, dot, blank space), plus an adjustable height
- Dividers keep a little space either side even at the tightest spacing

**Spacing and shape**
- Spacing sliders: between stats, between icon and value, edge padding, icon size, and two-line line spacing
- Corner roundness slider for the background pill
- **Reset spacing** button

**A better Arrange page**
- Rows follow the mouse when dragged, and the other rows slide out of the way
- Auto-scrolls when you drag near the top or bottom
- Keyboard support: ↑/↓ to select, Alt+↑/↓ to move, Space to switch on/off, Delete to remove a divider
- **Show switched-off stats** switch, and a **Reset order** button

**11 new stats**
- Network: total speed, and ping to an address you choose
- Memory: committed memory %
- GPU: clock speed, fan speed, VRAM usage %
- Storage: disk read speed, disk write speed, free space on any drive
- System: running processes, uptime
- Battery: laptop battery time left

**Warning limits**
- New **General → Warnings** section for CPU / RAM / GPU usage, CPU / GPU temperature, low battery, high ping and low disk space

**Lower memory use**
- Measured side by side with the same settings: memory in use went from about 100 MB to about 15 MB, the app's own memory from 31 MB to 20 MB, and CPU time was roughly halved
- The bar is only redrawn when something has changed, into one reusable image instead of a new one every second
- LibreHardwareMonitor only loads when needed and unloads when idle
- Performance counters, the battery scan and ping only run while their stats are shown
- The network adapter list, installed-font list and fonts are cached
- Unused memory is handed back to Windows after startup and after closing Settings
- Settings are saved once you stop adjusting, instead of on every slider movement

**Other**
- **Arrange stats…** shortcut in the right-click menu
- 5-second update interval option
- Version shown in the Settings window
- Settings from v1.0 carry over. Dividers that were switched on are kept, and the rest are removed.

## v1.0.0: first release
- Taskbar overlay with network, CPU, RAM, GPU, disk and battery stats
- Arrange page with drag-and-drop and ▲ / ▼ buttons, and three dividers
- One or two lines, font picker, colour picker, see-through background
- Light/dark taskbar matching, warning colours, fullscreen hiding, Task Manager on click, run at startup
