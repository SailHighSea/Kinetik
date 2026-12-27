<div align="center">

<img src="icon.png" width="96" alt="Kinetik Stats logo" />

# Kinetik Stats

### See your FPS and temperatures while you play.

A free, open-source game overlay and FPS counter for Windows 11 and 10, with a taskbar system monitor built in.

[![Release](https://img.shields.io/github/v/release/SailHighSea/Kinetik?include_prereleases&style=flat-square&color=007aff&label=release)](https://github.com/SailHighSea/Kinetik/releases)
[![Build](https://img.shields.io/github/actions/workflow/status/SailHighSea/Kinetik/release.yml?style=flat-square&label=build)](https://github.com/SailHighSea/Kinetik/actions/workflows/release.yml)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%C2%B7%2011-555?style=flat-square)](#install)
[![Built with C# and .NET 8](https://img.shields.io/badge/built_with-C%23_%2B_.NET_8-512bd4?style=flat-square&logo=dotnet&logoColor=white)](docs/DEVELOPMENT.md)
[![GPL v3 license](https://img.shields.io/badge/license-GPL_v3-f4c430?style=flat-square)](LICENSE)

<br />

<img src="screenshots/v3.2/overlay-text.png" width="900" alt="The game overlay with text labels: FPS, CPU, GPU, RAM and network readings" />
<br />
<br />
<img src="screenshots/v3.2/overlay-icons.png" width="900" alt="The game overlay with icons" />

<br />
<br />

<a href="https://sailhighsea.github.io/PkgMngr/add/?repo=SailHighSea/Kinetik"><img src="https://img.shields.io/badge/Add%20to-PkgMngr-blue" alt="Add to PkgMngr" height="32" /></a>
<a href="https://github.com/SailHighSea/Kinetik/releases"><img src="https://img.shields.io/badge/Download-Kinetik%20Stats-blue" alt="Download Kinetik Stats" height="32" /></a>

[Overlay](#game-overlay) · [Install](#install) · [Also included](#also-included) · [Guide](docs/GUIDE.md) · [Changelog](CHANGELOG.md)

</div>

---

## Game overlay

A slim strip or panel that stays on top of your game. Turn it on with **Ctrl+Shift+F10**, even from inside a game, or in **Settings → Game overlay**.

| | |
|---|---|
| **FPS that means something** | Frame rate, **1% and 0.1% lows**, a **frame-time graph**, render latency and the **base FPS** before DLSS or FSR frame generation |
| **No hooking** | Reads Windows' own frame events, as PresentMon does. Works with DirectX, OpenGL and Vulkan |
| **Appears by itself** | Shows in games, follows the game's monitor or window, and closes with the game |
| **Your layout** | Strip, Grouped, List or a full **Analysis** view, six preset positions, your choice of stats, labels or icons |
| **After you play** | A session summary, **Ctrl+Shift+F11** benchmark recording, and a report that finds stutters and throttling and compares two runs |

**Before you start**

- FPS needs Kinetik Stats to run as administrator, or your account to be in Windows' **Performance Log Users** group.
- Use borderless or windowed mode. No overlay can draw over exclusive fullscreen.
- Base FPS and render latency need a game with NVIDIA Reflex.

<img src="screenshots/settings/overlay.png" alt="The Game overlay page in Settings" width="420">

## Install

1. Download `KinetikStats.zip` from [Releases](../../releases) and extract it anywhere. `KinetikStats-portable.zip` keeps its settings beside the exe.
2. Run `KinetikStats.exe`, then right-click the bar on your taskbar and choose **Settings…**

Needs Windows 10 or 11 (64-bit) and the [.NET 8 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0). The exe isn't code-signed, so SmartScreen may warn you: **More info → Run anyway**.

**CPU temperature** also needs administrator rights and the PawnIO driver, which **Settings → General → Startup** can install.

**Add to PkgMngr** opens [PkgMngr](https://github.com/SailHighSea/PkgMngr), if you have it, and searches for Kinetik Stats. Nothing is installed until you choose it.

## Also included

- **Taskbar stats:** CPU, GPU, RAM, network, ping, disk and Bluetooth battery levels next to the tray
- **Desktop widget** and a **dashboard**, as a window or a web page for your phone
- **Screen time**, a **timeline** of changes to your PC, and crash reports in plain words
- Themes, profiles, alerts and built-in updates

The [guide](docs/GUIDE.md) covers each of these, every setting and the known limitations.

## Feedback and license

[Open an issue](../../issues) with your Windows version, CPU and GPU. Building from source is in [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md).

Copyright © 2026 Akila Sella Hennedige. Modified by SailHighSea, 2026.

Released under the [GNU General Public License v3.0](LICENSE) (GPL-3.0-or-later). You're free to use, study, modify and share it, including commercially, as long as anything you distribute that's based on it is also released under the GPL with its source code available.

Versions up to and including v1.2.1 were released under the MIT License.

Third-party components bundled in the release exe keep their own licenses. [LibreHardwareMonitorLib](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) is licensed under MPL-2.0, and HidSharp under Apache-2.0.
