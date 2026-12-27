// How the Settings window is laid out: the sections reached from Home, the tabs in each, search matching and the
// one-line summaries on Home's cards. No UI types, so the tests run it headless. Kept to C# 5: the tests compile it
// with the Framework compiler. GPL-3.0-or-later.
using System;
using System.Collections.Generic;

namespace KinetikSuite
{
    public sealed class SettingsSection
    {
        public readonly string Key, Title;
        public readonly string[] Tabs;
        public SettingsSection(string key, string title, params string[] tabs) { Key = key; Title = title; Tabs = tabs; }
    }

    public struct SettingsRoute
    {
        public readonly string Section, Tab;
        public SettingsRoute(string section, string tab) { Section = section; Tab = tab; }
        public override string ToString() { return Tab == "" ? Section : Section + "/" + Tab; }
    }

    public static class SettingsMap
    {
        public const string Home = "Home", Taskbar = "Taskbar", Overlay = "Overlay", Widget = "Widget",
            Dashboard = "Dashboard", Alerts = "Alerts", ThisPc = "This PC", Theme = "Theme", General = "General";

        public static readonly SettingsSection[] Sections =
        {
            new SettingsSection(Taskbar, "Taskbar stats", "Stats", "Arrange", "Appearance", "Colours", "Behaviour"),
            new SettingsSection(Overlay, "Game overlay", "Setup", "Games", "Look", "Contents", "Benchmarks"),
            new SettingsSection(Widget, "Desktop widget", "Setup", "Look", "Contents"),
            new SettingsSection(Dashboard, "Dashboard", "Window", "Cards", "Web"),
            new SettingsSection(Alerts, "Alerts", "Limits", "Notifications"),
            new SettingsSection(ThisPc, "This PC", "Screen time", "Timeline", "Crashes"),
            new SettingsSection(Theme, "Theme", "Theme"),
            new SettingsSection(General, "General", "Startup", "Tray and icon", "Profiles", "About"),
        };

        public static SettingsSection Section(string key)
        {
            foreach (var s in Sections) if (s.Key == key) return s;
            throw new ArgumentException("No settings section " + key);
        }

        // Where a name leads. Accepts "Section/Tab", a section's name, or a tab's name on its own, which covers the
        // page names used before Home existed (--settings Arrange, right-click menus). Anything else is Home.
        public static SettingsRoute Resolve(string name)
        {
            var home = new SettingsRoute(Home, "");
            if (string.IsNullOrEmpty(name)) return home;
            var parts = name.Split(new[] { '/' }, 2);
            foreach (var s in Sections)
                if (Same(s.Key, parts[0]))
                {
                    if (parts.Length == 2)
                        foreach (var t in s.Tabs) if (Same(t, parts[1])) return new SettingsRoute(s.Key, t);
                    return new SettingsRoute(s.Key, s.Tabs[0]);
                }
            foreach (var s in Sections)
                foreach (var t in s.Tabs) if (Same(t, name)) return new SettingsRoute(s.Key, t);
            return home;
        }

        static bool Same(string a, string b) { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }

        static readonly char[] Breaks = " \t\r\n.,;:!?()[]{}<>/\\\"'+&|=…–—-".ToCharArray();

        // Every word typed starts a word of the text: "ping" finds "Ping address" but not "Snapping", "temp" finds
        // "temperature". An empty query finds nothing.
        public static bool Matches(string query, params string[] texts)
        {
            var wanted = (query ?? "").Split(Breaks, StringSplitOptions.RemoveEmptyEntries);
            if (wanted.Length == 0) return false;
            var words = new List<string>();
            foreach (var t in texts)
                if (t != null) words.AddRange(t.Split(Breaks, StringSplitOptions.RemoveEmptyEntries));
            foreach (var w in wanted)
                if (!words.Exists(x => x.StartsWith(w, StringComparison.CurrentCultureIgnoreCase))) return false;
            return true;
        }

        // ---- Home's card summaries
        public static string TaskbarSummary(bool on, int stats, bool twoLines)
        {
            if (!on) return "Off";
            return stats + (stats == 1 ? " stat, " : " stats, ") + (twoLines ? "two lines" : "one line");
        }

        static readonly string[] Spots = { "top left", "top centre", "top right", "bottom left", "bottom centre", "bottom right" };

        public static string OverlaySummary(bool always, bool auto, int anchor)
        {
            if (!always && !auto) return "Off";
            var spot = anchor >= 0 && anchor < Spots.Length ? Spots[anchor] : "where you dragged it";
            return (auto ? "Automatic in games, " : "Always on, ") + spot;
        }

        public static string WidgetSummary(bool on, int layer)
        {
            if (!on) return "Off";
            return layer == 2 ? "Always on top" : layer == 1 ? "In a normal window" : "On the desktop";
        }

        public static string DashboardSummary(bool window, bool web)
        {
            return "Window " + (window ? "on" : "off") + ", web " + (web ? "on" : "off");
        }
    }
}
