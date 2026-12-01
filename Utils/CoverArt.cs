using System.Globalization;
using System.Text;

namespace AuroraCms.Utils;

public static class CoverArt
{
    private static int _counter;
    private const int Motifs = 24;

    private static string F(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public static string Prefix(string? slug) => slug switch
    {
        "technology" => "TEC",
        "design" => "DSG",
        "business" => "BIZ",
        "lifestyle" => "LIF",
        "science" => "SCI",
        _ => "GEN"
    };

    public static string FileId(string? slug, int postId, DateTime createdAt)
        => $"{Prefix(slug)}-{createdAt.Year}-{postId:000}";

    private static double BaseHue(string? slug) => slug switch
    {
        "technology" => 350,
        "design" => 285,
        "business" => 140,
        "lifestyle" => 330,
        "science" => 25,
        _ => 215
    };

    private static string Hsl(double h, double s, double l)
    {
        h = ((h % 360) + 360) % 360 / 360.0;
        s /= 100; l /= 100;
        double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
        double p = 2 * l - q;
        double R(double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6) return p + (q - p) * 6 * t;
            if (t < 0.5) return q;
            if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
            return p;
        }
        int r = (int)Math.Round(R(h + 1.0 / 3) * 255);
        int g = (int)Math.Round(R(h) * 255);
        int b = (int)Math.Round(R(h - 1.0 / 3) * 255);
        return $"#{r:x2}{g:x2}{b:x2}";
    }

    private static int Stable(string s)
    {
        var h = 17;
        foreach (var c in s) h = h * 31 + c;
        return h & 0x7fffffff;
    }

    private static void L(StringBuilder sb, double x1, double y1, double x2, double y2, string stroke, double op, double w, bool glow = false)
        => sb.Append($"<line{(glow ? " class=\"ca-glow\"" : "")} x1=\"{F(x1)}\" y1=\"{F(y1)}\" x2=\"{F(x2)}\" y2=\"{F(y2)}\" stroke=\"{stroke}\" stroke-opacity=\"{F(op)}\" stroke-width=\"{F(w)}\" stroke-linecap=\"round\"/>");

    private static void C(StringBuilder sb, double x, double y, double r, string fill, double op = 1, bool glow = false)
        => sb.Append($"<circle{(glow ? " class=\"ca-glow\"" : "")} cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"{fill}\" fill-opacity=\"{F(op)}\"/>");

    private static void Ring(StringBuilder sb, double x, double y, double r, string stroke, double op, double w = 1)
        => sb.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"none\" stroke=\"{stroke}\" stroke-opacity=\"{F(op)}\" stroke-width=\"{F(w)}\"/>");

    private static void Path(StringBuilder sb, string d, string stroke, double op, double w, bool glow = false, string fill = "none")
        => sb.Append($"<path{(glow ? " class=\"ca-glow\"" : "")} d=\"{d}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-opacity=\"{F(op)}\" stroke-width=\"{F(w)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");

    public static string Render(string? slug, int seed)
    {
        var id = "ca" + Interlocked.Increment(ref _counter);
        var rnd = new Random(seed * 7919 + Stable(slug ?? "x"));

        var hue = BaseHue(slug) + ((seed * 47) % 90) - 45;
        var main = Hsl(hue, 88, 60);
        var soft = Hsl(hue + 40 + (seed * 13) % 50, 78, 56);
        var motif = (seed * 7) % Motifs;

        var sb = new StringBuilder();
        sb.Append($"<svg class=\"cover-art\" style=\"--glow:{main}\" viewBox=\"0 0 400 240\" preserveAspectRatio=\"xMidYMid slice\" xmlns=\"http://www.w3.org/2000/svg\" aria-hidden=\"true\">");
        sb.Append($"<defs><radialGradient id=\"{id}g\" cx=\"{F(20 + rnd.Next(60))}%\" cy=\"{F(25 + rnd.Next(50))}%\" r=\"70%\">");
        sb.Append($"<stop offset=\"0\" stop-color=\"{main}\" stop-opacity=\"0.30\"/><stop offset=\"1\" stop-color=\"{main}\" stop-opacity=\"0\"/></radialGradient>");
        sb.Append($"<linearGradient id=\"{id}l\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"{soft}\"/><stop offset=\"1\" stop-color=\"{main}\"/></linearGradient>");
        sb.Append($"<linearGradient id=\"{id}a\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{main}\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"{main}\" stop-opacity=\"0\"/></linearGradient></defs>");
        sb.Append($"<rect width=\"400\" height=\"240\" fill=\"#07080a\"/><rect width=\"400\" height=\"240\" fill=\"url(#{id}g)\"/>");

        var flip = (seed / Motifs) % 2 == 1;
        if (flip) sb.Append("<g transform=\"translate(400 0) scale(-1 1)\">");

        switch (motif)
        {
            case 0: Neural(sb, rnd, main); break;
            case 1: Waves(sb, rnd, id); break;
            case 2: Growth(sb, rnd, id, main); break;
            case 3: Orbits(sb, rnd, main, soft); break;
            case 4: Helix(sb, rnd, main, soft); break;
            case 5: Dots(sb, rnd, main); break;
            case 6: Radar(sb, rnd, main); break;
            case 7: Circuit(sb, rnd, main, soft); break;
            case 8: Constellation(sb, rnd, main); break;
            case 9: HexGrid(sb, rnd, main, soft); break;
            case 10: Bars(sb, rnd, id, main); break;
            case 11: Contours(sb, rnd, main, soft); break;
            case 12: Tunnel(sb, rnd, id, main); break;
            case 13: Waveform(sb, rnd, main, soft); break;
            case 14: Spiral(sb, rnd, main, soft); break;
            case 15: Lissajous(sb, rnd, main, soft); break;
            case 16: Bokeh(sb, rnd, main, soft); break;
            case 17: CodeLines(sb, rnd, main); break;
            case 18: Candles(sb, rnd, main, soft); break;
            case 19: DotRain(sb, rnd, main); break;
            case 20: Hubs(sb, rnd, main, soft); break;
            case 21: Scatter(sb, rnd, main, soft); break;
            case 22: Burst(sb, rnd, id, main); break;
            default: Triangles(sb, rnd, main, soft); break;
        }

        if (flip) sb.Append("</g>");
        sb.Append("</svg>");
        return sb.ToString();
    }

    // ---- 0 ----
    private static void Neural(StringBuilder sb, Random r, string main)
    {
        int[] counts = { 4 + r.Next(3), 6 + r.Next(3), 6 + r.Next(3), 3 + r.Next(3) };
        double[] xs = { 55, 150, 250, 345 };
        var pts = new List<List<(double x, double y)>>();
        for (int l = 0; l < counts.Length; l++)
        {
            var col = new List<(double x, double y)>();
            for (int i = 0; i < counts[l]; i++)
                col.Add((xs[l] + r.Next(-10, 11), 28 + (184.0 / (counts[l] - 1)) * i + r.Next(-8, 9)));
            pts.Add(col);
        }
        for (int l = 0; l < pts.Count - 1; l++)
            foreach (var a in pts[l])
                foreach (var b in pts[l + 1])
                    L(sb, a.x, a.y, b.x, b.y, "#ffffff", 0.07, 0.6);
        var path = pts.Select(c => c[r.Next(c.Count)]).ToList();
        var d = string.Join(" ", path.Select((p, i) => (i == 0 ? "M" : "L") + F(p.x) + " " + F(p.y)));
        Path(sb, d, main, 1, 1.8, true);
        foreach (var col in pts)
            foreach (var p in col)
                Ring(sb, p.x, p.y, 3, "#ffffff", 0.45);
        foreach (var p in path) C(sb, p.x, p.y, 4.6, main, 1, true);
    }

    // ---- 1 ----
    private static void Waves(StringBuilder sb, Random r, string id)
    {
        var phase = r.NextDouble() * 6;
        var count = 5 + r.Next(4);
        for (int w = 0; w < count; w++)
        {
            var amp = 22 + w * 6 + r.Next(0, 10);
            var yBase = 60 + w * (130.0 / count) + 10;
            var sbp = new StringBuilder();
            for (int x = 0; x <= 400; x += 10)
            {
                var y = yBase + amp * Math.Sin(x / (40.0 + w * 6 + r.Next(0, 3)) + phase + w * 0.55) * 0.55;
                sbp.Append(x == 0 ? "M" : "L").Append(F(x)).Append(' ').Append(F(y)).Append(' ');
            }
            Path(sb, sbp.ToString(), $"url(#{id}l)", 0.25 + w * 0.1, w == count / 2 ? 2.2 : 1.2, w == count / 2);
        }
    }

    // ---- 2 ----
    private static void Growth(StringBuilder sb, Random r, string id, string main)
    {
        for (int g = 0; g < 5; g++) L(sb, 0, 40 + g * 40, 400, 40 + g * 40, "#ffffff", 0.05, 1);
        var n = 7 + r.Next(4);
        var pts = new List<(double x, double y)>();
        for (int i = 0; i < n; i++)
        {
            var t = i / (double)(n - 1);
            pts.Add((28 + t * 344, 195 - t * (90 + r.Next(50)) + r.Next(-22, 23)));
        }
        var line = string.Join(" ", pts.Select((p, i) => (i == 0 ? "M" : "L") + F(p.x) + " " + F(p.y)));
        sb.Append($"<path d=\"{line} L372 240 L28 240 Z\" fill=\"url(#{id}a)\"/>");
        Path(sb, line, main, 1, 1.9, true);
        foreach (var p in pts) { C(sb, p.x, p.y, 3.4, "#07080a"); Ring(sb, p.x, p.y, 3.4, main, 1, 1.4); }
        var last = pts[^1];
        C(sb, last.x, last.y, 6, main, 1, true);
        Ring(sb, last.x, last.y, 12, main, 0.4);
    }

    // ---- 3 ----
    private static void Orbits(StringBuilder sb, Random r, string main, string soft)
    {
        var cx = 200 + r.Next(-40, 41);
        var cy = 120 + r.Next(-15, 16);
        var n = 4 + r.Next(3);
        for (int i = 1; i <= n; i++)
            sb.Append($"<ellipse cx=\"{cx}\" cy=\"{cy}\" rx=\"{i * 32}\" ry=\"{i * 20}\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.09\" transform=\"rotate({r.Next(-25, 25)} {cx} {cy})\"/>");
        C(sb, cx, cy, 9, main, 1, true);
        for (int i = 1; i <= n; i++)
        {
            var ang = r.NextDouble() * Math.PI * 2;
            C(sb, cx + Math.Cos(ang) * i * 32, cy + Math.Sin(ang) * i * 20, 3 + i % 3, i % 2 == 0 ? main : soft, 1, i % 2 == 0);
        }
    }

    // ---- 4 ----
    private static void Helix(StringBuilder sb, Random r, string main, string soft)
    {
        var ph = r.NextDouble() * 6;
        var freq = 20 + r.Next(18);
        var amp = 40 + r.Next(30);
        var tilt = (r.NextDouble() - 0.5) * 50;
        var a = new StringBuilder();
        var b = new StringBuilder();
        for (int x = 20; x <= 380; x += 6)
        {
            var yc = 120 + (x - 200) / 360.0 * tilt;
            var s = Math.Sin(x / (double)freq + ph) * amp;
            a.Append(x == 20 ? "M" : "L").Append(F(x)).Append(' ').Append(F(yc + s)).Append(' ');
            b.Append(x == 20 ? "M" : "L").Append(F(x)).Append(' ').Append(F(yc - s)).Append(' ');
            if ((x - 20) % 18 == 0)
            {
                L(sb, x, yc + s, x, yc - s, "#ffffff", 0.14, 1);
                C(sb, x, yc + s, 2.6, main); C(sb, x, yc - s, 2.6, soft);
            }
        }
        Path(sb, a.ToString(), main, 1, 1.8, true);
        Path(sb, b.ToString(), soft, 0.8, 1.6);
    }

    // ---- 5 ----
    private static void Dots(StringBuilder sb, Random r, string main)
    {
        var gx = 24 + r.Next(14);
        var gy = 22 + r.Next(12);
        for (int x = 30; x < 400; x += gx)
            for (int y = 30; y < 240; y += gy)
                C(sb, x, y, 1.8, "#ffffff", 0.22);
        for (int i = 0; i < 7; i++)
            C(sb, 30 + gx * r.Next(0, 360 / gx), 30 + gy * r.Next(0, 200 / gy), 4, main, 1, true);
    }

    // ---- 6 radar ----
    private static void Radar(StringBuilder sb, Random r, string main)
    {
        double cx = 200 + r.Next(-30, 31), cy = 120;
        for (int i = 1; i <= 4; i++) Ring(sb, cx, cy, i * 32, "#ffffff", 0.1);
        L(sb, cx - 140, cy, cx + 140, cy, "#ffffff", 0.1, 1);
        L(sb, cx, cy - 110, cx, cy + 110, "#ffffff", 0.1, 1);
        var a0 = r.NextDouble() * Math.PI * 2;
        var a1 = a0 + 0.9;
        var rad = 128;
        sb.Append($"<path d=\"M{F(cx)} {F(cy)} L{F(cx + Math.Cos(a0) * rad)} {F(cy + Math.Sin(a0) * rad)} A{rad} {rad} 0 0 1 {F(cx + Math.Cos(a1) * rad)} {F(cy + Math.Sin(a1) * rad)} Z\" fill=\"{main}\" fill-opacity=\"0.22\"/>");
        L(sb, cx, cy, cx + Math.Cos(a1) * rad, cy + Math.Sin(a1) * rad, main, 1, 1.6, true);
        for (int i = 0; i < 6; i++)
        {
            var a = r.NextDouble() * Math.PI * 2; var d = 20 + r.NextDouble() * 105;
            C(sb, cx + Math.Cos(a) * d, cy + Math.Sin(a) * d, 3 + r.Next(3), main, 1, true);
        }
    }

    // ---- 7 circuit ----
    private static void Circuit(StringBuilder sb, Random r, string main, string soft)
    {
        for (int i = 0; i < 10; i++)
        {
            double x = r.Next(1, 6) * 20, y = 20 + i * 20 + r.Next(-4, 5);
            var d = new StringBuilder($"M{F(x)} {F(y)}");
            C(sb, x, y, 2.6, "#07080a"); Ring(sb, x, y, 2.6, "#ffffff", 0.5);
            for (int s = 0; s < 3; s++)
            {
                x += r.Next(30, 110);
                d.Append($" L{F(x)} {F(y)}");
                y += r.Next(-30, 31);
                d.Append($" L{F(x + 14)} {F(y)}");
                x += 14;
            }
            var hot = i % 4 == 1;
            Path(sb, d.ToString(), hot ? main : "#ffffff", hot ? 1 : 0.16, hot ? 1.6 : 1, hot);
            C(sb, x, y, hot ? 4 : 2.6, hot ? main : soft, hot ? 1 : 0.7, hot);
        }
    }

    // ---- 8 constellation ----
    private static void Constellation(StringBuilder sb, Random r, string main)
    {
        var st = new List<(double x, double y)>();
        for (int i = 0; i < 24; i++) st.Add((15 + r.NextDouble() * 370, 15 + r.NextDouble() * 210));
        for (int i = 0; i < st.Count; i++)
        {
            var near = st.Select((p, j) => (p, j, d: Math.Pow(p.x - st[i].x, 2) + Math.Pow(p.y - st[i].y, 2)))
                         .Where(t => t.j != i).OrderBy(t => t.d).Take(2);
            foreach (var n in near) L(sb, st[i].x, st[i].y, n.p.x, n.p.y, "#ffffff", 0.13, 0.7);
        }
        foreach (var p in st) C(sb, p.x, p.y, 1.5 + r.NextDouble() * 1.8, "#ffffff", 0.75);
        var hl = st.OrderBy(_ => r.Next()).Take(5).OrderBy(p => p.x).ToList();
        for (int i = 0; i < hl.Count - 1; i++) L(sb, hl[i].x, hl[i].y, hl[i + 1].x, hl[i + 1].y, main, 1, 1.6, true);
        foreach (var p in hl) C(sb, p.x, p.y, 4, main, 1, true);
    }

    // ---- 9 hex ----
    private static void HexGrid(StringBuilder sb, Random r, string main, string soft)
    {
        double rad = 24, w = Math.Sqrt(3) * rad;
        for (int row = -1; row < 8; row++)
            for (int col = -1; col < 8; col++)
            {
                var cx = col * w + (row % 2 == 0 ? 0 : w / 2) + 10;
                var cy = row * rad * 1.5 + 10;
                var pts = string.Join(" ", Enumerable.Range(0, 6).Select(k =>
                {
                    var a = Math.PI / 180 * (60 * k - 30);
                    return F(cx + rad * Math.Cos(a)) + "," + F(cy + rad * Math.Sin(a));
                }));
                var roll = r.Next(14);
                if (roll == 0) sb.Append($"<polygon points=\"{pts}\" fill=\"{main}\" fill-opacity=\"0.4\" stroke=\"{main}\" stroke-width=\"1.2\" class=\"ca-glow\"/>");
                else if (roll == 1) sb.Append($"<polygon points=\"{pts}\" fill=\"{soft}\" fill-opacity=\"0.16\" stroke=\"{soft}\" stroke-opacity=\"0.6\"/>");
                else sb.Append($"<polygon points=\"{pts}\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.08\"/>");
            }
    }

    // ---- 10 bars ----
    private static void Bars(StringBuilder sb, Random r, string id, string main)
    {
        var n = 14 + r.Next(14);
        var bw = 360.0 / n;
        for (int i = 0; i < n; i++)
        {
            var h = 25 + r.Next(150);
            var x = 20 + i * bw;
            sb.Append($"<rect x=\"{F(x)}\" y=\"{F(210 - h)}\" width=\"{F(bw * 0.62)}\" height=\"{h}\" fill=\"url(#{id}l)\" fill-opacity=\"0.55\" rx=\"1.5\"/>");
            if (r.Next(5) == 0)
                sb.Append($"<rect class=\"ca-glow\" x=\"{F(x)}\" y=\"{F(206 - h)}\" width=\"{F(bw * 0.62)}\" height=\"3\" fill=\"{main}\"/>");
        }
        L(sb, 14, 212, 386, 212, "#ffffff", 0.2, 1);
    }

    // ---- 11 contours ----
    private static void Contours(StringBuilder sb, Random r, string main, string soft)
    {
        double cx = 140 + r.Next(120), cy = 90 + r.Next(60);
        var k1 = 2 + r.Next(3); var k2 = 3 + r.Next(3); var ph = r.NextDouble() * 6;
        for (int i = 1; i <= 9; i++)
        {
            var d = new StringBuilder();
            for (int a = 0; a <= 360; a += 10)
            {
                var ang = a * Math.PI / 180;
                var rr = i * 16 * (1 + 0.16 * Math.Sin(k1 * ang + ph) + 0.1 * Math.Sin(k2 * ang + i * 0.3));
                d.Append(a == 0 ? "M" : "L").Append(F(cx + rr * 1.35 * Math.Cos(ang))).Append(' ').Append(F(cy + rr * 0.9 * Math.Sin(ang))).Append(' ');
            }
            d.Append('Z');
            Path(sb, d.ToString(), i == 5 ? main : (i % 2 == 0 ? soft : "#ffffff"), i == 5 ? 1 : 0.22, i == 5 ? 1.8 : 1, i == 5);
        }
    }

    // ---- 12 tunnel ----
    private static void Tunnel(StringBuilder sb, Random r, string id, string main)
    {
        var rot = 4 + r.Next(8);
        for (int i = 0; i < 10; i++)
        {
            var s = 190 - i * 18;
            sb.Append($"<rect x=\"{F(200 - s / 2)}\" y=\"{F(120 - s / 2 * 0.62)}\" width=\"{F(s)}\" height=\"{F(s * 0.62)}\" fill=\"none\" stroke=\"{(i == 6 ? main : $"url(#{id}l)")}\" stroke-opacity=\"{F(i == 6 ? 1 : 0.2 + i * 0.05)}\" stroke-width=\"{(i == 6 ? "2" : "1")}\" transform=\"rotate({i * rot} 200 120)\"{(i == 6 ? " class=\"ca-glow\"" : "")}/>");
        }
        C(sb, 200, 120, 4, main, 1, true);
    }

    // ---- 13 waveform ----
    private static void Waveform(StringBuilder sb, Random r, string main, string soft)
    {
        var ph = r.NextDouble() * 6;
        for (int i = 0; i < 64; i++)
        {
            var x = 20 + i * 5.7;
            var env = 0.35 + 0.65 * Math.Abs(Math.Sin(i / 9.0 + ph));
            var h = (10 + r.Next(70)) * env;
            L(sb, x, 120 - h, x, 120 + h, i % 7 == 0 ? main : (i % 2 == 0 ? soft : "#ffffff"), i % 7 == 0 ? 1 : 0.45, 2.4, i % 7 == 0);
        }
    }

    // ---- 14 spiral ----
    private static void Spiral(StringBuilder sb, Random r, string main, string soft)
    {
        double cx = 170 + r.Next(60), cy = 120;
        var c = 8.5 + r.NextDouble() * 2;
        for (int i = 1; i < 190; i++)
        {
            var ang = i * 2.39996 + r.NextDouble() * 0.04;
            var rad = c * Math.Sqrt(i);
            var x = cx + rad * Math.Cos(ang); var y = cy + rad * 0.8 * Math.Sin(ang);
            var big = i % 23 == 0;
            C(sb, x, y, big ? 3.6 : 1 + i / 120.0, big ? main : (i % 2 == 0 ? soft : "#ffffff"), big ? 1 : 0.6, big);
        }
    }

    // ---- 15 lissajous ----
    private static void Lissajous(StringBuilder sb, Random r, string main, string soft)
    {
        int a = 2 + r.Next(3), b = 3 + r.Next(3); var ph = r.NextDouble() * 3;
        for (int k = 0; k < 2; k++)
        {
            var d = new StringBuilder();
            for (int i = 0; i <= 240; i++)
            {
                var t = i / 240.0 * Math.PI * 2;
                d.Append(i == 0 ? "M" : "L").Append(F(200 + (k == 0 ? 150 : 120) * Math.Sin(a * t + ph + k))).Append(' ').Append(F(120 + (k == 0 ? 85 : 68) * Math.Sin(b * t))).Append(' ');
            }
            Path(sb, d.ToString(), k == 0 ? main : soft, k == 0 ? 1 : 0.6, k == 0 ? 1.7 : 1.2, k == 0);
        }
    }

    // ---- 16 bokeh ----
    private static void Bokeh(StringBuilder sb, Random r, string main, string soft)
    {
        for (int i = 0; i < 16; i++)
        {
            var x = 20 + r.NextDouble() * 360; var y = 15 + r.NextDouble() * 210; var rad = 8 + r.NextDouble() * 38;
            C(sb, x, y, rad, i % 3 == 0 ? soft : main, 0.08 + r.NextDouble() * 0.2);
            Ring(sb, x, y, rad, "#ffffff", 0.14);
        }
        for (int i = 0; i < 5; i++) C(sb, 30 + r.NextDouble() * 340, 20 + r.NextDouble() * 200, 3, main, 1, true);
    }

    // ---- 17 code lines ----
    private static void CodeLines(StringBuilder sb, Random r, string main)
    {
        var cursorY = 0.0; var cursorX = 0.0;
        for (int i = 0; i < 12; i++)
        {
            double y = 24 + i * 17, x = 30 + r.Next(0, 4) * 16;
            var segs = 2 + r.Next(4);
            for (int s = 0; s < segs; s++)
            {
                var w = 14 + r.Next(70);
                var hot = r.Next(7) == 0;
                sb.Append($"<rect{(hot ? " class=\"ca-glow\"" : "")} x=\"{F(x)}\" y=\"{F(y)}\" width=\"{w}\" height=\"7\" rx=\"3\" fill=\"{(hot ? main : "#ffffff")}\" fill-opacity=\"{(hot ? "0.95" : "0.17")}\"/>");
                x += w + 8;
            }
            cursorY = y; cursorX = x;
        }
        sb.Append($"<rect class=\"ca-glow\" x=\"{F(cursorX)}\" y=\"{F(cursorY - 1)}\" width=\"8\" height=\"10\" fill=\"{main}\"/>");
    }

    // ---- 18 candles ----
    private static void Candles(StringBuilder sb, Random r, string main, string soft)
    {
        double price = 140; var n = 20;
        for (int i = 0; i < n; i++)
        {
            var open = price; var close = price + r.Next(-26, 24); price = close;
            var hi = Math.Min(open, close) - r.Next(4, 16); var lo = Math.Max(open, close) + r.Next(4, 16);
            var up = close < open;
            var col = up ? main : soft;
            var x = 22 + i * 18;
            L(sb, x, hi, x, lo, col, 0.8, 1.2);
            sb.Append($"<rect x=\"{x - 4}\" y=\"{F(Math.Min(open, close))}\" width=\"8\" height=\"{F(Math.Max(3, Math.Abs(open - close)))}\" fill=\"{col}\" fill-opacity=\"{(up ? "0.9" : "0.45")}\" rx=\"1\"/>");
        }
    }

    // ---- 19 dot rain ----
    private static void DotRain(StringBuilder sb, Random r, string main)
    {
        for (int c = 0; c < 28; c++)
        {
            var x = 16 + c * 13.4;
            var len = 3 + r.Next(11); var top = r.Next(0, 120);
            for (int k = 0; k < len; k++)
                C(sb, x, top + k * 12, 1.8, "#ffffff", 0.08 + 0.35 * (k / (double)len));
            C(sb, x, top + len * 12, 3.2, main, 1, r.Next(3) == 0);
        }
    }

    // ---- 20 hubs ----
    private static void Hubs(StringBuilder sb, Random r, string main, string soft)
    {
        var hubs = new List<(double x, double y)>();
        for (int h = 0; h < 3; h++) hubs.Add((70 + h * 130 + r.Next(-20, 21), 70 + r.Next(0, 100)));
        for (int h = 0; h < hubs.Count - 1; h++) L(sb, hubs[h].x, hubs[h].y, hubs[h + 1].x, hubs[h + 1].y, main, 0.9, 1.5, true);
        foreach (var hb in hubs)
        {
            var n = 5 + r.Next(4);
            for (int i = 0; i < n; i++)
            {
                var a = r.NextDouble() * Math.PI * 2; var d = 28 + r.NextDouble() * 40;
                var x = hb.x + Math.Cos(a) * d; var y = hb.y + Math.Sin(a) * d * 0.9;
                L(sb, hb.x, hb.y, x, y, "#ffffff", 0.18, 0.8);
                C(sb, x, y, 3.2, "#07080a"); Ring(sb, x, y, 3.2, soft, 0.9, 1.2);
            }
            C(sb, hb.x, hb.y, 7, main, 1, true);
            Ring(sb, hb.x, hb.y, 13, main, 0.35);
        }
    }

    // ---- 21 scatter ----
    private static void Scatter(StringBuilder sb, Random r, string main, string soft)
    {
        L(sb, 24, 20, 24, 215, "#ffffff", 0.2, 1);
        L(sb, 24, 215, 385, 215, "#ffffff", 0.2, 1);
        for (int g = 1; g < 6; g++) L(sb, 24 + g * 60, 20, 24 + g * 60, 215, "#ffffff", 0.04, 1);
        var cols = new[] { main, soft, "#ffffff" };
        for (int k = 0; k < 3; k++)
        {
            double cx = 80 + r.Next(240), cy = 50 + r.Next(130);
            for (int i = 0; i < 24; i++)
                C(sb, cx + (r.NextDouble() + r.NextDouble() - 1) * 60, cy + (r.NextDouble() + r.NextDouble() - 1) * 45, 2 + r.NextDouble() * 2, cols[k], k == 2 ? 0.55 : 0.9, k == 0 && i % 4 == 0);
            Ring(sb, cx, cy, 52, cols[k], 0.25);
        }
    }

    // ---- 22 burst ----
    private static void Burst(StringBuilder sb, Random r, string id, string main)
    {
        double cx = 200 + r.Next(-40, 41), cy = 120;
        for (int i = 0; i < 56; i++)
        {
            var a = i / 56.0 * Math.PI * 2;
            var r1 = 22; var r2 = 40 + r.Next(95);
            var hot = i % 9 == 0;
            L(sb, cx + Math.Cos(a) * r1, cy + Math.Sin(a) * r1 * 0.8, cx + Math.Cos(a) * r2, cy + Math.Sin(a) * r2 * 0.8, hot ? main : "#ffffff", hot ? 1 : 0.2, hot ? 2.4 : 1.1, hot);
        }
        Ring(sb, cx, cy, 20, main, 0.9, 1.5);
        C(sb, cx, cy, 6, main, 1, true);
    }

    // ---- 23 triangles ----
    private static void Triangles(StringBuilder sb, Random r, string main, string soft)
    {
        for (int row = 0; row < 6; row++)
            for (int col = 0; col < 11; col++)
            {
                double x = col * 40 - 10, y = row * 40;
                var up = $"{F(x)},{F(y + 40)} {F(x + 20)},{F(y)} {F(x + 40)},{F(y + 40)}";
                var down = $"{F(x + 20)},{F(y)} {F(x + 60)},{F(y)} {F(x + 40)},{F(y + 40)}";
                foreach (var t in new[] { up, down })
                {
                    var roll = r.Next(11);
                    if (roll == 0) sb.Append($"<polygon points=\"{t}\" fill=\"{main}\" fill-opacity=\"0.4\" stroke=\"{main}\" class=\"ca-glow\"/>");
                    else if (roll == 1) sb.Append($"<polygon points=\"{t}\" fill=\"{soft}\" fill-opacity=\"0.17\" stroke=\"{soft}\" stroke-opacity=\"0.5\"/>");
                    else sb.Append($"<polygon points=\"{t}\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.07\"/>");
                }
            }
    }
}
