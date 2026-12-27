# Kinetik Stats guide

Every feature in detail. The short version is in the [README](../README.md).

**Kinetik Stats** is a free, open-source system monitor for the Windows 11 and Windows 10 taskbar, with a game overlay and an FPS counter. It shows live **CPU and GPU temperature, usage, clock speed and power draw**, **RAM**, **network upload and download speed**, **ping**, **disk activity**, and **Bluetooth headphone and controller battery levels**, right next to the system tray.

Kinetik Stats is one of the **Kinetik** apps, alongside Kinetik Hub, Calendar, Clock, Dock, Feeds, Focus, Notes and Weather. Up to v3.2 it was called just Kinetik. Updating moves everything to the new name by itself: the exe becomes `KinetikStats.exe`, settings move to `HKCU\Software\KinetikStats`, and run at startup, profiles, screen time, the timeline and the `Documents\Kinetik Stats` folder come along. The first time it runs as administrator it also replaces the old `Kinetik` startup task.

For gaming, its always-on-top **FPS overlay** shows the frame rate with **1% lows**, a **frame-time graph**, **render latency** and the **base frame rate before DLSS or FSR frame generation**, for DirectX, Vulkan and OpenGL games, without hooking into them. There's also a desktop widget with live graphs, notifications when your PC runs hot, and benchmark recording to CSV.

Every stat can be switched on or off, reordered, restyled and grouped with dividers. It's a small portable app with no installer.

> **About this project:** I originally made this for my own personal use and decided to share it in case anyone else finds it useful. If you run into a bug or have an idea for a feature, please [open an issue](../../../issues). I'll do my best to look into it and implement what I can.

![Kinetik Stats on the taskbar, one-line layout with dividers](../screenshots/v3.2/bar-one-line.png)

## Features

### Stats

Each one can be turned on or off. There are 44 in total.

| Category | What it shows |
|---|---|
| Network | Upload speed, download speed, total speed (upload + download), the app using the most network\*, ping to any website or IP address, Wi-Fi signal strength, VPN status, public IP address |
| CPU | Usage, per-core usage bars, clock speed (GHz), temperature\*, package power\* |
| Memory | RAM usage %, RAM used / total (GB), committed memory % (includes the page file), RAM temperature\* |
| GPU (NVIDIA, AMD, Intel) | Usage, temperature, hot spot temperature, memory temperature, clock speed (MHz), fan speed (% or RPM), VRAM used / total (GB), VRAM usage %, power draw. If you have more than one GPU, you can choose which one to show |
| Gaming\* | FPS of the game or app in front (DirectX, OpenGL and Vulkan), base FPS before DLSS / FSR frame generation, 1% and 0.1% lows, frame time with a graph, render latency |
| Storage | Disk activity %, read speed, write speed, free space on any drive, drive temperature\* |
| System | Running processes, uptime, time, date |
| Batteries | Laptop battery % (with a + while charging), laptop battery time left, and Bluetooth headphones, mice, keyboards and controllers (each with an icon for its device type) |

\* These need the app to run as administrator ([see below](#cpu-temperature)). CPU power also works without admin on most PCs. Base FPS and render latency come from NVIDIA Reflex, which every DLSS frame generation game has. The FPS readings also work without admin for accounts in Windows' **Performance Log Users** group.

### Customisation

The same bar can look very different. Here it is in the compact two-line layout:

![Two-line layout](../screenshots/v5.0/bar-two-line.png)

And with text labels instead of icons and dot-style dividers:

![Text labels and dot dividers](../screenshots/v3.2/bar-text-labels.png)


- **Arrange page:** drag rows to set the left-to-right order. Rows follow the mouse, the others slide out of the way, and the page scrolls by itself when you drag near the edge. You can also use the ▲ / ▼ buttons, or select a row and press **Alt+↑ / Alt+↓**.
- **Icon picker:** click any stat's icon to choose one of 37 preset icons, **No icon**, or a short **Text label** such as `CPU`, `GPU` or `RAM`.
- **Per-stat colours:** in the same picker, give any stat or divider its own colour from 15 swatches or any custom colour.
- **Dividers:** add as many as you like to split stats into groups. Choose from four styles (line, dotted line, dot or blank space) and adjust their height.
- **Spacing:** sliders for the gap between stats, the gap between icon and value, edge padding, icon size, and line spacing in the two-line layout.
- **Layout:** one line, or a compact two-line layout that stacks stats in pairs.
- **Text:** any installed font and size. Monospace fonts keep numbers from jumping around.
- **Colours:** set colours for each group of icons, the value text, secondary text, the warning colour and the background. Or let the text match your light or dark taskbar automatically.
- **Background:** a rounded, see-through "pill" behind the stats, with adjustable colour, opacity and corner roundness.
- **Warning limits:** choose when values turn to the warning colour (CPU / RAM / GPU usage, CPU / GPU temperature, low battery, high ping, low disk space).
- **Live preview** at the top of the Settings window shows every change as you make it.

## Desktop widget

<img src="../screenshots/v3.2/widget.png" alt="The desktop widget in the Mono theme" align="right" width="300">

Alongside the taskbar bar, Kinetik Stats can show a floating panel on your desktop, similar to LibreHardwareMonitor's gadget but more polished. Turn it on from the bar's right-click menu (**Desktop widget**) or in **Settings → Desktop widget**.

- **Grouped and labelled:** stats sit under headings (Processor, Graphics, Memory, Network, Storage, System, Battery), with your CPU and GPU model names next to them
- **Bars and graphs:** each stat can have a coloured usage bar and a scrolling history graph. CPU cores get a per-thread bar chart.
- **Four styles:** Bars, Graphs, Bars and graphs, or Minimal
- **Your look:** dark, light or match-Windows theme, any background colour and opacity, size, width, corner roundness, shadow and an optional title
- **Placement:** on the desktop behind your windows, as a normal window, or always on top
- **Moving it:** drag it anywhere. It snaps to screen edges and remembers its position. Lock it in place, or make it click-through so clicks pass to whatever is underneath.
- **Its own contents:** choose which stats to show and drag them into any order, with optional dividers. Icons, colours and warning limits are shared with the bar.
- **Graph history:** 30 seconds, 1, 2 or 5 minutes
- **Right-click the widget** for Widget settings, Lock position and Hide widget

The widget costs nothing while it's switched off. Stats are only measured when the bar or the widget shows them.

<br clear="right">

Everything about the widget is set on the **Desktop widget** page in Settings:

<img src="../screenshots/settings/widget.png" alt="The Desktop widget page in Settings" width="480">

### Quality of life

- Matches a light or dark taskbar automatically
- Hides itself in fullscreen games, videos and presentations
- Left-click opens Task Manager
- Tray icon: click it for Settings, right-click it for the menu (even while the bar is hidden), hover for a CPU / RAM / GPU summary
- **Hover graphs:** hover over any stat on the bar for its last minute as a graph, its minimum, average and maximum, and the processes using the most CPU, memory, GPU, disk or network
- **Every monitor:** optionally put the bar on each monitor's taskbar
- **Profiles:** save setups such as Gaming and Work and switch between them from the right-click menu, or back up every setting to a file
- **Updates:** Kinetik Stats looks for a newer version when it starts and then every 1, 6, 12 or 24 hours, and tells you with a notification and a row on the Settings home page. **Settings → General → About** has the release notes, **Skip this version** and the interval. **Install and restart** downloads it with a progress bar, checks it against the checksum in the release notes, replaces the copy you are running (portable copies in their own folder) and restarts
- Optional run at startup. When it's running as admin, it's set up as an elevated scheduled task that runs a protected copy in `C:\Program Files\KinetikStats`, so there's no UAC prompt at login.
- Update interval from 0.5 to 5 seconds
- Shift the bar left if it overlaps other taskbar icons
- **About** tab with the version number, a **Check for updates** button and the copyright

### Light on resources

- About 15 MB of memory in use. v1.0 used about 100 MB.
- Only redraws when something on the bar has actually changed
- Sensors, performance counters, the Bluetooth battery scan and ping only run while their stats are switched on. The LibreHardwareMonitor sensor library only loads when a stat needs it, and unloads after a minute when nothing does.
- Hands unused memory back to Windows after startup, after closing Settings or the dashboard, and after the game overlay or desktop widget goes away

## Game overlay

A slim strip that stays on top of your game so you can watch your stats while you play.

![The game overlay with text labels](../screenshots/v3.2/overlay-text.png)

The same overlay with icons instead of text labels:

![The game overlay with icons](../screenshots/v3.2/overlay-icons.png)

Turn it on from the bar's right-click menu (**Game overlay**), in **Settings → Game overlay**, or with **Ctrl+Shift+F10**, which also works from inside a game.

- **FPS counter:** shows the frame rate of whichever app is in front. It counts the frames Windows' graphics system reports, the same way PresentMon does, so it works with DirectX 9–12, OpenGL and Vulkan games without hooking into them. It needs Kinetik Stats to run as administrator, or your account to be in Windows' **Performance Log Users** group.
- **Its own contents:** choose which stats to show and drag them into any order, with optional dividers. The FPS counter can also go on the bar or the widget.
- **Your look:** text labels (`CPU`, `GPU`, `FPS`…) or icons, size, and background opacity. Text has a soft shadow so it stays readable over bright scenes.
- **Moving it:** drag it anywhere. It snaps to the screen's edges and top centre. **Lock position** makes it click-through, so your clicks go to the game. Unlock it from the bar's right-click menu.
- **Works in:** borderless and windowed games. Exclusive fullscreen owns the whole display, so no overlay can draw over it. Switch the game to borderless (often called "fullscreen windowed") to see it.
- **Frame generation aware:** **FPS** counts what reaches your screen, and **Base FPS** the frames the game renders itself, so you can see what DLSS or FSR frame generation adds. Base FPS and **render latency** work in games with NVIDIA Reflex.
- **Stutter you can see:** **1% and 0.1% lows** over the last 10 seconds, and a **frame-time graph** of the last 3 seconds where spikes are stutters.
- **Shows itself in games:** with **Show automatically in games** on, it appears only while a fullscreen or borderless game is in front and hides when you leave (this replaces the always-on **Show game overlay** switch). For a game that runs in a window, add it under **Your games** on the Overlay page (pick it from the running apps, or type its process name): it then counts as a game at any window size, without admin rights. With **Keep inside the game window** on (the default), the overlay sits inside a windowed game, keeps the same corner or centre, shrinks with the window (wrapping onto more rows when it gets small), follows it as it moves and hides as soon as you switch away. Ctrl+Shift+F10 then hides or shows it for that game. With several monitors it **moves to the game's monitor**, and it **closes with the game**. If it appears for something that isn't a game (a video player, say), right-click the overlay and choose **Never show in …**; manage that list under **Apps the overlay ignores** on the Overlay page.
- **Session summaries:** when a game closes, a notification shows how long you played, the average FPS, the 1% low and the peak GPU temperature. Each session is saved to `Documents\Kinetik Stats\Sessions.csv`.
- **Benchmarks:** **Ctrl+Shift+F11** records every stat, each update, to a CSV file in `Documents\Kinetik Stats\Benchmarks`, for comparing settings or drivers, and every single frame time to a second file ending in `frames.csv`.
- **Benchmark report:** **Settings → Game overlay → Benchmarks → Open report** shows a recording's average, 1% and 0.1% lows, whether the graphics card or the processor limited it, a frame-rate graph, a frame-time histogram and temperatures. **Compare with…** puts two recordings side by side. The verdict is a guide: GPU busy is an estimate, and a frame limiter inside the game can look like a processor limit. It also finds **stutters** (frames taking at least twice as long as those around them), marks them on the graph and lists the worst with what else was happening, such as a busy processor, a falling clock or a jump in RAM. These are hints, not proof of the cause. A **throttling** check lists stretches where the frame rate fell while a chip was very hot or slowed at its highest power. **Game history** graphs each game's average and 1% low from session to session, with graphics driver changes from the Timeline marked.

- **Position and layout:** pick one of six preset spots (top or bottom; left, centre or right), which also work inside a windowed game, or drag the overlay anywhere. **Layout** is a one-line **Strip**, a **Grouped** panel (FPS in large figures, then CPU, GPU and RAM with their usage and temperature), or a **List** panel with one named stat per line. Panels use text names, hide readings with no value yet, and keep a background of at least 85%. **Analysis** lays graphs over the game: a large frame rate along the top (**FPS figure**: left, centre or right), a 10-second frame-rate graph along the bottom and a 3-second frame-time box, with an optional **CPU and GPU box** top left. A **GPU busy line (estimate)** switch adds how long the graphics card works on each frame; it can read high, so treat it as a guide. A **CPU busy line** switch adds the CPU's time between frames (dashed) and how long it waited to hand each one over, for DirectX games. It is always click-through (change it from Settings or the taskbar bar), ignores the position presets and needs admin.

Everything about the overlay is set on the **Game overlay** page in Settings:

<img src="../screenshots/settings/overlay.png" alt="The Game overlay page in Settings" width="480">

## Dashboard

A full-screen view of everything Kinetik Stats measures, as a window or a web page. Both are off by default, and the extra readings are only measured while the window is open or a browser is showing the page.

- **Dashboard window:** cards for CPU, GPU, memory, network, disk, temperatures, power, game FPS, CPU cores and system, each with the current reading, average, peak and a graph of the last 1–10 minutes. Open it from the right-click menu, **Ctrl+Shift+F9** or `KinetikStats.exe --dashboard`. The grid fits the window and scales its text, gauges and graphs to match.
- **Web dashboard:** a phone-first page for watching your stats while you game, in a browser on this PC or, if you allow it, other devices on your network. It shows every stat as a tile, in pages you build on the device itself (Game, Network and All to start): tap the pencil to add, remove and reorder tiles, set columns per page, rename or add pages, and swipe between them. Settings has the theme, graph span, text size, row height, graphs on/off, keep screen on (needs HTTPS in most browsers) and full screen. Layout is saved per device, so the Layout editor only affects the window. Every request needs the secret key in the link shown in Settings, and **New link** replaces it. Profiles and backups leave the key out.
- **Layout editor:** **Settings → Dashboard → Cards** reorders cards and their stats and switches them on or off. All 44 stats are available.
- **Themes:** Modern, plus Terminal, Amber terminal and Yellow terminal looks.

<img src="../screenshots/v5.0/web-dashboard.png" alt="The web dashboard on a phone, in the Yellow terminal theme" width="300">

## Now playing

Shows what's playing in Spotify, browsers and media players, with its cover art, read from Windows' media controls. By default it sits on its own in the taskbar's left corner, and it can also join the bar, the widget and the game overlay.

- Click to play or pause, middle-click for the next track, and scroll to change track
- Hover for a card with the cover, artist, album, progress and playback buttons
- Long titles scroll instead of being cut short

## Screen time

How long you used each app, day by day, and what each one asked of your PC. Open it from **Settings → This PC → Screen time**.

- **Today, yesterday, the last 7 or 30 days, or any earlier day:** total screen time, first and last use, the most used app, the busiest hour (or day), unlocks and how many apps you used
- **Hour by hour** for a day, or **day by day** for a range, as a bar chart. Hover a bar for its time.
- **Apps:** each app with its icon and how long it was in front, plus the processor time, average memory and disk reads and writes it used, in front or in the background. Sort by any of them.
- **How it counts:** Kinetik Stats notes the app in front every 5 seconds. After 5 minutes without keyboard or mouse input it stops counting, unless a video or game fills the screen, and it doesn't count while the PC is locked. Processor, memory and disk use are added up for every app once a minute.
- **What's kept:** app names and their exe paths only, never window titles or what's on screen. One small file a day in `%LocalAppData%\KinetikStats\ScreenTime`, deleted after 400 days. Switch it off or clear it on the same page.

## Timeline and Crashes

Two tabs under **Settings → This PC** that help answer "what changed?" and "why did that crash?". Everything stays on your PC.

- **Timeline:** what was installed, updated, removed or switched on, day by day: apps, Windows updates, graphics, audio and network drivers, apps that start with Windows, BIOS, memory, drives, the power plan, Game Mode, hardware-accelerated GPU scheduling and Memory integrity. A **This PC now** card sums up the current Windows version, graphics driver, BIOS, memory and power plan, with when each last changed. Filter by kind or search.
  - Windows updates and Windows Installer apps come from Windows' own logs, with their exact time. Everything else is noticed by comparing a small snapshot of the PC (in `%LocalAppData%\KinetikStats\Timeline.json`) when Kinetik Stats starts and every 3 hours, so its time is approximate (shown with a `~`). Turn it off with **Notice changes** on the same page.
- **Crashes:** app crashes, apps that stopped responding, graphics driver resets, blue screens, sudden shutdowns and hardware (WHEA) errors from the last 60 days, read from Windows' event logs. Click one for what it means in plain words, what to try, and what changed on the PC in the 3 days before. A crash inside a graphics driver or an overlay (Steam, Discord, RivaTuner, OBS) says so. Neither page needs admin rights.

## Themes

**Settings → Theme** sets how Kinetik Stats' own windows, menus and hover cards look: **Match Windows**, Graphite, OLED black, Midnight, Nord, Mocha, Forest, Light or Paper, with a Sky, Violet, Mint, Amber, Rose or Coral accent, or your Windows accent colour. The title bar follows the theme too.

The theme is shared by every Kinetik app (the Hub, Calendar, Clock, Dock, Feeds, Focus, Notes and Weather), so picking it once changes them all. Each app's right-click menu also has **App theme**.

<img src="../screenshots/settings/theme.png" alt="The Theme page in Settings" width="480">

Widgets keep their own themes, which now include **OLED black** and **Mocha**, plus **Match app theme**, which follows the app theme and accent colour.

## Notifications

Kinetik Stats can tell you when something needs attention, using Windows' own notifications (so Focus assist and Do not disturb apply). Pick them in **Settings → Alerts → Notifications**:

- the CPU or GPU staying above its warning temperature for 30 seconds
- a Bluetooth device's battery, or the laptop's, dropping below its warning level
- the free-space drive running low
- ping staying high or timing out (off by default)

## Settings guide

Settings opens on **Home**: a search box, a card with an on/off switch for each feature (Taskbar stats, Game overlay, Desktop widget, Dashboard), then Alerts, This PC, Theme and General. The back arrow, **Esc** or **Alt+Left** returns Home. **Ctrl+F** searches every option by name and description, and a result can be changed right there.

| Page | Tabs and what's on them |
|---|---|
| **Taskbar stats** | **Stats:** each stat on or off, ping address, GPU, free-space drive, device names, Now playing. **Arrange:** order, icons, colours and dividers. **Appearance:** font, rows, spacing, dividers, hover graphs, animation and the background pill. **Colours:** text, warning, icon and pill colours. **Behaviour:** shift left, left-click opens Task Manager, hide in fullscreen, all taskbars. |
| **Game overlay** | **Setup:** always on or automatic in games, follow the game's monitor and window, close with the game, hotkey, lock, position and layout. **Games:** your games and ignored apps. **Look:** labels, size, opacity. **Contents:** its own stats and order. **Benchmarks:** session summary and log, benchmark hotkey and report. |
| **Desktop widget** | **Setup:** placement, lock, click-through, snapping, position. **Look:** style, theme, colours, font, size, width, shadow, animation, title, headings, graph history. **Contents:** its own stats and order. |
| **Dashboard** | **Window:** hotkey, open, graph length, theme. **Cards:** the cards and the stats in each. **Web:** the web dashboard, network access, port and link. |
| **Alerts** | **Limits:** when values turn to the warning colour. **Notifications:** hot CPU or GPU, low batteries, full drive, high ping. |
| **This PC** | **Screen time**, **Timeline** and **Crashes**. |
| **Theme** | The theme and accent colour of every Kinetik app's windows and menus. |
| **General** | **Startup:** run at startup, administrator and PawnIO, update interval, portable mode, restore defaults. **Tray and icon:** tray icon, taskbar button, desktop shortcut, icon design and background. **Profiles:** profiles and backups. **About:** version, updates, release notes, skip and check interval, and a link to PkgMngr. |

### Screenshots

<table>
<tr><td width="50%" valign="top"><img src="../screenshots/settings/home.png" alt="Home page"><br><sub><b>Home</b></sub></td><td width="50%" valign="top"><img src="../screenshots/settings/search.png" alt="Search page"><br><sub><b>Search</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="../screenshots/settings/stats.png" alt="Stats page"><br><sub><b>Stats</b></sub></td><td width="50%" valign="top"><img src="../screenshots/settings/arrange.png" alt="Arrange page"><br><sub><b>Arrange</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="../screenshots/settings/appearance.png" alt="Appearance page"><br><sub><b>Appearance</b></sub></td><td width="50%" valign="top"><img src="../screenshots/settings/colours.png" alt="Colours page"><br><sub><b>Colours</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="../screenshots/settings/overlay.png" alt="Game overlay page"><br><sub><b>Game overlay</b></sub></td><td width="50%" valign="top"><img src="../screenshots/settings/widget.png" alt="Desktop widget page"><br><sub><b>Desktop widget</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="../screenshots/settings/dashboard.png" alt="Dashboard cards page"><br><sub><b>Dashboard cards</b></sub></td><td width="50%" valign="top"><img src="../screenshots/settings/alerts.png" alt="Alerts page"><br><sub><b>Alerts</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="../screenshots/settings/tray.png" alt="Tray and icon page"><br><sub><b>Tray and icon</b></sub></td><td width="50%" valign="top"><img src="../screenshots/settings/about.png" alt="About page"><br><sub><b>About</b></sub></td></tr>
</table>

## Tips and shortcuts

- **Tray icon:** click for Settings, right-click for the same menu as the bar. If it's hidden under the **^** arrow, drag it onto the taskbar.
- **Right-click menu:** Settings…, Arrange stats…, Desktop widget, Unlock desktop widget (when it's locked), Game overlay, Unlock game overlay (when it's locked), Record benchmark, Profiles, Refresh batteries now, Restart as administrator, Exit
- **Widget:** drag to move it, and right-click it for Widget settings, Lock position and Hide widget. If it's locked and click-through, unlock it from the bar's right-click menu.
- **Game overlay:** **Ctrl+Shift+F10** shows or hides it, even in a game. Right-click it (while unlocked) for Overlay settings, Lock position and Hide overlay.
- **Benchmarks:** **Ctrl+Shift+F11** starts and stops recording, even in a game
- **Arrange page keys:** ↑ / ↓ select a row, **Alt+↑ / Alt+↓** (or Ctrl) move it, **Space** switches it on or off, **Delete** removes a divider
- **Sliders:** click one first, then use the mouse wheel or ← / → keys for fine adjustments
- **Text labels instead of icons:** open the icon picker and choose **Text** for a compact, icon-free look
- **Grouping:** add dividers, then pick a divider style on the Appearance page. **Blank space** gives gaps without lines.
- **Command line:** `KinetikStats.exe --settings Arrange` opens Settings on a specific page: a section (Taskbar, Overlay, Widget, Dashboard, Alerts, "This PC", Theme, General), a tab (Stats, Arrange, "Screen time", About and so on) or both, as in Overlay/Games

## CPU temperature

Windows doesn't provide CPU temperatures to normal apps, so Kinetik Stats reads them through [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor)'s library, which is built into the exe. This requires:

- **Administrator rights:** right-click the bar and choose **Restart as administrator**. To have it start elevated automatically, turn on **Run at startup** while it's running as admin.
- **The PawnIO driver:** if it's missing and Kinetik Stats is running as administrator, **Settings → General → Startup** has an **Install PawnIO** button. After you confirm, it downloads the [official installer](https://github.com/namazso/PawnIO.Setup/releases/latest), checks it is signed by PawnIO's author, runs it and offers to restart Kinetik Stats. You can also get it from [pawnio.eu](https://pawnio.eu), and it comes with the LibreHardwareMonitor app.

Without these, Kinetik Stats falls back to what Windows provides itself:

- **CPU power** comes from Windows' built-in power meter, which works without admin rights or a driver on most PCs.
- **CPU temperature** comes from the ACPI thermal zone on PCs that report a believable one, which most laptops do. It's approximate, and the bar's tooltip says so. Desktops usually report a fixed dummy value, which is ignored.

Hover over the bar to see what's missing if the temperature shows `--°C`.

The **FPS counter**, its lows, frame times and latency, game detection, the top network app, and drive and RAM temperatures also need administrator rights (the FPS counter and what is built on it also work for members of the **Performance Log Users** group). The gaming stats come from Windows' graphics event tracing, the same data PresentMon uses.

While Base FPS or render latency is shown, games with NVIDIA Reflex measure their own latency a few times a second, as they do with NVIDIA FrameView.

## Portable mode

Create an empty file named `portable.txt` next to `KinetikStats.exe` (or use **Settings → General → Startup → Portable mode**) and restart. Settings, timeline, screen time, profiles and game sessions are then kept in a `KinetikStats-data` folder beside the exe, and nothing is written to the registry, your profile or Documents. Delete `portable.txt` to go back. Releases also include `KinetikStats-portable.zip`, which already contains `portable.txt`. The optional run-at-startup entry still lives in the registry, and the shared diagnostics and recovery folders stay in `%LOCALAPPDATA%\Kinetik`. Updating a portable copy replaces the exe in its own folder; `portable.txt` and `KinetikStats-data` are left alone.

## Known limitations

- Some stats aren't available on every GPU. Integrated graphics often don't report temperature, power, clock or fan speed.
- GPU fan speed shows 0% when the card's fans have stopped at idle, which many cards do.
- Batteries of devices on proprietary USB dongles (Razer HyperSpeed, Logitech Lightspeed, SteelSeries, etc.) are only visible to their vendor apps, so they aren't shown. The same devices connected over Bluetooth do work.
- The widget's "On the desktop" placement keeps it behind your windows, but Windows' Show desktop (Win+D) may hide it. If it does, choose **Always on top** instead.
- The game overlay can't appear over games in exclusive fullscreen. Use borderless or windowed mode.
- The FPS counter measures the app in front, so it shows `--` on the desktop or in apps that aren't drawing new frames. Browsers draw in a separate process, so they show `--` too.
- Base FPS and render latency need a game with NVIDIA Reflex. Other games show `--` for them.
- Showing the overlay automatically, session summaries and moving to the game's monitor recognise games that fill their screen (fullscreen or borderless). Windowed games need adding under **Your games** on the Overlay page.
- The public IP stat asks api.ipify.org for your address every 5 minutes while it's shown. It's off unless you switch it on.
- Ping uses ICMP, which some networks and servers block. If it always shows the warning colour, try another address such as `8.8.8.8`.
