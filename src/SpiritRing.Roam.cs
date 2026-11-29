using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Stillpoint
{
    sealed partial class SpiritRing
    {
        static readonly Color RoamGreen = SpiritArt.Hex(0x6F8F58);
        readonly ToolTip roamTip = new ToolTip();

        RectangleF RoamCircle
        {
            get
            {
                float size = Math.Min(Width, Height), s = size / 300f, r = 31 * s;
                var o = Origin;
                float cx = o.X + 262 * s, cy = Math.Min(o.Y + 268 * s, Height - r - 3 * s);
                return new RectangleF(cx - r, cy - r, r * 2, r * 2);
            }
        }

        static string RoamText(double seconds)
        {
            int total = (int)Math.Ceiling(Math.Max(0, seconds));
            return total >= 3600 ? Fmt.Clock(total) : $"{total / 60}:{total % 60:00}";
        }

        const float RoamPartyLength = 4.6f;
        float roamPartyT = -99;

        public void CelebrateRoam(string line)
        {
            float t = Now;
            roamPartyT = t;
            StopBeat(t);
            nextAct = Math.Max(nextAct, t + 9);
            if (line != null) Later(line, t + 1.1f, 4.2f);
        }

        void DrawRoam(Graphics g)
        {
            var roam = state.Roam;
            if (!roam.Shown || Width < 60) return;
            var c = RoamCircle;
            float s = Math.Min(Width, Height) / 300f, cx = c.X + c.Width / 2, cy = c.Y + c.Height / 2, r = c.Width / 2;
            float k = Now - roamPartyT;
            bool party = k >= 0 && k < RoamPartyLength;
            if (party)
            {
                float pop = k < 0.7f ? 1 + 0.15f * SpiritArt.Sin(k / 0.7f * SpiritArt.Pi) : 1;
                c = new RectangleF(cx - r * pop, cy - r * pop, r * 2 * pop, r * 2 * pop);
                DrawRoamHalo(g, k, cx, cy, r, s);
            }
            var back = Parent?.BackColor ?? Theme.Background;
            using (var gap = new SolidBrush(back)) g.FillEllipse(gap, RectangleF.Inflate(c, 4 * s, 4 * s));
            using (var fill = new SolidBrush(Theme.Surface)) g.FillEllipse(fill, c);
            float progress = roam.Running ? (float)roam.ToNext : roam.Full > 0 ? (float)(roam.Left / roam.Full) : 0;
            float bloom = party ? SpiritArt.Smooth(0.05f, 0.6f, k) * (1 - SpiritArt.Smooth(3.7f, 4.5f, k)) : 0;
            var arc = roam.Running && bloom < 0.01f ? SpiritArt.Alpha(RoamGreen, 0.45f) : RoamGreen;
            Draw.Ring(g, RectangleF.Inflate(c, -1.5f * s, -1.5f * s), 3.4f * s, Theme.Track, arc, SpiritArt.Clamp(Math.Max(progress, bloom), 0, 1));
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            float check = party ? SpiritArt.Window(0.3f, 4.1f, k, 0.3f) : 0, text = 1 - check;
            bool empty = roam.Left < 0.5;
            if (text > 0.01f)
            {
                CenteredText(g, "FREE ROAM", roamCapFont, SpiritArt.Alpha(Theme.Muted, text), cx, cy - 9.5f * s);
                CenteredText(g, RoamText(roam.Left), roamFont, SpiritArt.Alpha(empty && !roam.Running ? Theme.AccentText : Theme.Ink, text), cx, cy + 4 * s);
            }
            if (check > 0.01f) DrawRoamCheck(g, k, check, cx, cy, r, s);
            if (party) DrawRoamSparks(g, k, cx, cy, r, s);
        }

        void DrawRoamHalo(Graphics g, float k, float cx, float cy, float r, float s)
        {
            for (int i = 0; i < 2; i++)
            {
                float u = (k - i * 0.28f) / 1.3f;
                if (u <= 0 || u >= 1) continue;
                float e = 1 - (1 - u) * (1 - u), rr = r * (1.05f + 0.85f * e);
                using (var pen = new Pen(SpiritArt.Alpha(RoamGreen, 0.55f * (1 - u)), Math.Max(0.5f, 2.6f * s * (1 - u))))
                    g.DrawEllipse(pen, cx - rr, cy - rr, rr * 2, rr * 2);
            }
        }

        void DrawRoamCheck(Graphics g, float k, float alpha, float cx, float cy, float r, float s)
        {
            float draw = SpiritArt.Smooth(0.35f, 0.85f, k), size = r * 0.5f;
            var pts = new[] { new PointF(cx - size * 0.5f, cy + size * 0.02f), new PointF(cx - size * 0.12f, cy + size * 0.4f), new PointF(cx + size * 0.55f, cy - size * 0.38f) };
            float first = Dist(pts[0], pts[1].X, pts[1].Y), second = Dist(pts[1], pts[2].X, pts[2].Y), len = (first + second) * draw;
            if (len <= 0.01f) return;
            var end = len <= first ? Lerp(pts[0], pts[1], len / first) : Lerp(pts[1], pts[2], (len - first) / second);
            using (var pen = new Pen(SpiritArt.Alpha(RoamGreen, alpha), 3.6f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                if (len <= first) g.DrawLine(pen, pts[0], end);
                else g.DrawLines(pen, new[] { pts[0], pts[1], end });
            }
        }

        void DrawRoamSparks(Graphics g, float k, float cx, float cy, float r, float s)
        {
            float u = SpiritArt.Smooth(0.3f, 1.7f, k), fade = SpiritArt.Window(0.3f, 1.9f, k, 0.25f);
            if (fade <= 0.01f) return;
            var colors = new[] { RoamGreen, Theme.Accent, SpiritArt.Hex(0xE8C24A) };
            for (int i = 0; i < 14; i++)
            {
                float angle = i / 14f * SpiritArt.Pi * 2 + 0.35f, reach = 0.75f + (i * 7 % 5) / 8f;
                float d = r * (1.08f + 0.95f * u * reach), size = (1.4f + (i % 3) * 0.6f) * s * (1 - 0.45f * u);
                float x = cx + SpiritArt.Cos(angle) * d, y = cy + SpiritArt.Sin(angle) * d + 6 * s * u * u;
                using (var brush = new SolidBrush(SpiritArt.Alpha(colors[i % 3], fade)))
                {
                    if (i % 2 == 0) g.FillEllipse(brush, x - size, y - size, size * 2, size * 2);
                    else g.FillPolygon(brush, new[] { new PointF(x, y - size * 1.6f), new PointF(x + size * 0.7f, y), new PointF(x, y + size * 1.6f), new PointF(x - size * 0.7f, y) });
                }
            }
        }

        static PointF Lerp(PointF a, PointF b, float u) => new PointF(a.X + (b.X - a.X) * u, a.Y + (b.Y - a.Y) * u);

        bool RoamAt(Point at)
        {
            var c = RoamCircle;
            float dx = at.X - (c.X + c.Width / 2), dy = at.Y - (c.Y + c.Height / 2);
            return state.Roam.Shown && dx * dx + dy * dy <= c.Width * c.Width / 4;
        }

        string RoamTipAt(Point at) => RoamAt(at) ? "Free roam: every 30 minutes you sit today earns 5 minutes away.\nIt counts down while you're up and starts fresh each day." : null;
    }
}
