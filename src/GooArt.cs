using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Stillpoint
{
    static class GooArt
    {
        const int Grid = 12;
        const float IconFps = 5, BoilFps = 8;

        static readonly Dictionary<char, Color> Palette = new Dictionary<char, Color>
        {
            ['k'] = SpiritArt.Hex(0x3B2F2A), ['r'] = SpiritArt.Hex(0xE2574C), ['p'] = SpiritArt.Hex(0xF29BA0), ['y'] = SpiritArt.Hex(0xF2C14E),
            ['o'] = SpiritArt.Hex(0xE8913A), ['g'] = SpiritArt.Hex(0x6F8F58), ['n'] = SpiritArt.Hex(0x8A5A3C), ['b'] = SpiritArt.Hex(0x5B8DD6),
            ['w'] = Color.White, ['s'] = SpiritArt.Hex(0xD6B496), ['d'] = SpiritArt.Hex(0x96918C),
        };

        static readonly Dictionary<string, string[][]> Icons = new Dictionary<string, string[][]>
        {
            ["heart"] = new[]
            {
                new[] { "............", "..kk....kk..", ".krrk..krrk.", "krwrrkkrrrrk", "krwrrrrrrrrk", "krrrrrrrrrrk", ".krrrrrrrrk.", "..krrrrrrk..", "...krrrrk...", "....krrk....", ".....kk.....", "............" },
                new[] { "............", "............", "...kk..kk...", "..krrkkrrk..", "..krwrrrrk..", "..krrrrrrk..", "...krrrrk...", "....krrk....", ".....kk.....", "............", "............", "............" },
            },
            ["spine"] = new[]
            {
                new[] { "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp....", "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp....", "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp...." },
                new[] { "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp....", "..kkkkkk....", ".kwwwwwwk...", "..kkkkkk....", "...pppp.....", "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp...." },
                new[] { "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp....", "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp....", "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp...." },
                new[] { "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp....", "....kkkkkk..", "...kwwwwwwk.", "....kkkkkk..", ".....pppp...", "...kkkkkk...", "..kwwwwwwk..", "...kkkkkk...", "....pppp...." },
            },
            ["thumb"] = new[]
            {
                new[] { "............", "....kk......", "...kyyk.....", "...kyyk.....", "..kkyyykkk..", ".kyyyyyyyyk.", ".kyyyyyyyyk.", ".kyyyyyyyk..", ".kyyyyyyyk..", "..kkkkkkk...", "............", "............" },
                new[] { "....kk....w.", "...kyyk...ww", "...kyyk.....", "..kkyyykkk..", ".kyyyyyyyyk.", ".kyyyyyyyyk.", ".kyyyyyyyk..", ".kyyyyyyyk..", "..kkkkkkk...", "............", "............", "............" },
            },
            ["trophy"] = new[]
            {
                new[] { "............", "..kkkkkkkk..", "kkkywyyyykkk", "k.kywyyyyk.k", "k.kyyyyyyk.k", ".kkyyyyyykk.", "...kyyyyk...", "....kyyk....", ".....kk.....", "....kyyk....", "...kkkkkk...", "............" },
                new[] { "............", "..kkkkkkkk..", "kkkyyyyyykkk", "k.kyyywyyk.k", "k.kyyywyyk.k", ".kkyyyyyykk.", "...kyyyyk...", "....kyyk....", ".....kk.....", "....kyyk....", "...kkkkkk...", "............" },
                new[] { "..........w.", "..kkkkkkkk.w", "kkkyyyyyykkk", "k.kyyyyyyk.k", "k.kyyyywyk.k", ".kkyyyyyykk.", "...kyyyyk...", "....kyyk....", ".....kk.....", "....kyyk....", "...kkkkkk...", "............" },
                new[] { "............", "..kkkkkkkk..", "kkkyyyyyykkk", "k.kyyyyyyk.k", "k.kyyyyyyk.k", ".kkyyyyyykk.", "...kyyyyk...", "....kyyk....", ".....kk.....", "....kyyk....", "...kkkkkk...", "............" },
            },
            ["stretch"] = new[]
            {
                new[] { "............", ".....oo.....", ".....oo.....", ".....bb.....", "....bbbb....", "...b.bb.b...", "...b.bb.b...", ".....bb.....", "....b..b....", "....b..b....", "...b....b...", "............" },
                new[] { "..b......b..", "...b.oo.b...", "....boob....", ".....bb.....", ".....bb.....", ".....bb.....", ".....bb.....", ".....bb.....", "....b..b....", "....b..b....", "....b..b....", "............" },
            },
            ["sun"] = new[]
            {
                new[] { ".....y......", ".....y......", "..y.oooo.y..", "...oyyyyo...", "..oyyyyyyo..", "..oykyykyo..", "yyoyyyyyyoyy", "..oyykkyyo..", "...oyyyyo...", "..y.oooo.y..", "......y.....", "......y....." },
                new[] { "...y....y...", "....y..y....", "....oooo....", "y..oyyyyo..y", ".yoyyyyyyoy.", "..oykyykyo..", "..oyyyyyyo..", ".yoyykkyyoy.", "y..oyyyyo..y", "....oooo....", "....y..y....", "...y....y..." },
            },
            ["steps"] = new[]
            {
                new[] { "............", "............", "............", "............", "............", ".n.n........", "..nn........", ".nnn........", ".nnn........", ".nn.........", "..n.........", "............" },
                new[] { ".......n.n..", "........nn..", ".......nnn..", ".......nnn..", ".......nn...", ".n.n....n...", "..nn........", ".nnn........", ".nnn........", ".nn.........", "..n.........", "............" },
                new[] { ".......n.n..", "........nn..", ".......nnn..", ".......nnn..", ".......nn...", "........n...", "............", "............", "............", "............", "............", "............" },
                new[] { ".......n.n..", "........nn..", ".......nnn..", ".......nnn..", ".......nn...", ".n.n....n...", "..nn........", ".nnn........", ".nnn........", ".nn.........", "..n.........", "............" },
            },
            ["chair"] = new[]
            {
                new[] { "........kk..", "........kn..", "........kn..", "........kn..", "..kkkkkkkn..", "..knnnnnnn..", "..kkkkkkkk..", "..k.....k...", ".k.......k..", ".k.......k..", "k.........k.", "............" },
                new[] { "........kk..", "........kn..", "........kn..", "........kn..", "..kkkkkkkn..", "dknnnnnnnn..", "..kkkkkkkk..", "...k...k....", "...k...k....", "..k...k.....", "..k...k.....", "............" },
            },
            ["legs"] = new[]
            {
                new[] { "............", "....bbbb....", "....bbbb....", "....b..b....", "....s..s....", "....s..s....", "....s..s....", "....s..s....", "....s..s....", "...ss..ss...", "............", "............" },
                new[] { "............", "....bbbb....", "....bbbb....", "....b..bb...", "....s...ss..", "....s....ss.", "....s......s", "....s.......", "....s.......", "...ss.......", "............", "............" },
            },
            ["relaxed"] = new[]
            {
                new[] { ".....kk.....", "...kkyykk...", "..kyyyyyyk..", ".kykyyyykyk.", ".kkykyykykk.", "kyyyyyyyyyyk", "kyyyyyyyyyyk", ".kpkyyyykpk.", ".kyykkkkyyk.", "..kyyyyyyk..", "...kkyykk...", ".....kk....." },
                new[] { "......kk....", "....kkyykk..", "...kyyyyyyk.", "..kykyyyykyk", "..kkykyykykk", ".kyyyyyyyyyy", ".kyyyyyyyyyy", "..kpkyyyykpk", "..kyykkkkyyk", "...kyyyyyyk.", "....kkyykk..", "......kk...." },
                new[] { ".....kk.....", "...kkyykk...", "..kyyyyyyk..", ".kykyyyykyk.", ".kkykyykykk.", "kyyyyyyyyyyk", "kyyyyyyyyyyk", ".kpkyyyykpk.", ".kyykkkkyyk.", "..kyyyyyyk..", "...kkyykk...", ".....kk....." },
                new[] { "....kk......", "..kkyykk....", ".kyyyyyyk...", "kykyyyykyk..", "kkykyykykk..", "yyyyyyyyyyk.", "yyyyyyyyyyk.", "kpkyyyykpk..", "kyykkkkyyk..", ".kyyyyyyk...", "..kkyykk....", "....kk......" },
            },
            ["sparkle"] = new[]
            {
                new[] { "............", "..........w.", "............", "............", ".....y......", "....ywy.....", ".....y......", "............", "............", "............", "............", "............" },
                new[] { "............", "............", ".....y......", ".....y......", "....yyy.....", "..yyywyyy...", "....yyy.....", ".....y......", ".....y......", ".w..........", "............", "............" },
                new[] { ".....y......", ".....y......", ".....y......", ".....y......", "....yyy.....", "yyyyywyyyyy.", "....yyy.....", ".....y......", ".....y......", ".....y......", ".....y......", "............" },
                new[] { "............", "............", ".....y......", ".....y......", "....yyy.....", "..yyywyyy...", "....yyy.....", ".....y......", ".....y......", ".w..........", "............", "............" },
            },
            ["star"] = new[]
            {
                new[] { ".....k......", "....kyk.....", "....kyk.....", "kkkkyyykkkk.", ".kyyyyyyyk..", "..kyyyyyk...", "..kyykyyk...", ".kyyk.kyyk..", ".kyk...kyk..", ".kk.....kk..", "............", "............" },
                new[] { ".....k......", ".....k......", "....kyk.....", "...kyyyk....", "...kyyyk....", "...kyyyk....", "...kykyk....", "...kk.kk....", "............", "............", "............", "............" },
                new[] { "......k.....", ".....kyk....", ".....kyk....", ".kkkkyyykkkk", "..kyyyyyyyk.", "...kyyyyyk..", "...kyykyyk..", "..kyyk.kyyk.", "..kyk...kyk.", "..kk.....kk.", "............", "............" },
                new[] { ".....k......", ".....k......", "....kyk.....", "...kyyyk....", "...kyyyk....", "...kyyyk....", "...kykyk....", "...kk.kk....", "............", "............", "............", "............" },
            },
            ["popper"] = new[]
            {
                new[] { "............", "............", "............", "............", "............", "............", "......oo....", ".....oyo....", "....oyyo....", "...oyyo.....", "..oyo.......", ".oo........." },
                new[] { "............", "............", ".......y....", "..........b.", "........r...", "..........g.", "......oo....", ".....oyo....", "....oyyo....", "...oyyo.....", "..oyo.......", ".oo........." },
                new[] { "...........b", ".....y...r..", "........w...", "...........g", "......p.....", "............", "......oo....", ".....oyo....", "....oyyo....", "...oyyo.....", "..oyo.......", ".oo........." },
                new[] { "...........b", ".....y...r..", "........w...", "...........g", "......p.....", "............", "......oo....", ".....oyo....", "....oyyo....", "...oyyo.....", "..oyo.......", ".oo........." },
            },
            ["posture"] = new[]
            {
                new[] { "............", "............", "...oo.......", "...oo.......", "....bb......", ".....bb.....", ".....bbb....", "......b.....", ".....b.b....", ".....b.b....", "....b..b....", "............" },
                new[] { "............", "............", "...oo.......", "...oo.......", "....bb......", ".....bb.....", ".....bbb....", "......b.....", ".....b.b....", ".....b.b....", "....b..b....", "............" },
                new[] { "......oo....", "......oo..w.", "......bb....", ".....bbbb...", "......bb....", "......bb....", "......bb....", "......bb....", ".....b..b...", ".....b..b...", ".....b..b...", "............" },
                new[] { "......oo....", "......oo..w.", "......bb....", ".....bbbb...", "......bb....", "......bb....", "......bb....", "......bb....", ".....b..b...", ".....b..b...", ".....b..b...", "............" },
            },
            ["cool"] = new[]
            {
                new[] { ".....kk.....", "...kkyykk...", "..kyyyyyyk..", ".kyyyyyyyyk.", ".kkkkkkkkkk.", "kykkkyykkkyk", "kyyyyyyyyyyk", ".kykyyyykyk.", ".kyykkkkyyk.", "..kyyyyyyk..", "...kkyykk...", ".....kk....." },
                new[] { ".....kk.....", "...kkyykk...", "..kyyyyyyk..", ".kyyyyyyyyk.", ".kkwkkkkkkk.", "kykkkyykkkyk", "kyyyyyyyyyyk", ".kykyyyykyk.", ".kyykkkkyyk.", "..kyyyyyyk..", "...kkyykk...", ".....kk....." },
                new[] { ".....kk.....", "...kkyykk...", "..kyyyyyyk..", ".kyyyyyyyyk.", ".kkkkkkkwkk.", "kykkkyykkkyk", "kyyyyyyyyyyk", ".kykyyyykyk.", ".kyykkkkyyk.", "..kyyyyyyk..", "...kkyykk...", ".....kk....." },
                new[] { ".....kk.....", "...kkyykk...", "..kyyyyyyk..", ".kyyyyyyyyk.", ".kkkkkkkkkk.", "kykkkyykkkyk", "kyyyyyyyyyyk", ".kykyyyykyk.", ".kyykkkkyyk.", "..kyyyyyyk..", "...kkyykk...", ".....kk....." },
            },
        };

        static readonly Dictionary<string, (string Left, string Right, int Ink)> Lines = new Dictionary<string, (string, string, int)>
        {
            [Voice.RoamDone[0]] = ("spine", "heart", 0xC4504A),
            [Voice.RoamDone[1]] = ("thumb", "trophy", 0x5E8A3A),
            [Voice.RoamDone[2]] = ("stretch", "sun", 0xD0702C),
            [Voice.RoamDone[3]] = ("steps", "chair", 0x8A5A3C),
            [Voice.RoamDone[4]] = ("legs", "relaxed", 0x3F7FB8),
            [Voice.RoamDone[5]] = ("star", "popper", 0xB8559A),
            [Voice.RoamDone[6]] = ("posture", "cool", 0x2F7F86),
        };

        public static bool Has(string text) => text != null && Lines.ContainsKey(text);

        static int Step(float t, float fps) => (int)Math.Floor(Math.Max(0, t) * fps);

        public static void DrawIcon(Graphics g, string name, float x, float y, float size, float t, float alpha)
        {
            if (alpha <= 0.01f || !Icons.TryGetValue(name, out var frames)) return;
            var frame = frames[Step(t, IconFps) % frames.Length];
            float px = size / Grid;
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            if (Theme.Dark)
                using (var sticker = new SolidBrush(SpiritArt.Alpha(SpiritArt.Hex(0xEDE6DC), alpha)))
                    for (int r = 0; r < Grid; r++)
                        for (int c = 0; c < Grid; c++)
                            if (frame[r][c] != '.')
                                g.FillRectangle(sticker, x + (c - 0.5f) * px, y + (r - 0.5f) * px, px * 2, px * 2);
            foreach (var pair in Palette)
                using (var brush = new SolidBrush(SpiritArt.Alpha(pair.Value, alpha)))
                    for (int r = 0; r < Grid; r++)
                        for (int c = 0; c < Grid; c++)
                            if (frame[r][c] == pair.Key)
                                g.FillRectangle(brush, x + c * px, y + r * px, px + 0.35f, px + 0.35f);
            g.Restore(state);
        }

        static GraphicsPath TextPath(string text, Font font, float emPx, float x, float top)
        {
            var path = new GraphicsPath();
            path.AddString(text, font.FontFamily, (int)font.Style, emPx, new PointF(x, top), StringFormat.GenericTypographic);
            return path;
        }

        static float Em(Graphics g, Font font) => font.SizeInPoints * g.DpiY / 72f;

        static readonly Dictionary<string, float> widths = new Dictionary<string, float>();

        public static float TextWidth(Graphics g, string text, Font font)
        {
            float emPx = Em(g, font);
            string key = font.FontFamily.Name + "|" + emPx + "|" + text;
            if (widths.TryGetValue(key, out var known)) return known;
            if (widths.Count > 256) widths.Clear();
            using (var path = TextPath(text, font, emPx, 0, 0))
                return widths[key] = path.PointCount == 0 ? 0 : path.GetBounds().Right + emPx * 0.12f;
        }

        const int WaveStates = 4;
        static readonly Dictionary<string, Bitmap> layers = new Dictionary<string, Bitmap>();

        public static void DrawText(Graphics g, string text, Font font, float x, float cy, Color ink, float t, float alpha)
        {
            if (alpha <= 0.01f || string.IsNullOrEmpty(text)) return;
            float emPx = Em(g, font);
            int boil = Step(t, BoilFps) % 3, wave = Step(t, IconFps) % WaveStates;
            float padX = emPx * 0.5f, height = emPx * 2;
            string key = font.FontFamily.Name + "|" + emPx + "|" + ink.ToArgb() + "|" + boil + "|" + wave + "|" + text;
            if (!layers.TryGetValue(key, out var layer))
            {
                if (layers.Count > 96)
                {
                    foreach (var old in layers.Values) old.Dispose();
                    layers.Clear();
                }
                int w = (int)Math.Ceiling(TextWidth(g, text, font) + padX * 2), h = (int)Math.Ceiling(height);
                layer = new Bitmap(Math.Max(1, w), Math.Max(1, h), System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                using (var lg = Graphics.FromImage(layer))
                {
                    lg.PageUnit = GraphicsUnit.Pixel;
                    Paint(lg, text, font, emPx, padX, height / 2, ink, boil, wave);
                }
                layers[key] = layer;
            }
            float left = (float)Math.Round(x - padX), top = (float)Math.Round(cy - height / 2);
            if (alpha >= 0.99f) g.DrawImage(layer, left, top, layer.Width, layer.Height);
            else
                using (var fade = new System.Drawing.Imaging.ImageAttributes())
                {
                    fade.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = alpha });
                    g.DrawImage(layer, new Rectangle((int)left, (int)top, layer.Width, layer.Height), 0, 0, layer.Width, layer.Height, GraphicsUnit.Pixel, fade);
                }
        }

        static void Paint(Graphics g, string text, Font font, float emPx, float x, float cy, Color ink, int boil, int wave)
        {
            using (var raw = TextPath(text, font, emPx, x, cy - emPx * 0.62f))
            {
                if (raw.PointCount == 0) return;
                var pts = raw.PathPoints;
                float amp = emPx * 0.03f, lift = emPx * 0.055f, phase = wave * SpiritArt.Pi / 2;
                for (int i = 0; i < pts.Length; i++)
                {
                    float px = pts[i].X, py = pts[i].Y;
                    pts[i] = new PointF(
                        px + amp * (float)Math.Sin(py * 0.55f + boil * 2.1f + px * 0.13f),
                        py + lift * (float)Math.Sin(phase + (px - x) * 0.09f) + amp * (float)Math.Cos(px * 0.47f + boil * 1.7f));
                }
                using (var path = new GraphicsPath(pts, raw.PathTypes, FillMode.Winding))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    float fat = emPx * 0.065f;
                    var dark = SpiritArt.Alpha(SpiritArt.Mix(ink, Color.Black, 0.45f), 0.55f);
                    using (var shadow = (GraphicsPath)path.Clone())
                    using (var move = new Matrix())
                    {
                        move.Translate(0, emPx * 0.07f);
                        shadow.Transform(move);
                        using (var brush = new SolidBrush(dark)) g.FillPath(brush, shadow);
                        using (var pen = new Pen(dark, fat) { LineJoin = LineJoin.Round }) g.DrawPath(pen, shadow);
                    }
                    using (var brush = new SolidBrush(ink)) g.FillPath(brush, path);
                    using (var pen = new Pen(ink, fat) { LineJoin = LineJoin.Round }) g.DrawPath(pen, path);
                    var box = path.GetBounds();
                    if (box.Height > 2 && box.Width > 2)
                    {
                        var shine = new RectangleF(box.X, box.Y - 1, box.Width, box.Height * 0.55f + 1);
                        using (var brush = new LinearGradientBrush(shine, SpiritArt.Alpha(Color.White, 0.5f), SpiritArt.Alpha(Color.White, 0), LinearGradientMode.Vertical))
                        {
                            g.SetClip(shine, CombineMode.Intersect);
                            g.FillPath(brush, path);
                            g.ResetClip();
                        }
                    }
                }
            }
        }

        public static float IconSize(Graphics g, Font font) => Math.Max(Grid, (float)Math.Round(Em(g, font) * 1.3f / Grid) * Grid);

        public static float LineWidth(Graphics g, string text, Font font, bool left, bool right)
        {
            float icon = IconSize(g, font), gap = icon * 0.3f;
            return TextWidth(g, text, font) + (left ? icon + gap : 0) + (right ? icon + gap : 0);
        }

        public static List<string> Wrap(Graphics g, string text, Font font, float maxWidth)
        {
            var lines = new List<string> { text };
            if (LineWidth(g, text, font, true, true) <= maxWidth) return lines;
            int mid = text.Length / 2, cut = -1;
            for (int d = 0; d < mid && cut < 0; d++)
            {
                if (text[mid - d] == ' ') cut = mid - d;
                else if (mid + d < text.Length && text[mid + d] == ' ') cut = mid + d;
            }
            return cut > 0 ? new List<string> { text.Substring(0, cut), text.Substring(cut + 1) } : lines;
        }

        public static float LineHeight(Graphics g, Font font) => Math.Max(IconSize(g, font), Em(g, font) * 1.3f) + Em(g, font) * 0.2f;

        public static SizeF Measure(Graphics g, List<string> lines, Font font)
        {
            float width = 0;
            for (int i = 0; i < lines.Count; i++) width = Math.Max(width, LineWidth(g, lines[i], font, i == 0, i == lines.Count - 1));
            return new SizeF(width, LineHeight(g, font) * lines.Count);
        }

        public static void DrawLines(Graphics g, string full, List<string> lines, Font font, float cx, float top, float t, float alpha)
        {
            float lineH = LineHeight(g, font);
            for (int i = 0; i < lines.Count; i++)
                DrawLine(g, full, lines[i], font, cx, top + lineH * (i + 0.5f), t, alpha, i == 0, i == lines.Count - 1);
        }

        public static void DrawLine(Graphics g, string full, string text, Font font, float cx, float cy, float t, float alpha, bool left, bool right)
        {
            if (!Has(full)) return;
            var (l, r, ink) = Lines[full];
            float icon = IconSize(g, font), gap = icon * 0.3f, x = cx - LineWidth(g, text, font, left, right) / 2;
            float bob = Step(t, IconFps) % 2 == 0 ? 0 : -icon / Grid;
            if (left)
            {
                DrawIcon(g, l, x, cy - icon / 2 + bob, icon, t, alpha);
                x += icon + gap;
            }
            var color = SpiritArt.Hex(ink);
            DrawText(g, text, font, x, cy, Theme.Dark ? SpiritArt.Mix(color, Color.White, 0.4f) : color, t, alpha);
            if (right) DrawIcon(g, r, x + TextWidth(g, text, font) + gap, cy - icon / 2 - bob, icon, t + 0.1f, alpha);
        }
    }

    sealed class GooLabel : System.Windows.Forms.Control
    {
        readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
        readonly System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer { Interval = 40 };
        readonly float maxWidth;

        public GooLabel(string text, Font font, float maxWidth)
        {
            SetStyle(System.Windows.Forms.ControlStyles.UserPaint | System.Windows.Forms.ControlStyles.AllPaintingInWmPaint | System.Windows.Forms.ControlStyles.OptimizedDoubleBuffer, true);
            Text = text;
            Font = font;
            this.maxWidth = maxWidth;
            tick.Tick += (s, e) => Invalidate();
            tick.Start();
        }

        List<string> Lines(Graphics g) => GooArt.Wrap(g, Text, Font, maxWidth * g.DpiX / 96f);

        public override Size GetPreferredSize(Size proposed)
        {
            using (var g = CreateGraphics())
            {
                var size = GooArt.Measure(g, Lines(g), Font);
                return new Size((int)Math.Ceiling(size.Width) + 6, (int)Math.Ceiling(size.Height) + 4);
            }
        }

        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Theme.Surface);
            GooArt.DrawLines(e.Graphics, Text, Lines(e.Graphics), Font, Width / 2f, 2, (float)clock.Elapsed.TotalSeconds, 1);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                tick.Dispose();
                Font.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
