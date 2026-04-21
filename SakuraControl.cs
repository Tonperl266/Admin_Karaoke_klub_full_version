using System.Drawing.Drawing2D;

namespace Admin_Karaoke_klub
{
    /// <summary>
    /// Анимированный контрол с падающими лепестками сакуры.
    /// Рисует лепестки поверх прозрачного фона — вставляется в хедер.
    /// </summary>
    public class SakuraControl : Control
    {
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Random _rnd = new();
        private readonly List<Petal> _petals = [];
        private const int PetalCount = 18;

        public SakuraControl()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;

            for (int i = 0; i < PetalCount; i++)
                _petals.Add(NewPetal(randomY: true));

            _timer = new System.Windows.Forms.Timer { Interval = 40 };
            _timer.Tick += (_, _) => { Update_(); Invalidate(); };
            _timer.Start();
        }

        private Petal NewPetal(bool randomY = false)
        {
            int w = Width  > 0 ? Width  : 400;
            int h = Height > 0 ? Height : 60;
            return new Petal
            {
                X     = (float)(_rnd.NextDouble() * w),
                Y     = randomY ? (float)(_rnd.NextDouble() * h) : -12f,
                SpeedX = (float)(_rnd.NextDouble() * 0.8 - 0.3),
                SpeedY = (float)(_rnd.NextDouble() * 1.2 + 0.5),
                Angle  = (float)(_rnd.NextDouble() * 360),
                Spin   = (float)(_rnd.NextDouble() * 3 - 1.5),
                Size   = (float)(_rnd.NextDouble() * 7 + 5),
                Alpha  = _rnd.Next(140, 220)
            };
        }

        private void Update_()
        {
            int h = Height > 0 ? Height : 60;
            int w = Width  > 0 ? Width  : 400;
            for (int i = 0; i < _petals.Count; i++)
            {
                var p = _petals[i];
                p.X     += p.SpeedX;
                p.Y     += p.SpeedY;
                p.Angle += p.Spin;
                if (p.Y > h + 12 || p.X < -20 || p.X > w + 20)
                    _petals[i] = NewPetal();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var p in _petals)
                DrawPetal(e.Graphics, p);
            DrawTitle(e.Graphics);
        }

        private void DrawTitle(Graphics g)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            // "Karaoke Club" — крупный Bold Script
            using var fontMain = new System.Drawing.Font("Segoe Script", 20f, System.Drawing.FontStyle.Bold);
            // "XXL" — чуть меньше, под основным
            using var fontSub  = new System.Drawing.Font("Segoe Script", 11f, System.Drawing.FontStyle.Bold);

            string main = "Karaoke Club";
            string sub  = "XXL";

            var szMain = g.MeasureString(main, fontMain);
            var szSub  = g.MeasureString(sub,  fontSub);

            float totalH = szMain.Height + szSub.Height - 4f;
            float startY = (Height - totalH) / 2f;
            float x      = 18f;

            // тень
            using var shadow = new SolidBrush(Color.FromArgb(40, 120, 80, 60));
            g.DrawString(main, fontMain, shadow, x + 1.5f, startY + 1.5f);
            g.DrawString(sub,  fontSub,  shadow, x + szMain.Width * 0.18f + 1.5f, startY + szMain.Height - 6f + 1.5f);

            // основной текст
            using var brushMain = new SolidBrush(Color.FromArgb(90, 65, 50));
            using var brushSub  = new SolidBrush(Color.FromArgb(180, 130, 120));
            g.DrawString(main, fontMain, brushMain, x,                              startY);
            g.DrawString(sub,  fontSub,  brushSub,  x + szMain.Width * 0.18f,      startY + szMain.Height - 6f);
        }

        private static void DrawPetal(Graphics g, Petal p)
        {
            using var state = new System.Drawing.Drawing2D.Matrix();
            var save = g.Transform;
            g.TranslateTransform(p.X, p.Y);
            g.RotateTransform(p.Angle);

            float s = p.Size;
            // лепесток — эллипс с заострением
            using var path = new GraphicsPath();
            path.AddBezier(-s * 0.5f, 0, -s * 0.3f, -s * 0.9f, s * 0.3f, -s * 0.9f, s * 0.5f, 0);
            path.AddBezier(s * 0.5f, 0, s * 0.3f, s * 0.9f, -s * 0.3f, s * 0.9f, -s * 0.5f, 0);

            using var fill = new SolidBrush(Color.FromArgb(p.Alpha, 240, 180, 190));
            using var edge = new Pen(Color.FromArgb(p.Alpha - 40, 210, 140, 160), 0.6f);
            g.FillPath(fill, path);
            g.DrawPath(edge, path);

            g.Transform = save;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }

        private class Petal
        {
            public float X, Y, SpeedX, SpeedY, Angle, Spin, Size;
            public int Alpha;
        }
    }
}
