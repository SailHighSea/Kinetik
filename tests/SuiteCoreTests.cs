// Runs on Windows Framework 4.8 and on the Mac .NET SDK. GPL-3.0-or-later.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using KinetikSuite;

partial class SuiteCoreTests
{
    static int passed;
    static void Check(bool condition, string name)
    { if (!condition) throw new Exception("FAIL: " + name); passed++; Console.WriteLine("PASS: " + name); }
    static void Reject(Action work, string name)
    { bool failed = false; try { work(); } catch { failed = true; } Check(failed, name); }
    static partial void SourceCases(string root);
    static string Route(string name) { return SettingsMap.Resolve(name).ToString(); }
    static void SettingsCases()
    {
        // Every page name used before Home existed still opens its page.
        var old = new[] { "Stats", "Arrange", "Appearance", "Colours", "Widget", "Overlay", "Dashboard", "Screen time", "Timeline", "Crashes", "Theme", "General", "About" };
        var now = new[] { "Taskbar/Stats", "Taskbar/Arrange", "Taskbar/Appearance", "Taskbar/Colours", "Widget/Setup", "Overlay/Setup", "Dashboard/Window", "This PC/Screen time", "This PC/Timeline", "This PC/Crashes", "Theme/Theme", "General/Startup", "General/About" };
        Check(old.Select(Route).SequenceEqual(now), "settings: old page names still open their pages");
        Check(Route("overlay/games") == "Overlay/Games" && Route("This PC") == "This PC/Screen time", "settings: section and section/tab names resolve");
        Check(Route(null) == "Home" && Route("") == "Home" && Route("nonsense") == "Home" && Route("Overlay/nonsense") == "Overlay/Setup", "settings: unknown names fall back safely");
        Check(SettingsMap.Sections.All(s => s.Tabs.All(t => Route(s.Key + "/" + t) == s.Key + "/" + t)), "settings: every tab can be reached by its own route");
        Check(SettingsMap.Matches("ping", "Ping address") && SettingsMap.Matches("PING", "High ping") && !SettingsMap.Matches("ping", "Snapping to edges"), "settings search: matches the start of words only");
        Check(SettingsMap.Matches("temp cpu", "CPU temperature", "Needs admin") && SettingsMap.Matches("admin", "CPU temperature", "Needs admin") && !SettingsMap.Matches("cpu fan", "CPU temperature"), "settings search: every word must be found, in name or description");
        Check(!SettingsMap.Matches("", "Ping") && !SettingsMap.Matches("  (.) ", "Ping") && !SettingsMap.Matches(null, "Ping") && !SettingsMap.Matches("ping", new string[] { null }), "settings search: empty or odd input finds nothing");
        Check(SettingsMap.TaskbarSummary(true, 6, true) == "6 stats, two lines" && SettingsMap.TaskbarSummary(true, 1, false) == "1 stat, one line" && SettingsMap.TaskbarSummary(false, 6, true) == "Off", "settings home: taskbar summary");
        Check(SettingsMap.OverlaySummary(false, true, 0) == "Automatic in games, top left" && SettingsMap.OverlaySummary(true, false, -1) == "Always on, where you dragged it" && SettingsMap.OverlaySummary(false, false, 3) == "Off", "settings home: overlay summary");
        Check(SettingsMap.WidgetSummary(true, 0) == "On the desktop" && SettingsMap.WidgetSummary(false, 2) == "Off" && SettingsMap.DashboardSummary(true, false) == "Window on, web off", "settings home: widget and dashboard summaries");
    }
    static void PixelCases()
    {
        var names = PixelArt.Names.ToList();
        Check(names.All(n => Enumerable.Range(0, PixelArt.Frames).All(f => { var p = PixelArt.Frame(n, f); return p.Length == 144 && p.Count(a => a >= 110) >= 4; })), "pixel icons: every frame of every icon has a picture");
        var still = names.Where(n => Enumerable.Range(1, PixelArt.Frames - 1).All(f => PixelArt.Frame(n, f).SequenceEqual(PixelArt.Frame(n, 0)))).ToList();
        Check(still.Count == 0, "pixel icons: every icon moves" + (still.Count == 0 ? "" : " (still: " + string.Join(", ", still) + ")"));
        Check(PixelArt.Frame("Chip", 8).SequenceEqual(PixelArt.Frame("Chip", 0)) && PixelArt.Frame("Chip", -1).SequenceEqual(PixelArt.Frame("Chip", 7)), "pixel icons: frame numbers wrap");
        Check(PixelArt.Frame("no such icon", 0).SequenceEqual(PixelArt.Frame("Dot", 0)) && PixelArt.Frame(null, 0).Length == 144, "pixel icons: unknown names fall back to a dot");
        Check(PixelArt.Battery(100).Count(a => a == 255) > PixelArt.Battery(50).Count(a => a == 255) && PixelArt.Battery(50).Count(a => a == 255) > PixelArt.Battery(0).Count(a => a == 255) && PixelArt.Battery(250).SequenceEqual(PixelArt.Battery(100)), "pixel icons: battery fill follows the level");
        Check(Enumerable.Range(0, PixelArt.TrayNames.Length).All(d => PixelArt.Tray(d, 0).Length == 144 && Enumerable.Range(1, 7).Any(f => !PixelArt.Tray(d, f).SequenceEqual(PixelArt.Tray(d, 0)))), "pixel icons: every tray design moves");
    }
    static int Main()
    {
        var root = Path.Combine(Path.GetTempPath(), "Kinetik-regression-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(root);
        try
        {
            var path = Path.Combine(root, "note.md");
            foreach (var encoding in new Encoding[] { new UTF8Encoding(false, true), new UTF8Encoding(true, true), new UnicodeEncoding(false, true, true), new UnicodeEncoding(true, true, true), new UTF32Encoding(false, true, true) })
            {
                File.WriteAllText(path, "# Note\r\n- [ ] task\r\n", encoding);
                var before = TextDocument.Read(path);
                SafeEdit.Update(path, before.Revision, doc => doc.Text.Replace("[ ]", "[x]"));
                var after = TextDocument.Read(path);
                Check(after.Text == "# Note\r\n- [x] task\r\n" && after.Encoding.CodePage == encoding.CodePage && after.Bytes.Take(encoding.GetPreamble().Length).SequenceEqual(encoding.GetPreamble()), "edit preserves encoding/BOM/CRLF " + encoding.WebName);
                Check(Directory.GetFiles(Path.Combine(root, ".kinetik-recovery")).Any(f => File.ReadAllBytes(f).SequenceEqual(before.Bytes)), "previous note bytes recoverable " + encoding.WebName);
            }
            File.WriteAllText(path, "old\n"); var old = TextDocument.Read(path); File.WriteAllText(path, "external\n");
            Reject(() => SafeEdit.Update(path, old.Revision, d => "wrong"), "stale revision rejected");
            Check(File.ReadAllText(path) == "external\n", "stale edit leaves newer bytes intact");
            old = TextDocument.Read(path);
            Reject(() => SafeEdit.Update(path, old.Revision, d => { File.WriteAllText(path, "concurrent\n"); return "wrong"; }), "edit during transformation rejected");
            Check(File.ReadAllText(path) == "concurrent\n", "concurrent content retained");
            File.WriteAllBytes(path, new byte[] { 255, 0, 128 });
            Reject(() => TextDocument.Read(path), "malformed text rejected without conversion");

            var install = Path.Combine(root, "installed"); Directory.CreateDirectory(Path.Combine(install, "lib"));
            var exe = Path.Combine(install, "App.exe"); var dll = Path.Combine(install, "lib", "A.dll");
            var update = new Dictionary<string, byte[]> { { "App.exe", Encoding.UTF8.GetBytes("new exe") }, { "lib/A.dll", Encoding.UTF8.GetBytes("new dll") } };
            for (int failure = 0; failure < 4; failure++)
            {
                File.WriteAllText(exe, "old exe"); File.WriteAllText(dll, "old dll"); int at = failure;
                Reject(() => FileTransaction.Install(install, update, Path.Combine(root, "backup-" + at), (phase, n) => { if (n == at) throw new IOException("Injected " + phase + " failure"); }), "transaction rejects failure at step " + at);
                Check(File.ReadAllText(exe) == "old exe" && File.ReadAllText(dll) == "old dll", "complete old set restored at step " + at);
                Check(!Directory.GetFiles(install, "*.stage-*", SearchOption.AllDirectories).Any(), "partial staging removed at step " + at);
            }
            var backup = Path.Combine(root, "success-backup"); FileTransaction.Install(install, update, backup);
            Check(File.ReadAllText(exe) == "new exe" && File.ReadAllText(dll) == "new dll", "complete new set installed");
            Check(File.ReadAllText(Path.Combine(backup, "App.exe")) == "old exe" && File.ReadAllText(Path.Combine(backup, "lib", "A.dll")) == "old dll", "complete previous set retained");
            Reject(() => FileTransaction.Install(install, new Dictionary<string, byte[]> { { "../escape", new byte[1] } }, Path.Combine(root, "unsafe-backup")), "transaction rejects path traversal");
            File.WriteAllText(exe, "recoverable exe"); File.WriteAllText(dll, "recoverable dll");
            var incomplete = Path.Combine(root, "incomplete-recovery");
            Reject(() => FileTransaction.Install(install, update, incomplete, (phase, n) =>
            {
                if (n == 3) { File.Delete(exe); Directory.CreateDirectory(exe); throw new IOException("Inject rollback obstruction"); }
            }), "incomplete rollback is reported");
            Check(File.ReadAllText(Path.Combine(incomplete, "App.exe")) == "recoverable exe", "old executable retained when rollback is obstructed");
            Check(File.ReadAllText(dll) == "recoverable dll", "other files recovered despite one obstructed rollback");

            var settings = new BadSettings(); SettingsValidation.Sanitize(settings);
            Check(settings.Phase == 2 && settings.FocusMin == 1 && settings.Scale == 30 && settings.Opacity == 100 && settings.Refresh == 1440 && settings.RunningUntil == "" && settings.Lat == "" && settings.Lon == "", "settings bounds, timestamp and non-finite coordinates");
            char marker = '\0'; int length = 0;
            Check(Markdown.Fence("````csharp", ref marker, ref length) && marker == '`' && length == 4, "long fence opens");
            Check(!Markdown.Fence("```", ref marker, ref length) && marker == '`', "short fence cannot close longer fence");
            Check(Markdown.Fence("````", ref marker, ref length) && marker == '\0', "matching fence closes");
            Directory.CreateDirectory(Path.Combine(root, "Templates")); File.WriteAllText(Path.Combine(root, "Templates", "example.md"), "- [ ] example");
            Directory.CreateDirectory(Path.Combine(root, ".hidden")); File.WriteAllText(Path.Combine(root, ".hidden", "hidden.md"), "- [ ] hidden");
            Check(!Markdown.Files(root, true).Any(f => f.Contains("Templates") || f.Contains(".hidden")), "template/hidden directories excluded");

            NetworkCases(); SettingsCases(); PixelCases();
            NetworkCases(); SourceCases(root);
            Console.WriteLine("RESULT: " + passed + " checks passed."); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
        finally { try { Directory.Delete(root, true); } catch { } }
    }
    sealed class BadSettings
    {
        public int Phase = 99, FocusMin = 0, Scale = -50, Opacity = 999, Refresh = int.MaxValue;
        public string RunningUntil = "not a timestamp", Lat = "NaN", Lon = "Infinity";
    }
    static void NetworkCases()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var server = new Thread(() =>
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    using (var client = listener.AcceptTcpClient()) using (var stream = client.GetStream())
                    {
                        var request = new byte[4096]; stream.Read(request, 0, request.Length);
                        var head = Encoding.ASCII.GetBytes(i == 0 ? "HTTP/1.1 200 OK\r\nContent-Length: 5\r\nConnection: close\r\n\r\nhello" : i == 1 ? "HTTP/1.1 200 OK\r\nContent-Length: 999999\r\nConnection: close\r\n\r\n" : "HTTP/1.1 200 OK\r\nContent-Length: 5\r\nConnection: close\r\n\r\nh");
                        stream.Write(head, 0, head.Length); stream.Flush();
                        if (i == 2) Thread.Sleep(1000);
                    }
                }
                catch { }
            }
        }) { IsBackground = true }; server.Start();
        try
        {
            var url = "http://127.0.0.1:" + port + "/";
            Check(Http.Text(url, 100, "KinetikTests", CancellationToken.None, 2000) == "hello", "bounded HTTP success");
            Reject(() => Http.Get(url, 100, "KinetikTests", CancellationToken.None, 2000), "oversized response rejected");
            var watch = System.Diagnostics.Stopwatch.StartNew();
            Reject(() => Http.Get(url, 100, "KinetikTests", CancellationToken.None, 200), "stalled body cancelled");
            var portableRoot = Path.Combine(Path.GetTempPath(), "Kinetik-portable-" + Guid.NewGuid().ToString("N")); var exeDir = Path.Combine(portableRoot, "exe"); Directory.CreateDirectory(exeDir);
            Check(PortableMode.Dir(exeDir) == null && PortableMode.Pick(null, "usual", "x") == "usual", "not portable without the marker file");
            File.WriteAllText(Path.Combine(exeDir, PortableMode.Marker), "");
            var portableDir = PortableMode.Dir(exeDir);
            Check(portableDir == Path.Combine(exeDir, PortableMode.DataFolder) && PortableMode.Pick(portableDir, "usual", "Timeline.json") == Path.Combine(portableDir, "Timeline.json"), "portable data folder sits beside the exe");
            Check(PortableMode.Dir(null) == null && PortableMode.Dir("") == null && PortableMode.Dir(Path.Combine(portableRoot, "missing")) == null, "portable mode ignores a missing or empty folder");
            // An update to a renamed portable copy: the new exe takes its name, portable.txt and the data stay.
            var newExe = Encoding.ASCII.GetBytes("new exe");
            var zipStream = new MemoryStream();
            using (var za = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Create, true))
                foreach (var entry in new[] { "KinetikStats.exe", "LICENSE", "portable.txt", "../evil.txt" })
                    using (var st = za.CreateEntry(entry).Open()) st.Write(newExe, 0, newExe.Length);
            var update = UpdatePackage.Read(zipStream.ToArray(), Hashes.Of(newExe), "MyStats.exe");
            Check(string.Join(",", update.Keys.OrderBy(k => k)) == "LICENSE,MyStats.exe", "an update writes only the exe, under the running name, and the licence");
            File.WriteAllText(Path.Combine(exeDir, "MyStats.exe"), "old exe"); Directory.CreateDirectory(portableDir); File.WriteAllText(Path.Combine(portableDir, "settings.kinetik"), "mine");
            FileTransaction.Install(exeDir, update, Path.Combine(exeDir, "Old Versions", "update"));
            Check(File.ReadAllText(Path.Combine(exeDir, "MyStats.exe")) == "new exe" && !File.Exists(Path.Combine(exeDir, "KinetikStats.exe"))
                && PortableMode.Dir(exeDir) == portableDir && File.ReadAllText(Path.Combine(portableDir, "settings.kinetik")) == "mine", "a portable copy is replaced where it is and keeps its data");
            Check(UpdatePackage.Read(zipStream.ToArray(), Hashes.Of(newExe).ToLowerInvariant(), "KinetikStats.exe").ContainsKey("KinetikStats.exe"), "the usual exe name is kept");
            Reject(() => UpdatePackage.Read(zipStream.ToArray(), new string('0', 64), "KinetikStats.exe"), "update with a wrong checksum is refused");
            Reject(() => UpdatePackage.Read(new byte[] { 1, 2, 3 }, Hashes.Of(newExe), "KinetikStats.exe"), "a damaged update download is refused");
            Directory.Delete(portableRoot, true);
            Check(OverlayPolicy.Show(true, true, false) == false && OverlayPolicy.Show(true, true, true) && !OverlayPolicy.Show(false, true, false) && OverlayPolicy.Show(true, false, false) && !OverlayPolicy.Show(false, false, true), "automatic overlay mode ignores the manual switch");
            Check(AppList.Add("a,B", "b.EXE") == "a,B" && AppList.Add("", " chrome.exe ") == "chrome" && AppList.Add(null, ",") == "", "app list adds once, ignoring case, .exe and commas");
            Check(AppList.Has("Vlc,chrome", "CHROME") && !AppList.Has("Vlc", "vl") && !AppList.Has("Vlc", "") && !AppList.Has(null, "vlc"), "app list lookup is exact and case-insensitive");
            Check(AppList.Remove("a,b,c", "B.exe") == "a,c" && AppList.Remove("", "x") == "" && AppList.Parse(",, a ,A,").Count == 1, "app list removes and tolerates junk");
            var running = new[] { "zoo|Zoo", "Game.exe|", "game|My Game", "explorer|Desktop", "vlc|Film", "|ghost" }
                .Select(x => x.Split('|')).Select(x => new KeyValuePair<string, string>(x[0], x[1]));
            Check(string.Join(";", AppList.Pickable(running, "VLC").Select(p => p.Key + "=" + p.Value)) == "game=My Game;zoo=Zoo" && AppList.Pickable(null, null).Count == 0, "app picker lists each app once, sorted, without the shell or listed apps");
            var screen = new System.Drawing.Rectangle(0, 0, 1920, 1080); var win = new System.Drawing.Rectangle(100, 100, 960, 540);
            var big = new System.Drawing.Size(1000, 30); var small = new System.Drawing.Size(500, 15);
            Check(OverlayFit.Windowed(win, screen) && !OverlayFit.Windowed(screen, screen) && !OverlayFit.Windowed(new System.Drawing.Rectangle(-8, -8, 1936, 1096), screen), "only an area that leaves screen uncovered counts as windowed");
            Check(OverlayFit.Place(new System.Drawing.Point(460, 8), big, screen, small, win, 16) == new System.Drawing.Point(330, 108), "a centred overlay stays centred in the game window");
            Check(OverlayFit.Place(new System.Drawing.Point(912, 1042), big, screen, small, win, 16) == new System.Drawing.Point(552, 617), "a corner overlay keeps its distance from the window's edges");
            Check(OverlayFit.Place(new System.Drawing.Point(8, 8), big, screen, big, win, 16) == new System.Drawing.Point(100, 108), "an overlay wider than the window starts at its left edge");
            Check(OverlayFit.Scale(540, 1080, 0.3f) == 0.5f && OverlayFit.Scale(540, 1080, 0.7f) == 0.7f && OverlayFit.Scale(2000, 1080, 0.5f) == 1 && OverlayFit.Scale(1, 0, 0.5f) == 1, "scale follows window height between the floor and full size");
            var rows = OverlayFit.Wrap(new float[] { 40, 1, 40, 40, 1, 200 }, new[] { false, true, false, false, true, false }, 10, 105);
            Check(string.Join(",", rows) == "0,0,0,1,-1,2", "wrapping keeps rows within the width and drops dividers at row ends");
            Check(OverlayFit.AnalysisScale(450, 1080, 1) == 1 && OverlayFit.AnalysisScale(450, 1080, 2) == 0.5f && OverlayFit.AnalysisScale(450, 1080, 0.6f) == 1 && OverlayFit.AnalysisScale(1080, 1080, 1.5f) == 1, "analysis text stays readable in a small window");
            Check(OverlayFit.Across(1000, 100, 10, 0) == 10 && OverlayFit.Across(1000, 100, 10, 1) == 450 && OverlayFit.Across(1000, 100, 10, 2) == 890 && OverlayFit.Across(1000, 100, 10, 7) == 450, "the big frame rate sits left, centre or right");
            var box = new System.Drawing.Size(200, 40);
            Check(string.Join(" ", Enumerable.Range(0, 6).Select(i => OverlayFit.Anchor(win, box, i, 8)).Select(p => p.X + "," + p.Y)) == "108,108 480,108 852,108 108,592 480,592 852,592", "position presets sit in the six spots of the window");
            Check(OverlayFit.Anchor(win, new System.Drawing.Size(2000, 900), 5, 8) == new System.Drawing.Point(100, 100), "an oversized preset overlay starts at the window's corner");
            var stats = new[] { "Fps", "FpsLow", "Cpu", "CpuPower", "Gpu", "CpuTemp", "Clock", "NowPlaying" };
            Func<List<PanelRow>, string> shape = rs => string.Join(" ", rs.Select(r => r.Kind == PanelRowKind.Rule ? "-" : r.Kind.ToString()[0] + r.Name + ":" + r.Item + (r.Second >= 0 ? "+" + r.Second : "")));
            Check(shape(OverlayPanel.Grouped(stats)) == "HFPS:0 N1% low:1 - SCPU:2+5 NPower:3 - SGPU:4 - NTime:6 - F:7", "grouped panel gathers stats by hardware in first-seen order");
            Check(shape(OverlayPanel.Grouped(new[] { "CpuPower", "FrameTime" })) == "SCPU:-1 NPower:0 - NFrame time:1", "grouped panel copes without usage or a headline");
            Check(shape(OverlayPanel.List(new[] { "CpuTemp", null, "GpuVram" })) == "NCPU temp:0 F:1 NVRAM:2", "list panel names every stat in the user's order");
            Check(OverlayPanel.Empty("-- ms", false) && !OverlayPanel.Empty("-- ms", true) && !OverlayPanel.Empty("60", false) && !OverlayPanel.Empty(null, false), "readings without a value are left out of the panel");
            Check(PawnIOSetup.IsExpectedSigner("E=admin@namazso.eu, CN=namazso.eu, O=namazso, L=Debrecen, C=HU"), "PawnIO signer accepted");
            Check(!PawnIOSetup.IsExpectedSigner("CN=namazso.eu, O=Other") && !PawnIOSetup.IsExpectedSigner("CN=namazso.eu.example, O=namazso") && !PawnIOSetup.IsExpectedSigner("CN=\"x, O=namazso, CN=namazso.eu\", O=Other") && !PawnIOSetup.IsExpectedSigner("not a name") && !PawnIOSetup.IsExpectedSigner(null), "look-alike and malformed signers rejected");
            var unsigned = Path.Combine(Path.GetTempPath(), "Kinetik-unsigned-" + Guid.NewGuid().ToString("N") + ".exe"); File.WriteAllText(unsigned, "MZ not a signed program");
            Check(Environment.OSVersion.Platform != PlatformID.Win32NT || !PawnIOSetup.IsAuthentic(unsigned), "unsigned installer is refused");
            File.Delete(unsigned);
            Check(string.Join(",", FrameGraphMath.Rates(new long[] { 0, 100, 200, 300 }, 1000, 4, 10)) == "NaN,10,10,10", "frame-rate history starts at the first frame");
            Check(string.Join(",", FrameGraphMath.Rates(new long[] { 0, 100, 500 }, 1000, 5, 10).Select(r => r.ToString(System.Globalization.CultureInfo.InvariantCulture))) == "10,2.5,2.5,2.5,2.5", "a long frame shows as a drop for as long as it lasts");
            Check(FrameGraphMath.Rates(null, 1000, 3, 10).All(double.IsNaN) && FrameGraphMath.Rates(new long[] { 5 }, 1000, 2, 10).All(double.IsNaN), "no frames give an empty history");
            Check(FrameGraphMath.Ceiling(new[] { 30.0 }) == 40 && FrameGraphMath.Ceiling(new[] { double.NaN, 59.8 }) == 80 && FrameGraphMath.Ceiling(new[] { 144.0 }) == 240 && FrameGraphMath.Ceiling(null) == 40 && FrameGraphMath.Ceiling(new[] { 1000.0 }) == 1280, "graph scale follows the game's frame rate");
            Check(TraceAccess.StartError(5) == TraceAccess.Denied && TraceAccess.StartError(1450) == "couldn't start (error 1450)", "a refused trace asks for admin, other failures show their code");
            Check(AppRepo.VersionLabel("5.0.4", "KinetikStats-b027.exe") == "5.0.4 (b027)" && AppRepo.VersionLabel("5.0.4-dev.3", "KinetikStats.exe") == "5.0.4-dev.3" && AppRepo.VersionLabel("5.0.4", null) == "5.0.4", "a numbered test build shows its build number");
            Check(AppRepo.Api.Contains("/SailHighSea/Kinetik/") && AppRepo.Web.EndsWith("/SailHighSea/Kinetik"), "updates come from this repository");
            Check(AppRepo.PkgMngr == "https://github.com/SailHighSea/PkgMngr", "the PkgMngr button opens its repository");
            var t0 = new DateTime(2026, 1, 1);
            Check(UpdateSchedule.Tidy(6) == 6 && UpdateSchedule.Tidy(0) == 12 && UpdateSchedule.Tidy(7) == 12, "an unknown update interval becomes 12 hours");
            Check(UpdateSchedule.Due(t0, default(DateTime), false, 12, false) && !UpdateSchedule.Due(t0.AddHours(5), t0, false, 6, false) && UpdateSchedule.Due(t0.AddHours(6), t0, false, 6, false), "updates are checked at start, then on the interval");
            Check(!UpdateSchedule.Due(t0.AddMinutes(9), t0, true, 24, false) && UpdateSchedule.Due(t0.AddMinutes(10), t0, true, 24, false) && UpdateSchedule.Due(t0, t0, false, 24, true), "a failed check retries sooner and a channel change asks at once");
            Check(UpdateSchedule.IsSkipped("v5.0.5", "v5.0.5") && !UpdateSchedule.IsSkipped("v5.0.6", "v5.0.5") && !UpdateSchedule.IsSkipped("v5.0.5", "") && !UpdateSchedule.IsSkipped("v5.0.5", null), "only the skipped version stays hidden");
            Check(UpdateSchedule.ProgressText("downloading", 1048576, 4194304) == "25%, 1.0 of 4.0 MB" && UpdateSchedule.ProgressText("downloading", 1572864, 0) == "Downloading 1.5 MB" && UpdateSchedule.ProgressText("verifying", 1, 2) == "Checking the download…", "update progress reads as percent and size");
            Check(UpdateSchedule.Fraction("downloading", 5, 0) == 0 && UpdateSchedule.Fraction("downloading", 9, 3) == 1 && UpdateSchedule.Fraction("starting", 0, 0) == 1, "the progress bar stays in range");
            using (var icon = ChipIcon.Draw(128, ChipIcon.Graphite, ChipIcon.Graphite, ChipIcon.Orange, System.Drawing.Color.White, 1f))
            using (var bare = ChipIcon.Draw(16, System.Drawing.Color.Transparent, System.Drawing.Color.Transparent, ChipIcon.Orange, ChipIcon.Orange, 1f))
                Check(icon.GetPixel(0, 0).A == 0 && icon.GetPixel(32, 64).ToArgb() == ChipIcon.Orange.ToArgb() && icon.GetPixel(64, 64).ToArgb() == System.Drawing.Color.White.ToArgb()
                    && icon.GetPixel(20, 20).ToArgb() == ChipIcon.Graphite.ToArgb() && bare.GetPixel(0, 0).A == 0 && bare.GetPixel(8, 8).A > 0, "the icon is an orange chip with a bolt, with or without its tile");
            var gpu = new GpuBusy(10000);
            var two = new[] { new KeyValuePair<long, double>(100, 100), new KeyValuePair<long, double>(200, 100) };
            Check(gpu.PerFrame(7, two, 1000).Length == 0, "no graphics jobs means no GPU busy figure");
            gpu.Start(1, 1, 7, 0, 10); gpu.Start(1, 2, 7, 0, 20); gpu.Stop(1, 1, 40); gpu.Stop(1, 2, 70);
            gpu.Start(2, 1, 7, 0, 0); gpu.Stop(2, 1, 5); gpu.Start(3, 1, 8, 0, 0); gpu.Stop(3, 1, 200);
            gpu.Start(1, 3, 7, GpuBusy.Wait, 100); gpu.Start(1, 4, 7, 0, 100); gpu.Stop(1, 3, 160); gpu.Stop(1, 4, 190);
            gpu.Stop(9, 9, 50);
            gpu.Start(1, 5, 7, GpuBusy.Flip, 190); gpu.Stop(1, 5, 199);
            Check(string.Join(",", gpu.PerFrame(7, two, 1000)) == "65,30", "GPU busy joins the queues of one process and leaves out time spent waiting");
            Check(string.Join(" ", FrameLog.After(new long[] { 0, 10, 30, 60 }, 10, 1000).Select(f => f.Key + ":" + f.Value)) == "30:20 60:30", "only frames after the last one written are logged");
            var calls = new[] { new KeyValuePair<long, long>(100, 102), new KeyValuePair<long, long>(120, 125), new KeyValuePair<long, long>(140, 141) };
            var shown = new[] { new KeyValuePair<long, double>(100, 20), new KeyValuePair<long, double>(120, 20), new KeyValuePair<long, double>(130, 10), new KeyValuePair<long, double>(140, 10) };
            float[] cpuBusy, cpuWait;
            Check(FrameLog.CpuSplit(calls, shown, 1000, out cpuBusy, out cpuWait) && float.IsNaN(cpuBusy[0]) && cpuWait[0] == 2 && cpuBusy[1] == 18 && cpuWait[1] == 5 && float.IsNaN(cpuBusy[2]) && cpuBusy[3] == 15 && cpuWait[3] == 1, "a frame splits into CPU busy and time inside the present call");
            Check(!FrameLog.CpuSplit(new KeyValuePair<long, long>[0], shown, 1000, out cpuBusy, out cpuWait), "no present calls means no CPU figures");
            Check(FrameLog.After(null, 0, 1000).Count == 0 && FrameLog.After(new long[] { 5 }, 0, 1000).Count == 0, "no frames give an empty log");
            // Benchmarks: 98 GPU-bound frames of 10 ms and two CPU-bound ones of 40 ms, with junk lines between.
            var frameLines = new List<string> { "Seconds,App,Frame time ms,GPU busy ms (estimate),CPU busy ms,CPU wait ms" };
            double clock = 0;
            for (int i = 0; i < 100; i++)
            {
                bool slow = i >= 98; clock += slow ? 0.040 : 0.010;
                frameLines.Add(clock.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + ",\"A, game\"," + (slow ? "40,8,38,1" : "10,9.5,2,7"));
            }
            frameLines.AddRange(new[] { "", "junk", "1,x,NaN,,,", "2,x,-5,,,", "3,x,1e99,,," });
            var sampleLines = new[] { "Time,App,CPU \u00B0C,GPU %,GPU \u00B0C", "12:00:00.0,\"A, game\",60,99,70", "12:00:01.0,\"A, game\",,50,80", "12:00" };
            var bench = BenchRun.Parse(sampleLines, frameLines);
            var sum = BenchSummary.Of(bench);
            Check(bench.Ms.Count == 100 && bench.App == "A, game" && bench.CpuTemp.Count == 1 && bench.GpuTemp.Max() == 80, "a benchmark is read by column name, skipping bad lines");
            Check(Math.Abs(sum.Seconds - 1.06) < 0.001 && Math.Abs(sum.Average - 100 / 1.06) < 0.01 && Math.Abs(sum.Low1 - 25) < 0.01 && Math.Abs(sum.Low01 - 25) < 0.01, "benchmark average and lows");
            Check(Math.Abs(sum.GpuBound - 0.98) < 0.001 && Math.Abs(sum.CpuBound - 0.02) < 0.001 && !sum.FromLoad && !sum.NoCpuBusy && sum.Verdict.Contains("graphics card"), "a run busy on the GPU is GPU limited");
            var cpuRun = BenchRun.Parse(null, new[] { frameLines[0] }.Concat(Enumerable.Range(1, 40).Select(i => i + ",g,10,3,9,0")));
            Check(BenchSummary.Of(cpuRun).CpuBound == 1 && BenchSummary.Of(cpuRun).Verdict.Contains("processor"), "an idle GPU with a busy CPU is CPU limited");
            var capped = BenchSummary.Of(BenchRun.Parse(null, new[] { frameLines[0] }.Concat(Enumerable.Range(1, 40).Select(i => i + ",g,10,3,1,8"))));
            Check(capped.Other == 1 && capped.Verdict == "No single limit stands out.", "both idle is a cap, not a limit");
            var rough = BenchSummary.Of(BenchRun.Parse(sampleLines, null));
            Check(rough.FromLoad && rough.GpuBound == 0.5 && double.IsNaN(rough.Average), "without busy figures the verdict comes from GPU load");
            var none = BenchSummary.Of(BenchRun.Parse(null, null)); double unusedWidth;
            Check(double.IsNaN(none.GpuBound) && none.Seconds == 0 && BenchSummary.Histogram(BenchRun.Parse(null, null), 12, out unusedWidth).Sum() == 0, "an empty recording gives no figures");
            double pc;
            Check(BenchSummary.Change(100, 110, out pc) == 1 && pc == 10 && BenchSummary.Change(100, 97, out pc) == 0 && BenchSummary.Change(100, 80, out pc) == -1 && BenchSummary.Change(double.NaN, 5, out pc) == 0, "changes within 3% are about the same");
            var line = BenchSummary.Timeline(bench, 2, 1.06);
            double width; var hist = BenchSummary.Histogram(bench, 12, out width);
            Check(line.Length == 2 && Math.Abs(line[0] - 100) < 0.01 && line[1] < 100 && width == 4 && hist[2] == 98 && hist[10] == 2, "benchmark graph and histogram");
            // Stutters: 10 ms frames with a pair of 50 ms ones at 3 s (CPU busy, RAM jumping) and one of 30 ms at 8 s.
            var spiky = new List<string> { frameLines[0] }; double t = 0;
            for (int i = 0; i < 1000; i++)
            {
                double ms = i == 300 || i == 302 ? 50 : i == 800 ? 30 : 10; t += ms / 1000;
                spiky.Add(t.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + ",g," + ms + "," + (ms == 50 ? "5,45" : ms == 30 ? "28,2" : "9,2") + ",1");
            }
            var seen = new[] { "Time,App,CPU %,RAM GB,Seconds", "23:59:59,g,40,8,1", "00:00:01,g,95,9,3.2", "00:00:05,g,40,9,7", "00:00:07,g,40,9,9" };
            var stutters = Stutter.Find(BenchRun.Parse(seen, spiky));
            Check(stutters.Count == 2 && stutters[0].Frames == 2 && stutters[0].Ms == 50 && stutters[0].Usual == 10 && Math.Abs(stutters[0].At - 3.05) < 0.01 && stutters[1].Ms == 30, "spikes are found and close ones count once");
            Check(stutters[0].Hint == "processor busy, CPU load up, RAM use jumped" && stutters[1].Hint == "graphics card busy", "a stutter lists what happened with it");
            var old = BenchRun.Parse(new[] { "Time,App,CPU %", "23:59:59,g,40", "00:00:09,g,40" }, spiky);
            Check(Math.Abs(old.Samples[1].At - t) < 0.01 && Math.Abs(old.Samples[1].At - old.Samples[0].At - 10) < 0.01, "older recordings are lined up by clock time, over midnight");
            Check(Stutter.Find(BenchRun.Parse(null, null)).Count == 0 && Stutter.Find(cpuRun).Count == 0 && Stutter.Find(BenchRun.Parse(null, spiky))[0].Hint == "processor busy", "steady or empty runs have no stutters; frames alone still give a hint");
            // Throttling: 100 fps, then 50 fps from 10 s to 16 s while the CPU sits at 95 degrees with its clock down.
            var heat = new List<string> { frameLines[0] }; var temps = new List<string> { "Time,App,CPU MHz,CPU \u00B0C,Seconds" }; double ht = 0;
            while (ht < 30) { double ms = ht >= 10 && ht < 16 ? 20 : 10; ht += ms / 1000; heat.Add(ht.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + ",g," + ms + ",,,"); }
            for (int i = 1; i <= 30; i++) temps.Add("12:00:" + i.ToString("00") + ",g," + (i > 10 && i <= 16 ? "3600,95" : "4800,70") + "," + i);
            var hot = Throttle.Find(BenchRun.Parse(temps, heat));
            Check(hot.Count == 1 && Math.Abs(hot[0].From - 10) < 1.1 && Math.Abs(hot[0].Seconds - 6) < 1.1 && hot[0].Why == "CPU at 95 \u00B0C, clock 3600 MHz (usually 4800)", "a hot, slowed CPU with a falling frame rate is throttling");
            Check(Throttle.Find(BenchRun.Parse(temps, frameLines)).Count == 0 && Throttle.Find(BenchRun.Parse(null, heat)).Count == 0 && Throttle.Find(cpuRun).Count == 0, "heat without a slowdown, or no readings, is not throttling");
            var played = GameSession.Parse(new[] { "Start,Game,Minutes,Average FPS,1% low FPS,Peak CPU \u00B0C,Peak GPU \u00B0C,Peak GPU hot spot \u00B0C",
                "2026-12-14 20:00,\"A, game\",30,90,60,70,75,", "2026-12-12 19:00,B,5,80,,,,", "bad,line", "2026-12-13 10:00,C,5,,,,," });
            Check(played.Count == 2 && played[0].Game == "B" && float.IsNaN(played[0].Low1) && played[1].Game == "A, game" && played[1].PeakGpu == 75, "the session log is read oldest first, skipping bad lines");
            Check(Math.Abs(FrameGraphMath.Pct(16.7, 33.3) - 50.15) < 0.1, "frame graph guide sits at 16.7 ms");
            Check(FrameGraphMath.Pct(100, 33.3) == 100 && FrameGraphMath.Pct(-5, 33.3) == 0 && FrameGraphMath.Pct(10, 0) == 100, "frame graph position clamped");
            Check(watch.ElapsedMilliseconds < 1500, "overall HTTP deadline enforced");
        }
        finally { listener.Stop(); server.Join(2000); }
    }
}
