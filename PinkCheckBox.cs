using System.Drawing.Drawing2D;

namespace Admin_Karaoke_klub
{
    public class PinkCheckBox : CheckBox
    {
        private static readonly Color BoxBorder  = Color.FromArgb(210, 160, 170);
        private static readonly Color BoxFill    = Color.FromArgb(245, 200, 210);
        private static readonly Color CheckColor = Color.FromArgb(180, 80, 100);
        private static readonly Color BgColor    = Color.FromArgb(255, 250, 240);

        public PinkCheckBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            MinimumSize = new Size(0, 20);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BgColor);

            int s = 16; // размер квадрата
            int y = (Height - s) / 2;
            var box = new Rectangle(1, y, s, s);

            // фон квадрата
            using var fillBrush = new SolidBrush(Checked ? BoxFill : Color.FromArgb(255, 250, 240));
            using var path = RoundRect(box, 4);
            g.FillPath(fillBrush, path);

            // рамка
            using var borderPen = new Pen(BoxBorder, 1.5f);
            g.DrawPath(borderPen, path);

            // галочка
            if (Checked)
            {
                using var pen = new Pen(CheckColor, 2f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
                float cx = box.X + box.Width  / 2f;
                float cy = box.Y + box.Height / 2f;
                g.DrawLines(pen, new PointF[]
                {
                    new(cx - 4.5f, cy),
                    new(cx - 1.5f, cy + 3.5f),
                    new(cx + 4.5f, cy - 3.5f)
                });
            }

            // текст
            using var textBrush = new SolidBrush(ForeColor);
            var textRect = new Rectangle(s + 6, 0, Width - s - 6, Height);
            var sf = new StringFormat { LineAlignment = StringAlignment.Center };
            g.DrawString(Text, Font, textBrush, textRect, sf);
        }

        protected override void OnMouseEnter(EventArgs e) { Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
