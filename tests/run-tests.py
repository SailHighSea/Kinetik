#!/usr/bin/env python3
"""Run real shared code and extracted app algorithms, without launching a GUI."""
from pathlib import Path
import sys
import argparse
import json
import os
import re
import shutil
import subprocess
import tempfile

parser = argparse.ArgumentParser()
parser.add_argument('--workspace', type=Path)
parser.add_argument('--log', type=Path)
args = parser.parse_args()
tests = Path(__file__).resolve().parent
app = tests.parent
root = args.workspace.resolve() if args.workspace else app
sources = [p for p in root.rglob('Kinetik*.cs') if 'Old Versions' not in p.parts and 'Diagnostics' not in p.parts and '.git' not in p.parts]
modules = ['using System; using System.Collections.Generic; using System.Linq; using System.IO; using System.Text; using System.Text.RegularExpressions; using System.Globalization; using System.Drawing; using Microsoft.Win32; using System.Windows.Forms;']
cases = []
for source in sources:
    text = source.read_text()
    if source.stem == 'KinetikStats':
        sweep = text[text.index('    long lastSweep;'):text.index('    // Frames per second over the last second of the process')]
        modules.append('''class SweepProbe {
class Proc { public long Last; public Dictionary<ulong, long> SimStart = new Dictionary<ulong, long>(); }
readonly Dictionary<int, Proc> procs = new Dictionary<int, Proc>();
public void Add(int pid, long last, params long[] simStarts) { var p = new Proc { Last = last }; for (int i = 0; i < simStarts.Length; i++) p.SimStart[(ulong)i] = simStarts[i]; procs[pid] = p; }
public string Sweep(long now) { SweepDead(now, 1); return string.Join(",", procs.Keys.OrderBy(k => k).Select(k => k.ToString()).ToArray()); }
''' + sweep + '}')
        lookup = text[text.index('    static double Value(LibreHardwareMonitor.Hardware.IHardware'):text.index('    // Fills the GPU fields of the snapshot')]
        modules.append('''namespace LibreHardwareMonitor.Hardware { enum SensorType { Load, Temperature } class ISensor { public SensorType SensorType; public float? Value; public string Name; } class IHardware { public ISensor[] Sensors; } }
class SensorProbe {
''' + lookup + '''public static double Find(LibreHardwareMonitor.Hardware.IHardware hw, params string[] names) { return Value(hw, LibreHardwareMonitor.Hardware.SensorType.Temperature, names); }
}''')
        cases.append('''var sweeper = new SweepProbe(); sweeper.Add(1, 100); sweeper.Add(2, 80); sweeper.Add(3, 80, 95); sweeper.Add(4, 10, 20);
Check(sweeper.Sweep(100) == "1,3", "FPS sweep drops idle processes, including ones with only old unpresented frames");
sweeper.Add(5, 0);
Check(sweeper.Sweep(114) == "1,3,5", "FPS sweep waits 15 seconds between passes");
Check(sweeper.Sweep(116) == "", "FPS sweep resumes after 15 seconds");
var hardware = new LibreHardwareMonitor.Hardware.IHardware { Sensors = new[] {
    new LibreHardwareMonitor.Hardware.ISensor { SensorType = LibreHardwareMonitor.Hardware.SensorType.Load, Value = 1, Name = "Core" },
    new LibreHardwareMonitor.Hardware.ISensor { SensorType = LibreHardwareMonitor.Hardware.SensorType.Temperature, Name = "Core" },
    new LibreHardwareMonitor.Hardware.ISensor { SensorType = LibreHardwareMonitor.Hardware.SensorType.Temperature, Value = 50, Name = "Hot Spot" },
    new LibreHardwareMonitor.Hardware.ISensor { SensorType = LibreHardwareMonitor.Hardware.SensorType.Temperature, Value = 40, Name = "Package" } } };
Check(SensorProbe.Find(hardware, "Package", "Hot Spot") == 40, "sensor lookup follows name priority, not sensor order");
Check(SensorProbe.Find(hardware) == 50, "sensor lookup with no names takes the first reading of that type");
Check(double.IsNaN(SensorProbe.Find(hardware, "Core")), "sensor lookup ignores other types and empty values");''')
    elif source.stem == 'KinetikCalendar':
        modules.append('class Feed {}\n' + text[text.index('class CalEvent\n'):text.index('// ======================================================================= Demo')])
        cases.append('''var recurrence = typeof(Ics).GetMethod("Recur", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
var occurrences = (IEnumerable<DateTime>)recurrence.Invoke(null, new object[] { new DateTime(2024,1,31,9,0,0), "FREQ=DAILY;BYMONTHDAY=-1;COUNT=3", TimeZoneInfo.Utc, new DateTime(2024,4,1) });
Check(occurrences.Select(d => d.ToString("yyyy-MM-dd")).SequenceEqual(new[] { "2024-01-31", "2024-02-29", "2024-03-31" }), "actual Calendar negative month-day and COUNT across leap February");
var until = (IEnumerable<DateTime>)recurrence.Invoke(null, new object[] { new DateTime(2025,1,31,9,0,0), "FREQ=DAILY;BYMONTHDAY=-1;UNTIL=20250228T090000Z", TimeZoneInfo.Utc, new DateTime(2025,4,1) });
Check(until.Count() == 2, "actual Calendar last-day UNTIL is inclusive");
var positive = (IEnumerable<DateTime>)recurrence.Invoke(null, new object[] { new DateTime(2025,1,1,9,0,0), "FREQ=DAILY;BYMONTHDAY=1;COUNT=2", TimeZoneInfo.Utc, new DateTime(2025,4,1) });
Check(positive.Count() == 2, "actual Calendar positive month-day retained");''')
    elif source.stem == 'KinetikNotes':
        regex = re.search(r'^    static readonly Regex TaskLineRx.*$', text, re.M).group(0)
        methods = text[text.index('    public static bool Toggle('):text.index('    // Opens a note')]
        modules.append('class NotesProbe {\n' + regex + '\n' + methods + '\n}')
        cases.append('''var note = Path.Combine(root, "notes-task.md"); File.WriteAllText(note, "- [ ] A\\n- [ ] B\\n");
var revision = KinetikSuite.TextDocument.Read(note).Revision;
File.WriteAllText(note, "- [ ] inserted\\n- [ ] A\\n- [ ] B\\n");
Check(!NotesProbe.Toggle(note, 1, revision) && !File.ReadAllText(note).Contains("[x]"), "actual Notes stale line cannot tick a different task");
revision = KinetikSuite.TextDocument.Read(note).Revision;
Check(NotesProbe.Toggle(note, 2, revision) && File.ReadAllText(note).Contains("[x] B"), "actual Notes current revision ticks intended task");
revision = KinetikSuite.TextDocument.Read(note).Revision;
Check(NotesProbe.SetMeta(note, revision, "pinned", "true") && File.ReadAllText(note).StartsWith("---\\npinned: true\\n---\\n"), "actual Notes metadata uses safe edit");''')
    elif source.stem == 'KinetikFocus':
        modules.append('class Settings { public string TasksFolder; public int TaskScanLimit = 1000; }\n' + text[text.index('class TaskItem {'):text.index('// ======================================================================= The log')])
        cases.append('''var folder = Path.Combine(root, "focus"); Directory.CreateDirectory(folder); Directory.CreateDirectory(Path.Combine(folder, "Templates"));
File.WriteAllText(Path.Combine(folder, "Templates", "template.md"), "- [ ] template task\\n");
var taskFile = Path.Combine(folder, "work.md"); File.WriteAllText(taskFile, "# Work\\n~~~markdown\\n- [ ] example\\n~~~\\n- [ ] real\\n- [ ] real\\n");
var groups = Tasks.Load(new Settings { TasksFolder = folder }); var items = groups.SelectMany(g => g.Value).ToList();
Check(items.Count == 2 && items.All(t => t.Text == "real"), "actual Focus excludes templates and fenced tasks");
var selected = items[1];
Check(Tasks.Tick(selected.File, selected.Line, selected.Text, selected.Revision) && File.ReadAllText(taskFile).EndsWith("- [ ] real\\n- [x] real\\n"), "actual Focus disambiguates duplicate tasks by revision and line");
Reject(() => Tasks.Tick(selected.File, selected.Line, selected.Text, selected.Revision), "actual Focus rejects obsolete task revision");''')
modules.append('namespace System.Windows.Forms { enum MessageBoxButtons { OK } enum MessageBoxIcon { Information, Warning } static class MessageBox { public static void Show(string text, string title, MessageBoxButtons buttons, MessageBoxIcon icon) {} } }')
modules.append('partial class SuiteCoreTests { static partial void SourceCases(string root) {\n' + '\n'.join(cases) + '\n} }')
with tempfile.TemporaryDirectory(prefix='kinetik-tests-') as directory:
    temp = Path(directory)
    generated = temp / 'AppAlgorithms.cs'; generated.write_text('\n'.join(modules))
    core = tests / 'SuiteCoreTests.cs'
    support = app / 'SuiteSupport.cs'
    settings_map = app / 'SettingsMap.cs'
    pixel_art = app / 'PixelArt.cs'
    # Every icon a stat can use needs a pixel twin, or the Pixel set would mix styles.
    presets = re.findall(r'K\("([^"]+)",', (app / 'KinetikStats.cs').read_text(encoding='utf-8-sig').split('Presets =', 1)[1].split('};', 1)[0])
    drawn = set(re.findall(r'\{ "([^"]+)", "', pixel_art.read_text(encoding='utf-8-sig')))
    if not presets or set(presets) - drawn:
        sys.exit('No pixel art for: ' + ', '.join(sorted(set(presets) - drawn) or ['(no presets found)']))
    if os.name == 'nt':
        csc = Path(os.environ['WINDIR']) / 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
        binary = temp / 'SuiteTests.exe'
        command = [str(csc), '/nologo', '/define:SUITE_CORE_TEST', '/nowarn:0649', '/target:exe', '/out:' + str(binary), '/r:System.dll', '/r:System.Core.dll', '/r:System.Drawing.dll', '/r:System.IO.Compression.dll', str(support), str(settings_map), str(pixel_art), str(core), str(generated)]
        run = [str(binary)]
    else:
        dotnet = shutil.which('dotnet')
        version, sdkdir = re.findall(r'^([^ ]+) \[([^\]]+)\]', subprocess.check_output([dotnet, '--list-sdks'], text=True), re.M)[-1]
        runtime_root = Path(sdkdir).parent
        ref = sorted((runtime_root / 'packs/Microsoft.NETCore.App.Ref').glob('*/ref/net*'))[-1]
        framework = ref.name; runtime_version = ref.parent.parent.name
        binary = temp / 'SuiteTests.dll'
        command = [dotnet, str(Path(sdkdir) / version / 'Roslyn/bincore/csc.dll'), '-nologo', '-noconfig', '-nostdlib', '-define:SUITE_CORE_TEST', '-nowarn:0649', '-target:exe', '-out:' + str(binary)]
        command += ['-r:' + str(p) for p in ref.glob('*.dll')] + [str(support), str(settings_map), str(pixel_art), str(core), str(generated)]
        (temp / 'SuiteTests.runtimeconfig.json').write_text(json.dumps({'runtimeOptions': {'tfm': framework, 'framework': {'name': 'Microsoft.NETCore.App', 'version': runtime_version}}}))
        run = [dotnet, str(binary)]
    build = subprocess.run(command, capture_output=True, text=True)
    output = build.stdout + build.stderr
    if build.returncode == 0:
        result = subprocess.run(run, capture_output=True, text=True, timeout=60)
        output += result.stdout + result.stderr
        code = result.returncode
    else:
        code = build.returncode
    print(output, end='')
    if args.log:
        args.log.write_text(output)
    raise SystemExit(code)
