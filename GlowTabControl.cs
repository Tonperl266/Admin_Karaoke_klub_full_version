using System.Drawing.Drawing2D;

namespace Admin_Karaoke_klub
{
    public class GlowTabControl : TabControl
    {
        private int _hoveredIndex = -1;

        // иконки для каждой вкладки по имени
        private static readonly Dictionary<string, string> Icons = new()
        {
            { "Комнаты",      "🚪" },
            { "Расписание",   "🗓" },
            { "Записи",       "📋" },
            { "Склад закусок","🍽" },
            { "Сотрудники",   "👤" },
            { "Акции",        "🎁" },
        };

        private static readonly Color CNormal   = Color.FromArgb(245, 235, 220);
        private static readonly Color CHover    = Color.FromArgb(250, 210, 215);
        private static readonly Color CSelected = Color.FromArgb(255, 250, 240);
        private static readonly Color CText     = Color.FromArgb(80,  60,  50);
        private static readonly Color CBorder   = Color.FromArgb(210, 190, 170);

        public GlowTabControl()
        {
            DrawMode = TabDrawMode.OwnerDrawFixed;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(145, 36);

            MouseMove += (_, e) =>
            {
                int idx = -1;
                for (int i = 0; i < TabCount; i++)
                    if (GetTabRect(i).Contains(e.Location)) { idx = i; break; }
                if (idx == _hoveredIndex) return;
                int prev = _hoveredIndex;
                _hoveredIndex = idx;
                if (prev >= 0 && prev < TabCount) Invalidate(GetTabRect(prev));
                if (idx  >= 0 && idx  < TabCount) Invalidate(GetTabRect(idx));
            };

            MouseLeave += (_, _) =>
            {
                int prev = _hoveredIndex;
                _hoveredIndex = -1;
                if (prev >= 0 && prev < TabCount) Invalidate(GetTabRect(prev));
            };
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            int  i    = e.Index;
            var  rect = GetTabRect(i);
            bool sel  = i == SelectedIndex;
            bool hov  = i == _hoveredIndex;

            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // фон
            Color bg = sel ? CSelected : hov ? CHover : CNormal;
            using (var br = new SolidBrush(bg))
                g.FillRectangle(br, rect);

            // статичное сияние
            if (hov || sel)
            {
                using var gb = new LinearGradientBrush(rect,
                    Color.FromArgb(0, 255, 240, 245),
                    Color.FromArgb(0, 255, 240, 245),
                    LinearGradientMode.Horizontal);
                gb.InterpolationColors = new ColorBlend(3)
                {
                    Colors    = [Color.FromArgb(0,  255, 240, 245),
                                 Color.FromArgb(60, 255, 255, 255),
                                 Color.FromArgb(0,  255, 240, 245)],
                    Positions = [0f, 0.5f, 1f]
                };
                g.FillRectangle(gb, rect);
            }

            // рамка активной вкладки
            if (sel)
            {
                using var ep = new Pen(CSelected, 2);
                g.DrawLine(ep, rect.Left + 1, rect.Bottom, rect.Right - 1, rect.Bottom);
                using var bp = new Pen(CBorder);
                g.DrawRectangle(bp, rect.Left, rect.Top, rect.Width - 1, rect.Height);
            }

            // иконка + текст
            string name = TabPages[i].Text.Trim();
            Icons.TryGetValue(name, out string? icon);

            using var emojiFont = new Font("Segoe UI Emoji", 13f);
            using var textFont  = new Font(Font.FontFamily, Font.Size,
                sel ? FontStyle.Bold : FontStyle.Regular);
            using var textBrush = new SolidBrush(sel ? Color.FromArgb(110, 55, 65) : CText);

            if (icon != null)
            {
                // иконка слева по центру по вертикали
                var iconSf = new StringFormat
                {
                    Alignment     = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center
                };
                var iconRect = new Rectangle(rect.X + 8, rect.Y, 22, rect.Height);
                g.DrawString(icon, emojiFont, textBrush, iconRect, iconSf);

                // текст правее иконки
                var textRect = new Rectangle(rect.X + 32, rect.Y, rect.Width - 36, rect.Height);
                var textSf   = new StringFormat
                {
                    Alignment     = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming      = StringTrimming.EllipsisCharacter
                };
                g.DrawString(name, textFont, textBrush, textRect, textSf);
            }
            else
            {
                // нет иконки — просто по центру
                var sf = new StringFormat
                {
                    Alignment     = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming      = StringTrimming.EllipsisCharacter
                };
                g.DrawString(name, textFont, textBrush, rect, sf);
            }
        }
    }
}
