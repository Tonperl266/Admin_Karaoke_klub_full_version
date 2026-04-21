using System.Drawing.Drawing2D;

namespace Admin_Karaoke_klub
{
    /// <summary>
    /// Мобильный режим — узкое окно с крупными плитками и карточками данных.
    /// </summary>
    public class MobileForm : Form
    {
        // ── Палитра ──────────────────────────────────────────────────────────
        private static readonly Color Beige    = Color.FromArgb(245, 235, 220);
        private static readonly Color Ivory    = Color.FromArgb(255, 250, 240);
        private static readonly Color BtnPink  = Color.FromArgb(240, 190, 190);
        private static readonly Color TextDark = Color.FromArgb(80,  60,  50);
        private static readonly Color Border   = Color.FromArgb(210, 190, 170);
        private static readonly Color CardBusy = Color.FromArgb(255, 220, 215);
        private static readonly Color CardFree = Color.FromArgb(215, 240, 215);
        private static readonly Color CardNorm = Color.FromArgb(255, 250, 240);

        private Panel pnlContent = null!;

        public MobileForm()
        {
            Text            = "Karaoke Club — Мобильный";
            ClientSize      = new Size(390, 720);
            MinimumSize     = new Size(390, 500);
            MaximumSize     = new Size(390, 2000);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = Beige;
            Font            = new Font("Segoe UI", 10f);
            FormBorderStyle = FormBorderStyle.FixedSingle;

            BuildUI();
            ShowMenu();
        }

        // ── Построение UI ────────────────────────────────────────────────────

        private void BuildUI()
        {
            // хедер
            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Ivory };
            header.Paint += (_, e) => e.Graphics.DrawLine(new Pen(Border, 1), 0, 55, 390, 55);

            var lblTitle = new Label
            {
                Text      = "🎤 Karaoke Club",
                Font      = new Font("Segoe Script", 14f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize  = true,
                Location  = new Point(12, 14)
            };
            header.Controls.Add(lblTitle);

            // контент — прокручиваемая область
            pnlContent = new Panel
            {
                Dock          = DockStyle.Fill,
                AutoScroll    = true,
                BackColor     = Beige,
                Padding       = new Padding(10)
            };

            Controls.Add(pnlContent);
            Controls.Add(header);
        }

        // ── Главное меню — плитки ────────────────────────────────────────────

        private void ShowMenu()
        {
            pnlContent.Controls.Clear();

            var items = new (string icon, string label, Action action)[]
            {
                ("🚪", "Комнаты",       ShowRooms),
                ("🗓", "Расписание",    ShowSchedule),
                ("📋", "Записи",        ShowBookings),
                ("🍽", "Склад закусок", ShowSnacks),
                ("👤", "Сотрудники",    ShowEmployees),
                ("🎁", "Акции",         ShowPromotions),
            };

            int y = 10;
            foreach (var (icon, label, action) in items)
            {
                var tile = MakeTile(icon, label, action);
                tile.Location = new Point(10, y);
                pnlContent.Controls.Add(tile);
                y += 80;
            }
        }

        private Panel MakeTile(string icon, string label, Action onClick)
        {
            var p = new Panel
            {
                Size      = new Size(350, 66),
                BackColor = Ivory,
                Cursor    = Cursors.Hand
            };
            DrawRoundBorder(p);

            var lblIcon = new Label
            {
                Text      = icon,
                Font      = new Font("Segoe UI Emoji", 22f),
                ForeColor = TextDark,
                AutoSize  = false,
                Size      = new Size(56, 56),
                Location  = new Point(8, 5),
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblText = new Label
            {
                Text      = label,
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize  = false,
                Size      = new Size(270, 56),
                Location  = new Point(66, 5),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var lblArrow = new Label
            {
                Text      = "›",
                Font      = new Font("Segoe UI", 18f),
                ForeColor = Color.FromArgb(180, 150, 140),
                AutoSize  = false,
                Size      = new Size(24, 56),
                Location  = new Point(320, 5),
                TextAlign = ContentAlignment.MiddleCenter
            };

            p.Controls.AddRange([lblIcon, lblText, lblArrow]);

            // hover
            void Enter(object? s, EventArgs e) { p.BackColor = BtnPink; }
            void Leave(object? s, EventArgs e) { p.BackColor = Ivory; }
            void Click(object? s, EventArgs e) { onClick(); }

            foreach (Control c in new Control[] { p, lblIcon, lblText, lblArrow })
            {
                c.MouseEnter += Enter;
                c.MouseLeave += Leave;
                c.Click      += Click;
            }

            return p;
        }

        // ── Секции данных ────────────────────────────────────────────────────

        private void ShowRooms()
        {
            pnlContent.Controls.Clear();
            AddBackButton();

            try
            {
                var dt = Database.ExecuteQuery(@"
                    SELECT r.RoomName,
                           CASE WHEN EXISTS(SELECT 1 FROM Bookings b
                                WHERE b.RoomId=r.RoomId AND b.Status=N'Активна'
                                  AND GETDATE() BETWEEN b.StartTime AND b.EndTime)
                                THEN N'Занята' ELSE N'Свободна' END AS Status,
                           ISNULL((SELECT TOP 1 b.ClientName + ' до ' + FORMAT(b.EndTime,'HH:mm')
                                   FROM Bookings b WHERE b.RoomId=r.RoomId AND b.Status=N'Активна'
                                     AND GETDATE() BETWEEN b.StartTime AND b.EndTime
                                   ORDER BY b.EndTime), N'—') AS [Current],
                           r.PricePerHour
                    FROM Rooms r ORDER BY r.RoomId");

                int y = 60;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    bool busy  = row["Status"].ToString() == "Занята";
                    var  card  = MakeCard(
                        busy ? "🔴 " + row["RoomName"] : "🟢 " + row["RoomName"],
                        $"Статус: {row["Status"]}\nКлиент: {row["Current"]}\nЦена: {row["PricePerHour"]} руб/ч",
                        busy ? CardBusy : CardFree);
                    card.Location = new Point(10, y);
                    pnlContent.Controls.Add(card);
                    y += card.Height + 8;
                }
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void ShowSchedule()
        {
            pnlContent.Controls.Clear();
            AddBackButton();

            // выбор даты
            var dtpLabel = new Label { Text = "Дата:", AutoSize = true, Location = new Point(10, 62), ForeColor = TextDark };
            var dtp = new DateTimePicker
            {
                Format       = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy",
                Location     = new Point(60, 58),
                Size         = new Size(150, 30),
                Value        = DateTime.Today
            };
            var btnPrev  = MakeSmallBtn("◀", 218, 58);
            var btnToday = MakeSmallBtn("●", 254, 58);
            var btnNext  = MakeSmallBtn("▶", 290, 58);

            var cardsPanel = new Panel { Location = new Point(0, 100), Size = new Size(370, 2000), BackColor = Beige };
            pnlContent.Controls.AddRange([dtpLabel, dtp, btnPrev, btnToday, btnNext, cardsPanel]);

            void Reload()
            {
                cardsPanel.Controls.Clear();
                try
                {
                    var dt = Database.ExecuteQuery(@"
                        SELECT r.RoomName, b.ClientName, b.Phone,
                               FORMAT(b.StartTime,'HH:mm') AS T1,
                               FORMAT(b.EndTime,'HH:mm')   AS T2,
                               b.Status
                        FROM Bookings b JOIN Rooms r ON b.RoomId=r.RoomId
                        WHERE CAST(b.StartTime AS DATE)=@d AND b.Status!=N'Отменена'
                        ORDER BY b.StartTime",
                        [new Microsoft.Data.SqlClient.SqlParameter("@d", dtp.Value.Date)]);

                    int y = 4;
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        var card = MakeCard(
                            $"{row["T1"]}–{row["T2"]}  {row["RoomName"]}",
                            $"Клиент: {row["ClientName"]}\nТел: {row["Phone"]}\nСтатус: {row["Status"]}",
                            CardNorm);
                        card.Location = new Point(10, y);
                        cardsPanel.Controls.Add(card);
                        y += card.Height + 8;
                    }
                    if (dt.Rows.Count == 0)
                        cardsPanel.Controls.Add(new Label { Text = "Записей нет", AutoSize = true, Location = new Point(10, 4), ForeColor = TextDark });
                }
                catch (Exception ex) { ShowErr(ex); }
            }

            dtp.ValueChanged    += (_, _) => Reload();
            btnPrev.Click       += (_, _) => { dtp.Value = dtp.Value.AddDays(-1); };
            btnToday.Click      += (_, _) => { dtp.Value = DateTime.Today; };
            btnNext.Click       += (_, _) => { dtp.Value = dtp.Value.AddDays(1); };
            Reload();
        }

        private void ShowBookings()
        {
            pnlContent.Controls.Clear();
            AddBackButton();
            try
            {
                var dt = Database.ExecuteQuery(@"
                    SELECT r.RoomName, b.ClientName, b.Phone,
                           FORMAT(b.StartTime,'dd.MM HH:mm') AS T1,
                           FORMAT(b.EndTime,'HH:mm') AS T2
                    FROM Bookings b JOIN Rooms r ON b.RoomId=r.RoomId
                    WHERE b.Status=N'Активна' ORDER BY b.StartTime");
                int y = 60;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    var card = MakeCard(
                        $"{row["RoomName"]}",
                        $"Клиент: {row["ClientName"]}\nТел: {row["Phone"]}\n{row["T1"]} – {row["T2"]}",
                        CardNorm);
                    card.Location = new Point(10, y);
                    pnlContent.Controls.Add(card);
                    y += card.Height + 8;
                }
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void ShowSnacks()
        {
            pnlContent.Controls.Clear();
            AddBackButton();
            try
            {
                var dt = Database.ExecuteQuery("SELECT Name,Quantity,Unit,Price FROM Snacks ORDER BY Name");
                int y = 60;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    var card = MakeCard(
                        row["Name"].ToString()!,
                        $"Остаток: {row["Quantity"]} {row["Unit"]}\nЦена: {row["Price"]} руб.",
                        CardNorm);
                    card.Location = new Point(10, y);
                    pnlContent.Controls.Add(card);
                    y += card.Height + 8;
                }
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void ShowEmployees()
        {
            pnlContent.Controls.Clear();
            AddBackButton();
            try
            {
                var dt = Database.ExecuteQuery(@"
                    SELECT FullName, Position, Phone,
                           CASE IsWorking WHEN 1 THEN N'На смене' ELSE N'Не работает' END AS St,
                           IsWorking
                    FROM Employees ORDER BY IsWorking DESC, FullName");
                int y = 60;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    bool working = (bool)row["IsWorking"];
                    var card = MakeCard(
                        (working ? "✔ " : "— ") + row["FullName"],
                        $"Должность: {row["Position"]}\nТел: {row["Phone"]}\nСтатус: {row["St"]}",
                        working ? CardFree : CardNorm);
                    card.Location = new Point(10, y);
                    pnlContent.Controls.Add(card);
                    y += card.Height + 8;
                }
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void ShowPromotions()
        {
            pnlContent.Controls.Clear();
            AddBackButton();
            try
            {
                var dt = Database.ExecuteQuery(@"
                    SELECT Title, TargetType,
                           CASE WHEN Discount>0 THEN CAST(Discount AS NVARCHAR)+'%' ELSE 'Спец.' END AS Disc,
                           FORMAT(StartDate,'dd.MM.yy') AS D1,
                           FORMAT(EndDate,'dd.MM.yy')   AS D2,
                           IsActive
                    FROM Promotions
                    WHERE IsActive=1 AND StartDate<=CAST(GETDATE() AS DATE) AND EndDate>=CAST(GETDATE() AS DATE)
                    ORDER BY EndDate");
                int y = 60;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    var card = MakeCard(
                        "🎁 " + row["Title"],
                        $"Категория: {row["TargetType"]}  |  Скидка: {row["Disc"]}\n{row["D1"]} – {row["D2"]}",
                        Color.FromArgb(255, 245, 230));
                    card.Location = new Point(10, y);
                    pnlContent.Controls.Add(card);
                    y += card.Height + 8;
                }
                if (dt.Rows.Count == 0)
                    pnlContent.Controls.Add(new Label { Text = "Активных акций нет", AutoSize = true, Location = new Point(10, 60), ForeColor = TextDark });
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        // ── Вспомогательные контролы ─────────────────────────────────────────

        private void AddBackButton()
        {
            var btn = new Button
            {
                Text      = "← Назад",
                Location  = new Point(10, 10),
                Size      = new Size(100, 34),
                BackColor = BtnPink,
                ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Font      = new Font("Segoe UI", 9.5f)
            };
            btn.FlatAppearance.BorderSize  = 0;
            btn.Click += (_, _) => ShowMenu();
            pnlContent.Controls.Add(btn);
        }

        private static Button MakeSmallBtn(string text, int x, int y)
        {
            var b = new Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(32, 30),
                BackColor = BtnPink,
                ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static Panel MakeCard(string title, string body, Color bg)
        {
            var lines = body.Split('\n').Length;
            int h = 36 + lines * 20 + 8;

            var p = new Panel { Size = new Size(350, h), BackColor = bg };
            DrawRoundBorder(p);

            var lblTitle = new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize  = false,
                Size      = new Size(330, 22),
                Location  = new Point(10, 6)
            };
            var lblBody = new Label
            {
                Text      = body,
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(100, 75, 65),
                AutoSize  = false,
                Size      = new Size(330, lines * 20),
                Location  = new Point(10, 28)
            };
            p.Controls.AddRange([lblTitle, lblBody]);
            return p;
        }

        private static void DrawRoundBorder(Panel p)
        {
            p.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(210, 190, 170), 1f);
                using var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 8);
                e.Graphics.DrawPath(pen, path);
            };
        }

        private static GraphicsPath RoundRect(Rectangle r, int rad)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, rad * 2, rad * 2, 180, 90);
            path.AddArc(r.Right - rad * 2, r.Y, rad * 2, rad * 2, 270, 90);
            path.AddArc(r.Right - rad * 2, r.Bottom - rad * 2, rad * 2, rad * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - rad * 2, rad * 2, rad * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void ShowErr(Exception ex) =>
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
