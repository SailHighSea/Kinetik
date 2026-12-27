// The Pixel icon set: every stat icon on a 12×12 grid, with 8 animation frames. Data only, so it is tested headless.
using System;
using System.Collections.Generic;

namespace KinetikSuite
{
    public static class PixelArt
    {
        public const int Size = 12, Frames = 8;
        const byte Full = 255, Half = 110, Faint = 60;

        // '#' is a lit pixel, '%' a dim one. Rows are top to bottom, separated by '/'.
        static readonly Dictionary<string, string> art = new Dictionary<string, string>
        {
            { "Upload", "............/.....##...../....####..../...######.../..##.##.##../.....##...../.....##...../.....##...../............/............/.##########./............" },
            { "Download", "............/.....##...../.....##...../.....##...../..##.##.##../...######.../....####..../.....##...../............/............/.##########./............" },
            { "Up / down", "...#......../..###......./.#.#.#....../...#....#.../...#....#.../...#....#.../...#....#.../...#....#.../...#..#.#.#./.......###../........#.../............" },
            { "Signal", "............/..........##/..........##/.......##.##/.......##.##/.......##.##/....##.##.##/....##.##.##/.##.##.##.##/.##.##.##.##/.##.##.##.##/............" },
            { "Wi-Fi", "............/...######.../.##......##./#..........#/...######.../..#......#../............/....####..../...#....#.../............/.....##...../.....##....." },
            { "Globe", "....####..../..##.##.##../.#..#..#..#./.#..#..#..#./############/#...#..#...#/#...#..#...#/############/.#..#..#..#./.#..#..#..#./..##.##.##../....####...." },
            { "Chip", "..#.#.#.#.../..#.#.#.#.../.##########./##........##/.#........#./##........##/.#........#./##........##/.#........#./.##########./..#.#.#.#.../..#.#.#.#..." },
            { "Cores", "............/............/............/............/............/............/............/............/............/............/############/............" },
            { "Gauge", "............/............/...######.../..#......#../.#........#./#..........#/#..........#/#....##....#/#....##....#/############/............/............" },
            { "Thermometer", "....##....../...#..#...../...#..#...../...#..#...../...#..#...../...#..#...../...#..#...../..#....#..../.#......#.../.#......#.../..#....#..../...####....." },
            { "Flame", "....#......./...##......./...###....../..####.#..../..######..../.###.###..../.##...##..../.##...##..../..##.##...../...###....../............/............" },
            { "Bolt", "......###.../.....###..../....###...../...###....../..#######.../..#######.../......###.../.....###..../....###...../...##......./..##......../............" },
            { "Plug", "...#....#.../...#....#.../...#....#.../.##########./.#........#./.#........#./..#......#../...######.../.....##...../.....##...../.....##...../.....##....." },
            { "Fan", "............/............/............/............/............/.....##...../.....##...../............/............/............/............/............" },
            { "RAM stick", "............/............/############/#..........#/#.%.%.%.%..#/#.%.%.%.%..#/#.%.%.%.%..#/#..........#/############/.#.#.##.#.#./............/............" },
            { "Layers", ".....##...../...##..##.../.##......##./...##..##.../.....##...../.##......##./...##..##.../.....##...../.##......##./...##..##.../.....##...../............" },
            { "Stack", "..########../..#......#../..########../............/.##########./.#........#./.##########./............/############/#..........#/############/............" },
            { "Pie", "....####..../..##.#..##../.#...#....#./.#...#....#./#....#.....#/#....#######/#..........#/#..........#/.#........#./.#........#./..##....##../....####...." },
            { "Graphics card", "#.........../###########./#.........##/#..###....##/#.#...#.%%##/#.#...#.%%##/#..###....##/#.........../###########./#...####..../#.........../............" },
            { "Memory chip", "............/............/............/............/............/............/............/............/............/............/............/............" },
            { "Monitor", "############/#..........#/#..........#/#..........#/#..........#/#..........#/#..........#/#..........#/############/.....##...../...######.../............" },
            { "Drive", "............/.##########./.#........#./.##########./.#........#./.#......%.#./.##########./.#........#./.#......%.#./.##########./............/............" },
            { "Drive read", ".....##...../....####..../...##..##.../.....##...../.....##...../............/.##########./.#........#./.#......##.#/.#........#./.##########./............" },
            { "Drive write", ".....##...../.....##...../...##..##.../....####..../.....##...../............/.##########./.#........#./.#......##.#/.#........#./.##########./............" },
            { "List", "............/##.#######../##.#######../............/##.########./##.########./............/##.######.../##.######.../............/##.#########/##.#########" },
            { "Clock", "....####..../..##....##../.#........#./.#........#./#..........#/#..........#/#..........#/#..........#/.#........#./.#........#./..##....##../....####...." },
            { "Hourglass", "..########../..#......#../..#......#../...#....#.../....#..#..../.....##...../.....##...../....#..#..../...#....#.../..#......#../..#......#../..########.." },
            { "Pulse", "............/............/............/............/............/............/............/............/............/............/............/............" },
            { "Battery", "............/............/##########../#........#../#........###/#........###/#........###/#........###/#........#../##########../............/............" },
            { "Headphones", "............/...######.../..#......#../.#........#./.#........#./.#........#./###......###/###......###/###......###/###......###/............/............" },
            { "Mouse", "....####..../...#.##.#.../..#..##..#../..#..##..#../..########../..#......#../..#......#../..#......#../..#......#../...#....#.../....####..../............" },
            { "Keyboard", "............/............/############/#..........#/#.#.#.#.#..#/#..........#/#..#.#.#.#.#/#..........#/#..######..#/############/............/............" },
            { "Controller", "............/............/..###..###../.##########./###.#####.##/##...####.##/###.########/############/###......###/##........##/............/............" },
            { "Heart", "............/.###....###./#####..#####/############/############/.##########./..########../...######.../....####..../.....##...../............/............" },
            { "Star", ".....##...../.....##...../....####..../############/.##########./..########../...######.../..########../..###..###../.##......##./............/............" },
            { "Dot", "............/............/............/....####..../...######.../...######.../...######.../...######.../....####..../............/............/............" },
            { "Gear", "............/............/............/............/............/............/............/............/............/............/............/............" },
            { "Music", "....########/....########/....#......#/....#......#/....#......#/....#......#/....#......#/..###....###/.####...####/.####...####/..##.....##./............" },
        };

        public static IEnumerable<string> Names { get { return art.Keys; } }
        public static bool Has(string name) { return name != null && art.ContainsKey(name); }

        // Frame `frame` of an icon as 144 alpha values, row by row. Unknown names give a dot. Frame 0 is the resting picture.
        public static byte[] Frame(string name, int frame)
        {
            if (!Has(name)) name = "Dot";
            int f = ((frame % Frames) + Frames) % Frames;
            var p = new byte[Size * Size];
            var rows = art[name].Split('/');
            // Arrows bob above their base line, towards where they point first.
            int dy = name == "Upload" || name == "Download" ? new[] { 0, 0, -1, -1, 0, 0, 1, 1 }[f] : 0;
            if (name == "Download") dy = -dy;
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                {
                    char c = rows[y][x];
                    if (c != '#' && c != '%') continue;
                    Set(p, x, y < 9 ? y + dy : y, c == '#' ? Full : Half);
                }
            Animate(p, name, f);
            return p;
        }

        // A battery filled to `percent`, for Bluetooth devices.
        public static byte[] Battery(int percent)
        {
            var p = Frame("Battery", 0);
            for (int x = 2; x < 9; x++) for (int y = 4; y < 8; y++) Set(p, x, y, 0);
            int cells = (Math.Max(0, Math.Min(100, percent)) * 7 + 50) / 100;
            for (int x = 0; x < cells; x++) for (int y = 4; y < 8; y++) Set(p, 2 + x, y, Full);
            return p;
        }

        static void Set(byte[] p, int x, int y, byte a)
        {
            if (x >= 0 && y >= 0 && x < Size && y < Size) p[y * Size + x] = a;
        }

        static void Block(byte[] p, int x, int y, int w, int h, byte a)
        {
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) Set(p, x + i, y + j, a);
        }

        static void Animate(byte[] p, string name, int f)
        {
            switch (name)
            {
                case "Up / down":
                    Block(p, 3, 3 + (7 - f) % 6, 1, 1, Half); Block(p, 8, 3 + f % 6, 1, 1, Half); break;
                case "Signal":
                    for (int i = 0; i < 4; i++) if (i > (f / 2 + 3) % 4) for (int x = 1 + i * 3; x < 3 + i * 3; x++) for (int y = 0; y < Size; y++) if (p[y * Size + x] != 0) Set(p, x, y, Faint);
                    break;
                case "Wi-Fi":
                    if (f > 0) { int lit = (f / 2) % 4; for (int y = 0; y < (3 - lit) * 3; y++) for (int x = 0; x < Size; x++) if (p[y * Size + x] != 0) Set(p, x, y, Faint); }
                    break;
                case "Globe": Block(p, new[] { 2, 3, 5, 6, 8, 9, 6, 3 }[f], 2 + f % 4 * 2, 1, 1, Full); break;
                case "Chip":
                    for (int y = 4; y < 8; y++) for (int x = 4; x < 8; x++) Set(p, x, y, (x + y + f) % 3 == 0 ? Faint : f % 2 == 0 ? Full : Half);
                    break;
                case "Cores":
                {
                    var h = new[] { 3, 7, 5, 9, 4, 8, 6, 2 };
                    for (int i = 0; i < 4; i++) { int v = h[(f + i * 3) % 8]; Block(p, i * 3, 10 - v, 2, v, Full); }
                    break;
                }
                case "Gauge":
                {
                    var n = new[] { new[] { 2, 7 }, new[] { 3, 5 }, new[] { 5, 4 }, new[] { 8, 5 }, new[] { 9, 7 }, new[] { 8, 5 }, new[] { 5, 4 }, new[] { 3, 5 } }[f];
                    for (int i = 1; i <= 4; i++) Set(p, 5 + (n[0] - 5) * i / 4, 7 + (n[1] - 7) * i / 4, Full);
                    break;
                }
                case "Thermometer":
                {
                    int h = new[] { 2, 3, 4, 5, 6, 5, 4, 3 }[f];
                    Block(p, 4, 10 - h, 2, h, Full); Block(p, 2, 8, 6, 2, Full);
                    Set(p, 9, 2, f % 2 == 0 ? Full : Faint); Set(p, 10, 3, f % 2 == 0 ? Faint : Full);
                    break;
                }
                case "Flame":
                    if (f % 2 == 1) { Set(p, 4, 0, 0); Set(p, 6, 0, Full); Set(p, 2, 2, Half); Set(p, 8, 4, Half); }
                    break;
                case "Bolt": if (f == 2 || f == 4) for (int i = 0; i < p.Length; i++) if (p[i] != 0) p[i] = Half; break;
                case "Plug": Block(p, 3, 7 - f % 4, 6, f % 4, Half); break;
                case "Fan":
                    for (int i = 1; i < 5; i++)
                    {
                        if (f % 2 == 0)
                        {
                            Set(p, 5, 5 - i, Full); Set(p, 6, 6 + i, Full); Set(p, 5 - i, 6, Full); Set(p, 6 + i, 5, Full);
                            Set(p, 6, 5 - i, Half); Set(p, 5, 6 + i, Half); Set(p, 5 - i, 5, Half); Set(p, 6 + i, 6, Half);
                        }
                        else
                        {
                            Set(p, 5 - i, 5 - i, Full); Set(p, 6 + i, 6 + i, Full); Set(p, 5 - i, 6 + i, Full); Set(p, 6 + i, 5 - i, Full);
                        }
                    }
                    break;
                case "RAM stick": Block(p, 2 + f % 4 * 2, 4, 1, 3, Full); break;
                case "Layers": { int y = f % 3 * 3; Block(p, 5, y + 1, 2, 3, Half); break; }
                case "Stack": Block(p, 2, new[] { 9, 5, 1 }[f % 3], f % 3 == 2 ? 6 : 8, 1, Full); break;
                case "Pie":
                    for (int y = 1; y < 6; y++) for (int x = 6; x < 11; x++) if ((x - 5) * (x - 5) + (6 - y) * (6 - y) <= 20 && (x + y + f) % 4 < 2) Set(p, x, y, Half);
                    break;
                case "Graphics card":
                {
                    var r = new[] { new[] { 4, 4 }, new[] { 5, 5 }, new[] { 4, 6 }, new[] { 3, 5 } }[f % 4];
                    Set(p, r[0], r[1], Full); Set(p, 8 - r[0], 10 - r[1], Full); Set(p, 4, 5, Full);
                    break;
                }
                case "Memory chip":
                    for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) Block(p, 1 + i * 4, 1 + j * 4, 2, 2, f == 0 || j * 3 + i <= f ? Full : Faint);
                    break;
                case "Monitor":
                {
                    var h = new[] { 2, 4, 3, 5, 1, 4 };
                    for (int i = 0; i < 6; i++) { int v = (h[i] + f) % 5 + 1; Block(p, 3 + i, 7 - v, 1, v, Full); }
                    break;
                }
                case "Drive": Set(p, 8, 5, f % 2 == 0 ? Full : Faint); Set(p, 8, 8, f % 3 == 0 ? Faint : Full); Set(p, 2 + f % 5, 5, Half); break;
                case "Drive read": case "Drive write": if (f % 2 == 1) Block(p, 8, 8, 2, 1, Faint); if (f % 4 > 1) for (int y = 0; y < 5; y++) for (int x = 0; x < Size; x++) if (p[y * Size + x] != 0) Set(p, x, y, Half); break;
                case "List": if (f > 0) Block(p, 0, (f % 4) * 3 + 1, 2, 2, Faint); break;
                case "Clock":
                {
                    var h = new[] { new[] { 0, -1 }, new[] { 1, -1 }, new[] { 1, 0 }, new[] { 1, 1 }, new[] { 0, 1 }, new[] { -1, 1 }, new[] { -1, 0 }, new[] { -1, -1 } }[f];
                    for (int i = 0; i <= 3; i++) Set(p, 5 + h[0] * i + (h[0] > 0 ? 1 : 0), 5 + h[1] * i + (h[1] > 0 ? 1 : 0), Full);
                    Block(p, 5, 5, 2, 2, Full);
                    break;
                }
                case "Hourglass":
                {
                    int left = 4 - f / 2; // sand above runs out as the pile below grows
                    if (left > 2) Block(p, 3, 2, 6, 1, Full);
                    if (left > 1) Block(p, 4, 3, 4, 1, Full);
                    if (left > 0) Block(p, 5, 4, 2, 1, Full);
                    Set(p, 5 + f % 2, 6 + f % 3, Half);
                    if (left < 4) Block(p, 3, 10, 6, 1, Full);
                    if (left < 3) Block(p, 4, 9, 4, 1, Full);
                    if (left < 2) Block(p, 5, 8, 2, 1, Full);
                    break;
                }
                case "Pulse":
                {
                    var w = new[] { 6, 6, 6, 5, 2, 4, 10, 7, 6, 6, 6, 6 };
                    for (int x = 0; x < Size; x++)
                    {
                        int a = w[(x + f * 3 / 2) % Size], b = w[(x + f * 3 / 2 + 1) % Size];
                        for (int y = Math.Min(a, b); y <= Math.Max(a, b); y++) Set(p, x, y, x > 8 ? Full : Half);
                    }
                    break;
                }
                case "Battery": Block(p, 2, 4, 4, 4, Full); Block(p, 6, 4, 1, 4, f % 4 < 2 ? Full : Faint); break;
                case "Headphones": if (f % 2 == 1) { Set(p, 0, 7, 0); Set(p, 0, 8, 0); Set(p, 11, 7, 0); Set(p, 11, 8, 0); } break;
                case "Mouse": if (f % 4 > 1) Block(p, 5, 1, 2, 3, Half); break;
                case "Keyboard": if (f > 0) Block(p, new[] { 2, 4, 6, 8, 3, 5, 7 }[f - 1], f < 5 ? 4 : 6, 1, 1, Faint); break;
                case "Controller": if (f % 2 == 1) Set(p, f % 4 == 1 ? 9 : 4, 4, Full); break;
                case "Heart": if (f == 2 || f == 4) for (int i = 0; i < p.Length; i++) if (p[i] != 0) p[i] = Half; break;
                case "Star": if (f % 2 == 1) { Set(p, 1, 1, Full); Set(p, 10, 8, Half); } else if (f > 0) { Set(p, 10, 1, Full); Set(p, 1, 8, Half); } break;
                case "Dot": if (f % 4 > 1) { Block(p, 4, 3, 4, 6, Full); Block(p, 3, 4, 6, 4, Full); Block(p, 5, 5, 2, 2, Half); } break;
                case "Gear":
                    Block(p, 3, 3, 6, 6, Full); Block(p, 5, 5, 2, 2, 0);
                    if (f % 2 == 0) { Block(p, 5, 1, 2, 2, Full); Block(p, 5, 9, 2, 2, Full); Block(p, 1, 5, 2, 2, Full); Block(p, 9, 5, 2, 2, Full); }
                    else { Block(p, 2, 2, 2, 2, Full); Block(p, 8, 2, 2, 2, Full); Block(p, 2, 8, 2, 2, Full); Block(p, 8, 8, 2, 2, Full); }
                    break;
                case "Music": if (f % 4 > 1) Block(p, 6, 2, 5, 1, Half); break;
            }
        }

        // The pixel tray icons, in Settings order after the classic chip.
        public static readonly string[] TrayNames = { "Prompt and cursor", "Pixel chip", "Load bars" };

        public static byte[] Tray(int design, int frame)
        {
            int f = ((frame % Frames) + Frames) % Frames;
            var p = new byte[Size * Size];
            if (design == 1) // chip with a bolt that flashes
            {
                p = Frame("Chip", 0);
                for (int y = 4; y < 8; y++) for (int x = 4; x < 8; x++) Set(p, x, y, 0);
                byte a = f < 6 ? Full : Half;
                Block(p, 6, 3, 1, 1, a); Block(p, 5, 4, 1, 1, a); Block(p, 4, 5, 4, 1, a); Block(p, 6, 6, 1, 1, a); Block(p, 5, 7, 1, 1, a); Block(p, 4, 8, 1, 1, a);
                return p;
            }
            Block(p, 1, 0, 10, 1, Half); Block(p, 1, 11, 10, 1, Half); Block(p, 0, 1, 1, 10, Half); Block(p, 11, 1, 1, 10, Half);
            if (design == 2)
            {
                var h = new[] { 2, 5, 3, 7, 4, 6, 8, 3 };
                for (int i = 0; i < 8; i++) { int v = h[(i + f) % 8]; Block(p, 2 + i, 10 - v, 1, v, Full); }
            }
            else
            {
                foreach (var at in new[] { new[] { 2, 3 }, new[] { 3, 4 }, new[] { 4, 5 }, new[] { 3, 6 }, new[] { 2, 7 } }) Block(p, at[0], at[1], 2, 1, Full);
                if (f < 4) Block(p, 6, 8, 4, 1, Full);
            }
            return p;
        }
    }
}
