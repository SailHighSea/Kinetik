# UI design: Settings

## Layout
- One column, 580 px at 100% scaling, centred in the window. Left and right margins are equal; a scroll bar sits inside the right margin and doesn't shift the column. Everything scales with DPI (`Theme.S`).
- **Home:** app name and version, the search box, a notice row when something needs doing (admin rights, an update), four feature cards in two columns, then rows that open the other sections.
- **A section page:** back arrow, title, the feature's on/off switch (the four features only), tabs, then the options. Taskbar stats also shows a preview of the bar.
- The list of sections and tabs is `SettingsMap.Sections` (`SettingsMap.cs`). Add a page there, not in the window.

## Components
- Page header: drawn by `SettingsForm` for every page. Pages don't write their own titles.
- `Row`: an option (icon, name, description, control). Rows that follow one another join into one card. Search finds `Row`s, so make every option one.
- `FeatureCard` and `NavRow`: Home only. `TabStrip`, `BackButton`: section pages.

## Updates (General → About)
- Order: version, then (only with a newer version) the install row with the one accent button, What's new and Skip this version; then the check button with its status line, the automatic switch, the interval and test versions.
- While installing, one row with `UpdateProgress` (text and bar) replaces the offer and the check button.
- A failed install stays on the page as "Update failed" with Retry.

## Icons
- Two stat icon sets: the drawn icons (`Icons`, default) and the optional Pixel set (`PixelArt.cs`): 12×12, 8 frames, frame 0 is the resting picture. Every icon preset needs pixel art; the test run fails otherwise.
- Pixel squares are drawn without smoothing. The terminal tints (green, amber) replace the stat colour but never the warning colour.
- Settings row icons and dashboard cards always use the drawn icons.

## Colour and input
- Colours come from `Theme` (the suite's theme and accent). Never hard-code one.
- Targets are at least 44 px: cards, rows, tabs, back arrow, search box and search result links.
- Keyboard: Tab reaches cards, rows, tabs and back; Enter or Space opens; left and right move along tabs; Ctrl+F searches; Esc clears the search, then goes Home; Alt+Left goes Home.
