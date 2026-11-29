using System;
using System.Drawing;
using System.Windows.Forms;

namespace Stillpoint
{
    sealed class ReminderPopup : Form
    {
        const int WsExTopmost = 0x8;
        const int WsExToolWindow = 0x80;
        const int WsExNoActivate = 0x08000000;

        public ReminderPopup(string title, string body, MiniMood? mood, string primaryText, Action primary, string secondaryText = null, Action secondary = null, bool goo = false)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Regular(10f);
            ForeColor = Theme.Ink;
            Text = "Pebble";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Track;
            Padding = new Padding(1);
            ClientSize = new Size(380, 168);

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Surface,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(20, 18, 20, 16),
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var ring = mood == null ? null : new MiniSpirit { Size = new Size(56, 56), Margin = new Padding(0, 0, 14, 0), BackColor = Theme.Surface, Mood = mood.Value, Snow = Garden.SeasonOf(DateTime.Today) == Season.Winter };
            Control titleLabel = goo && GooArt.Has(title)
                ? new GooLabel(title, Theme.SemiBold(14f), 340) { AutoSize = true, Margin = new Padding(0, 0, 0, 2) }
                : (Control)new Label { Text = title, AutoSize = true, Font = Theme.SemiBold(13.5f), Margin = new Padding(0, 2, 0, 0) };
            var bodyLabel = new Label { Text = body, AutoSize = true, MaximumSize = new Size(320, 0), ForeColor = Theme.Muted, Font = Theme.Regular(9.5f), Margin = new Padding(0, 4, 0, 0) };
            var buttons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                WrapContents = false,
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
                Margin = new Padding(24, 0, 0, 0),
            };
            buttons.Controls.Add(Button(ButtonKind.Primary, primaryText, primary, new Padding(8, 0, 0, 0)));
            if (secondaryText != null) buttons.Controls.Add(Button(ButtonKind.Ghost, secondaryText, secondary, new Padding(0)));

            if (ring != null)
            {
                table.Controls.Add(ring, 0, 0);
                table.SetRowSpan(ring, 2);
            }
            table.Controls.Add(titleLabel, 1, 0);
            table.Controls.Add(bodyLabel, 1, 1);
            table.Controls.Add(buttons, 2, 0);
            table.SetRowSpan(buttons, 2);
            Controls.Add(table);
            this.table = table;
            ResumeLayout(false);
            PerformLayout();
            FitSize();
        }

        readonly TableLayoutPanel table;

        FlatButton Button(ButtonKind kind, string text, Action action, Padding margin)
        {
            var button = new FlatButton(kind) { Text = text, Uppercase = true, MinimumSize = new Size(88, 36), Height = 36, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = margin, Font = Theme.SemiBold(9.5f) };
            button.Click += (s, e) => { action?.Invoke(); Close(); };
            return button;
        }

        void FitSize()
        {
            var size = table.GetPreferredSize(Size.Empty);
            ClientSize = new Size(size.Width + Padding.Horizontal, size.Height + Padding.Vertical);
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WsExTopmost | WsExToolWindow | WsExNoActivate;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.RoundCorners(this);
        }

        public void ShowNearTray()
        {
            FitSize();
            PlaceOn(Screen.FromPoint(Cursor.Position));
            Show();
        }

        public void FollowCursor()
        {
            var screen = Screen.FromPoint(Cursor.Position);
            if (!screen.Equals(Screen.FromControl(this))) PlaceOn(screen);
        }

        Frames motion;
        Timer linger;
        Point home;
        float motionK;
        bool leaving;

        public void ShowAnimated(double stayFor)
        {
            FitSize();
            PlaceOn(Screen.FromPoint(Cursor.Position));
            home = Location;
            Opacity = 0;
            Location = new Point(home.X, home.Y + Drift);
            Show();
            motion = new Frames(Animate);
            motion.Start();
            linger = new Timer { Interval = (int)(stayFor * 1000) };
            linger.Tick += (s, e) => { linger.Stop(); FadeAway(); };
            linger.Start();
        }

        int Drift => (int)Math.Round(18 * AutoScaleFactor.Height);

        void FadeAway()
        {
            if (IsDisposed || leaving) return;
            leaving = true;
            motion?.Start();
        }

        bool Animate(float dt)
        {
            if (IsDisposed) return false;
            motionK = Math.Max(0, Math.Min(1, motionK + dt / (leaving ? -0.3f : 0.35f)));
            float e = 1 - (1 - motionK) * (1 - motionK) * (1 - motionK);
            Opacity = e;
            Location = new Point(home.X, home.Y + (int)Math.Round(Drift * (1 - e)));
            if (leaving && motionK <= 0) { BeginInvoke((Action)Close); return false; }
            return leaving || motionK < 1;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                motion?.Dispose();
                linger?.Dispose();
            }
            base.Dispose(disposing);
        }

        void PlaceOn(Screen screen)
        {
            var area = screen.WorkingArea;
            int margin = (int)Math.Round(12 * AutoScaleFactor.Width);
            Location = new Point(area.Right - Width - margin, area.Bottom - Height - margin);
        }
    }
}
