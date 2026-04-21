namespace Admin_Karaoke_klub
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        // ── Palette ─────────────────────────────────────────────────────────
        private static readonly Color Beige      = Color.FromArgb(245, 235, 220);
        private static readonly Color Ivory      = Color.FromArgb(255, 250, 240);
        private static readonly Color BtnPink    = Color.FromArgb(240, 190, 190);
        private static readonly Color BtnPinkHov = Color.FromArgb(230, 170, 170);
        private static readonly Color TextDark   = Color.FromArgb(80, 60, 50);
        private static readonly Color GridHeader = Color.FromArgb(235, 215, 195);
        private static readonly Color GridRow    = Color.FromArgb(255, 252, 245);
        private static readonly Color GridAlt    = Color.FromArgb(250, 243, 232);
        private static readonly Color Border     = Color.FromArgb(210, 190, 170);

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Text = "Karaoke Club — Администратор";
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.BackColor = Beige;

            // ── Header ──────────────────────────────────────────────────────
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Ivory };
            pnlHeader.Paint += (s, e) => e.Graphics.DrawLine(new System.Drawing.Pen(Border, 1),
                0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);

            btnRefresh = MakeButton("↻  Обновить", 1055, 14, 120);
            btnRefresh.Click += btnRefresh_Click;

            btnMobile = MakeButton("📱  Мобильный", 920, 14, 125);
            btnMobile.Click += (_, _) => new MobileForm().Show();

            // кнопки добавляем ДО сакуры — они окажутся поверх неё
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(btnMobile);

            // сакура поверх фона, но под кнопками (добавляем последней и отправляем назад)
            var sakura = new SakuraControl
            {
                Location = new System.Drawing.Point(0, 0),
                Size     = new System.Drawing.Size(1200, 60),
                Anchor   = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom
            };
            pnlHeader.Controls.Add(sakura);
            sakura.SendToBack();

            // ── TabControl ──────────────────────────────────────────────────
            var tabs = new GlowTabControl
            {
                Dock    = DockStyle.Fill,
                Font    = new System.Drawing.Font("Segoe UI", 10f),
                Padding = new System.Drawing.Point(16, 6)
            };

            tabs.TabPages.Add(BuildRoomsTab());
            tabs.TabPages.Add(BuildScheduleTab());
            tabs.TabPages.Add(BuildBookingsTab());
            tabs.TabPages.Add(BuildSnacksTab());
            tabs.TabPages.Add(BuildEmployeesTab());
            tabs.TabPages.Add(BuildPromotionsTab());

            this.Controls.Add(tabs);
            this.Controls.Add(pnlHeader);
        }

        // ── TAB: Комнаты ────────────────────────────────────────────────────
        private TabPage BuildRoomsTab()
        {
            var tab = MakeTab("Комнаты");
            var pnlTop = MakeToolbar();
            lblRoomsCount = new Label { AutoSize = true, Location = new System.Drawing.Point(12, 14), ForeColor = TextDark, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };
            pnlTop.Controls.Add(lblRoomsCount);
            dgvRooms = MakeGrid();
            tab.Controls.Add(dgvRooms);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        // ── TAB: Расписание ─────────────────────────────────────────────────
        private TabPage BuildScheduleTab()
        {
            var tab = MakeTab("Расписание");

            // toolbar с фильтрами
            var pnlTop = MakeToolbar();
            pnlTop.Height = 52;

            var lblDate = new Label { Text = "Дата:", AutoSize = true, Location = new System.Drawing.Point(12, 16), ForeColor = TextDark };

            dtpScheduleDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy",
                Location = new System.Drawing.Point(55, 12),
                Size = new System.Drawing.Size(130, 28),
                Value = DateTime.Today,
                CalendarMonthBackground = Ivory,
                CalendarForeColor = TextDark
            };
            dtpScheduleDate.ValueChanged += dtpScheduleDate_ValueChanged;

            btnSchedulePrev  = MakeButton("◀", 195, 12, 36);
            btnScheduleToday = MakeButton("Сегодня", 237, 12, 80);
            btnScheduleNext  = MakeButton("▶", 323, 12, 36);
            btnSchedulePrev.Click  += btnSchedulePrev_Click;
            btnScheduleToday.Click += btnScheduleToday_Click;
            btnScheduleNext.Click  += btnScheduleNext_Click;

            var lblRoom = new Label { Text = "Комната:", AutoSize = true, Location = new System.Drawing.Point(380, 16), ForeColor = TextDark };

            cmbScheduleRoom = new ComboBox
            {
                Location = new System.Drawing.Point(450, 12),
                Size = new System.Drawing.Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Ivory,
                ForeColor = TextDark
            };
            cmbScheduleRoom.SelectedIndexChanged += cmbScheduleRoom_SelectedIndexChanged;

            lblScheduleInfo = new Label { AutoSize = true, Location = new System.Drawing.Point(670, 16), ForeColor = TextDark, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };

            pnlTop.Controls.AddRange([lblDate, dtpScheduleDate, btnSchedulePrev, btnScheduleToday, btnScheduleNext, lblRoom, cmbScheduleRoom, lblScheduleInfo]);

            dgvSchedule = MakeGrid();
            tab.Controls.Add(dgvSchedule);
            tab.Controls.Add(pnlTop);

            // загружаем комнаты в комбобокс при первом показе вкладки
            tab.Enter += (s, e) => LoadScheduleRooms();

            return tab;
        }

        private void LoadScheduleRooms()
        {
            if (cmbScheduleRoom.Items.Count > 0) return;
            try
            {
                var dt = Database.ExecuteQuery("SELECT RoomId, RoomName FROM Rooms ORDER BY RoomId");
                cmbScheduleRoom.Items.Clear();
                cmbScheduleRoom.Items.Add(new { RoomId = 0, RoomName = "— Все комнаты —" });
                foreach (System.Data.DataRow row in dt.Rows)
                    cmbScheduleRoom.Items.Add(new { RoomId = (int)row["RoomId"], RoomName = row["RoomName"].ToString() });
                cmbScheduleRoom.DisplayMember = "RoomName";
                cmbScheduleRoom.ValueMember   = "RoomId";
                cmbScheduleRoom.SelectedIndex = 0;
            }
            catch { }
        }

        // ── TAB: Записи ─────────────────────────────────────────────────────
        private TabPage BuildBookingsTab()
        {
            var tab = MakeTab("Записи");
            var pnlTop = MakeToolbar();
            lblBookingsCount = new Label { AutoSize = true, Location = new System.Drawing.Point(12, 14), ForeColor = TextDark, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };
            btnAddBooking      = MakeButton("+ Добавить",  180, 8, 115); btnAddBooking.Click      += btnAddBooking_Click;
            btnCompleteBooking = MakeButton("✔ Завершить", 305, 8, 115); btnCompleteBooking.Click += btnCompleteBooking_Click;
            btnCancelBooking   = MakeButton("✖ Отменить",  430, 8, 115); btnCancelBooking.Click   += btnCancelBooking_Click;
            btnShowAllBookings = MakeButton("Все записи",  555, 8, 115); btnShowAllBookings.Click += btnShowAllBookings_Click;
            pnlTop.Controls.AddRange([lblBookingsCount, btnAddBooking, btnCompleteBooking, btnCancelBooking, btnShowAllBookings]);
            dgvBookings = MakeGrid();
            tab.Controls.Add(dgvBookings);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        // ── TAB: Закуски ────────────────────────────────────────────────────
        private TabPage BuildSnacksTab()
        {
            var tab = MakeTab("Склад закусок");
            var pnlTop = MakeToolbar();
            btnAddSnack    = MakeButton("+ Добавить", 12,  8, 115); btnAddSnack.Click    += btnAddSnack_Click;
            btnEditSnack   = MakeButton("✎ Изменить", 137, 8, 115); btnEditSnack.Click   += btnEditSnack_Click;
            btnDeleteSnack = MakeButton("✖ Удалить",  262, 8, 115); btnDeleteSnack.Click += btnDeleteSnack_Click;
            pnlTop.Controls.AddRange([btnAddSnack, btnEditSnack, btnDeleteSnack]);
            dgvSnacks = MakeGrid();
            tab.Controls.Add(dgvSnacks);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        // ── TAB: Сотрудники ─────────────────────────────────────────────────
        private TabPage BuildEmployeesTab()
        {
            var tab = MakeTab("Сотрудники");
            var pnlTop = MakeToolbar();
            lblEmployeesCount = new Label { AutoSize = true, Location = new System.Drawing.Point(12, 14), ForeColor = TextDark, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };
            chkOnlyWorking = new PinkCheckBox { Text = "Только на смене", AutoSize = true, Location = new System.Drawing.Point(210, 9), ForeColor = TextDark, Checked = true };
            chkOnlyWorking.CheckedChanged += chkOnlyWorking_CheckedChanged;
            btnAddEmployee  = MakeButton("+ Добавить", 370, 8, 115); btnAddEmployee.Click  += btnAddEmployee_Click;
            btnEditEmployee = MakeButton("✎ Изменить", 495, 8, 115); btnEditEmployee.Click += btnEditEmployee_Click;
            btnToggleWork   = MakeButton("⇄ Смена",    620, 8, 115); btnToggleWork.Click   += btnToggleWork_Click;
            pnlTop.Controls.AddRange([lblEmployeesCount, chkOnlyWorking, btnAddEmployee, btnEditEmployee, btnToggleWork]);
            dgvEmployees = MakeGrid();
            tab.Controls.Add(dgvEmployees);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        // ── TAB: Акции ──────────────────────────────────────────────────────
        private TabPage BuildPromotionsTab()
        {
            var tab = MakeTab("Акции");
            var pnlTop = MakeToolbar();

            lblPromotionsCount = new Label { AutoSize = true, Location = new System.Drawing.Point(12, 14), ForeColor = TextDark, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };

            chkOnlyActive = new PinkCheckBox { Text = "Только активные", AutoSize = true, Location = new System.Drawing.Point(230, 9), ForeColor = TextDark, Checked = true };
            chkOnlyActive.CheckedChanged += chkOnlyActive_CheckedChanged;

            btnAddPromo    = MakeButton("+ Добавить", 400, 8, 115); btnAddPromo.Click    += btnAddPromo_Click;
            btnEditPromo   = MakeButton("✎ Изменить", 525, 8, 115); btnEditPromo.Click   += btnEditPromo_Click;
            btnTogglePromo = MakeButton("⇄ Вкл/Выкл", 650, 8, 115); btnTogglePromo.Click += btnTogglePromo_Click;
            btnDeletePromo = MakeButton("✖ Удалить",  775, 8, 115); btnDeletePromo.Click += btnDeletePromo_Click;

            pnlTop.Controls.AddRange([lblPromotionsCount, chkOnlyActive, btnAddPromo, btnEditPromo, btnTogglePromo, btnDeletePromo]);

            dgvPromotions = MakeGrid();
            tab.Controls.Add(dgvPromotions);
            tab.Controls.Add(pnlTop);
            return tab;
        }

        // ── Helpers ─────────────────────────────────────────────────────────
        private static TabPage MakeTab(string title) =>
            new TabPage(title) { BackColor = Beige, UseVisualStyleBackColor = false };

        private static Panel MakeToolbar()
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Ivory };
            p.Paint += (s, e) => e.Graphics.DrawLine(new System.Drawing.Pen(Border, 1), 0, p.Height - 1, p.Width, p.Height - 1);
            return p;
        }

        private static Button MakeButton(string text, int x, int y, int width = 120)
        {
            var btn = new Button
            {
                Text = text,
                Size = new System.Drawing.Size(width, 30),
                Location = new System.Drawing.Point(x, y),
                BackColor = BtnPink,
                ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new System.Drawing.Font("Segoe UI", 9f)
            };
            btn.FlatAppearance.BorderColor = BtnPinkHov;
            btn.FlatAppearance.BorderSize = 1;
            btn.MouseEnter += (s, e) => btn.BackColor = BtnPinkHov;
            btn.MouseLeave += (s, e) => btn.BackColor = BtnPink;
            return btn;
        }

        private static DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = GridRow,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                GridColor = Border,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = GridAlt }
            };

            // строки
            dgv.DefaultCellStyle.BackColor          = GridRow;
            dgv.DefaultCellStyle.ForeColor          = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 215, 195);
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.DefaultCellStyle.Padding            = new Padding(4, 3, 4, 3);

            // заголовки — SelectionBackColor = тот же бежевый, чтобы не было синего
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor          = GridHeader,
                ForeColor          = TextDark,
                SelectionBackColor = GridHeader,
                SelectionForeColor = TextDark,
                Font               = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold),
                Padding            = new Padding(4, 4, 4, 4),
                Alignment          = DataGridViewContentAlignment.MiddleLeft
            };

            // ручная отрисовка заголовков — полностью убирает системный синий hover/press
            dgv.CellPainting += (s, e) =>
            {
                if (e.RowIndex != -1) return;
                e.Graphics.FillRectangle(new SolidBrush(GridHeader), e.CellBounds);
                e.Graphics.DrawLine(new System.Drawing.Pen(Border, 1),
                    e.CellBounds.Left, e.CellBounds.Bottom - 1,
                    e.CellBounds.Right, e.CellBounds.Bottom - 1);
                if (e.Value != null)
                {
                    var fmt = new StringFormat
                    {
                        Alignment     = StringAlignment.Near,
                        LineAlignment = StringAlignment.Center
                    };
                    var rect = new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y,
                                             e.CellBounds.Width - 5, e.CellBounds.Height);
                    e.Graphics.DrawString(e.Value.ToString(),
                        new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold),
                        new SolidBrush(TextDark), rect, fmt);
                }
                e.Handled = true;
            };

            dgv.RowTemplate.Height = 30;
            return dgv;
        }

        // ── Controls ────────────────────────────────────────────────────────
        private Button btnRefresh = null!;
        private Button btnMobile  = null!;

        private DataGridView dgvRooms = null!;
        private Label lblRoomsCount = null!;

        private DataGridView dgvSchedule = null!;
        private DateTimePicker dtpScheduleDate = null!;
        private ComboBox cmbScheduleRoom = null!;
        private Label lblScheduleInfo = null!;
        private Button btnSchedulePrev = null!, btnScheduleNext = null!, btnScheduleToday = null!;

        private DataGridView dgvBookings = null!;
        private Label lblBookingsCount = null!;
        private Button btnAddBooking = null!, btnCancelBooking = null!, btnCompleteBooking = null!, btnShowAllBookings = null!;

        private DataGridView dgvSnacks = null!;
        private Button btnAddSnack = null!, btnEditSnack = null!, btnDeleteSnack = null!;

        private DataGridView dgvEmployees = null!;
        private Label lblEmployeesCount = null!;
        private PinkCheckBox chkOnlyWorking = null!;
        private Button btnAddEmployee = null!, btnEditEmployee = null!, btnToggleWork = null!;

        private DataGridView dgvPromotions = null!;
        private Label lblPromotionsCount = null!;
        private PinkCheckBox chkOnlyActive = null!;
        private Button btnAddPromo = null!, btnEditPromo = null!, btnTogglePromo = null!, btnDeletePromo = null!;
    }
}
