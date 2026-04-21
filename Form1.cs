using Microsoft.Data.SqlClient;
using System.Data;

namespace Admin_Karaoke_klub
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadRooms();
            LoadBookings();
            LoadSnacks();
            LoadEmployees();
            LoadPromotions();
        }

        // ─── КОМНАТЫ ──────────────────────────────────────────────────────────

        private void LoadRooms()
        {
            try
            {
                string sql = @"
                    SELECT
                        r.RoomId                        AS [№],
                        r.RoomName                      AS [Комната],
                        r.Capacity                      AS [Вместимость (чел.)],
                        r.PricePerHour                  AS [Цена/час (руб.)],
                        ISNULL((
                            SELECT COUNT(*) FROM Bookings b
                            WHERE b.RoomId = r.RoomId
                              AND b.Status = N'Активна'
                              AND GETDATE() BETWEEN b.StartTime AND b.EndTime
                        ), 0)                           AS [Сейчас занята],
                        ISNULL((
                            SELECT COUNT(*) FROM Bookings b
                            WHERE b.RoomId = r.RoomId
                              AND b.Status = N'Активна'
                        ), 0)                           AS [Всего броней],
                        ISNULL((
                            SELECT TOP 1
                                b.ClientName + N'  до ' + FORMAT(b.EndTime,'HH:mm dd.MM')
                            FROM Bookings b
                            WHERE b.RoomId = r.RoomId
                              AND b.Status = N'Активна'
                              AND GETDATE() BETWEEN b.StartTime AND b.EndTime
                            ORDER BY b.EndTime
                        ), N'—')                        AS [Текущий клиент / до],
                        ISNULL((
                            SELECT TOP 1
                                b.ClientName + N'  с ' + FORMAT(b.StartTime,'HH:mm dd.MM')
                            FROM Bookings b
                            WHERE b.RoomId = r.RoomId
                              AND b.Status = N'Активна'
                              AND b.StartTime > GETDATE()
                            ORDER BY b.StartTime
                        ), N'—')                        AS [Следующая бронь],
                        CASE
                            WHEN EXISTS (
                                SELECT 1 FROM Bookings b
                                WHERE b.RoomId = r.RoomId
                                  AND b.Status = N'Активна'
                                  AND GETDATE() BETWEEN b.StartTime AND b.EndTime
                            ) THEN N'🔴 Занята'
                            ELSE N'🟢 Свободна'
                        END                             AS [Статус]
                    FROM Rooms r
                    ORDER BY r.RoomId";

                dgvRooms.DataSource = Database.ExecuteQuery(sql);
                dgvRooms.AutoResizeColumns();
                ColorRoomRows();

                int total = dgvRooms.Rows.Count;
                int busy  = dgvRooms.Rows.Cast<DataGridViewRow>()
                    .Count(r => r.Cells["Статус"].Value?.ToString()?.Contains("Занята") == true);
                lblRoomsCount.Text = $"Комнат всего: {total}   |   Занято: {busy}   |   Свободно: {total - busy}";
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ColorRoomRows()
        {
            foreach (DataGridViewRow row in dgvRooms.Rows)
            {
                bool busy = row.Cells["Статус"].Value?.ToString()?.Contains("Занята") == true;
                row.DefaultCellStyle.BackColor = busy
                    ? Color.FromArgb(255, 225, 215)
                    : Color.FromArgb(220, 240, 220);
            }
        }

        // ─── РАСПИСАНИЕ КОМНАТ ────────────────────────────────────────────────

        private void LoadSchedule()
        {
            try
            {
                DateTime date = dtpScheduleDate.Value.Date;

                // получаем RoomId из выбранного элемента
                int? roomId = null;
                if (cmbScheduleRoom.SelectedItem != null)
                {
                    var prop = cmbScheduleRoom.SelectedItem.GetType().GetProperty("RoomId");
                    if (prop != null)
                    {
                        int rid = (int)prop.GetValue(cmbScheduleRoom.SelectedItem)!;
                        if (rid > 0) roomId = rid;
                    }
                }

                string roomFilter = roomId.HasValue ? "AND b.RoomId = @roomId" : "";
                string sql = $@"
                    SELECT
                        r.RoomName                              AS [Комната],
                        b.ClientName                           AS [Клиент],
                        b.Phone                                AS [Телефон],
                        FORMAT(b.StartTime,'HH:mm')            AS [Начало],
                        FORMAT(b.EndTime,  'HH:mm')            AS [Конец],
                        CAST(DATEDIFF(MINUTE,b.StartTime,b.EndTime)/60.0 AS DECIMAL(4,1)) AS [Часов],
                        b.Status                               AS [Статус]
                    FROM Bookings b
                    JOIN Rooms r ON b.RoomId = r.RoomId
                    WHERE CAST(b.StartTime AS DATE) = @date
                      AND b.Status != N'Отменена'
                      {roomFilter}
                    ORDER BY b.StartTime, r.RoomId";

                var ps = new List<SqlParameter> { new("@date", date) };
                if (roomId.HasValue) ps.Add(new SqlParameter("@roomId", roomId.Value));

                dgvSchedule.DataSource = Database.ExecuteQuery(sql, ps.ToArray());
                dgvSchedule.AutoResizeColumns();
                lblScheduleInfo.Text = $"Записей на {date:dd.MM.yyyy}: {dgvSchedule.Rows.Count}";

                foreach (DataGridViewRow row in dgvSchedule.Rows)
                {
                    string status = row.Cells["Статус"].Value?.ToString() ?? "";
                    row.DefaultCellStyle.BackColor = status switch
                    {
                        "Активна"   => Color.FromArgb(255, 252, 245),
                        "Завершена" => Color.FromArgb(235, 245, 235),
                        _           => Color.FromArgb(255, 245, 245)
                    };
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dtpScheduleDate_ValueChanged(object sender, EventArgs e) => LoadSchedule();
        private void cmbScheduleRoom_SelectedIndexChanged(object sender, EventArgs e) => LoadSchedule();

        private void btnSchedulePrev_Click(object sender, EventArgs e)
        {
            dtpScheduleDate.Value = dtpScheduleDate.Value.AddDays(-1);
        }
        private void btnScheduleNext_Click(object sender, EventArgs e)
        {
            dtpScheduleDate.Value = dtpScheduleDate.Value.AddDays(1);
        }
        private void btnScheduleToday_Click(object sender, EventArgs e)
        {
            dtpScheduleDate.Value = DateTime.Today;
        }

        // ─── БРОНИРОВАНИЯ ─────────────────────────────────────────────────────

        private void LoadBookings()
        {
            try
            {
                string sql = @"
                    SELECT 
                        b.BookingId        AS [№],
                        r.RoomName         AS [Комната],
                        b.ClientName       AS [Клиент],
                        b.Phone            AS [Телефон],
                        FORMAT(b.StartTime,'dd.MM.yyyy HH:mm') AS [Начало],
                        FORMAT(b.EndTime,  'dd.MM.yyyy HH:mm') AS [Конец],
                        b.Status           AS [Статус]
                    FROM Bookings b
                    JOIN Rooms r ON b.RoomId = r.RoomId
                    WHERE b.Status = N'Активна'
                    ORDER BY b.StartTime";

                dgvBookings.DataSource = Database.ExecuteQuery(sql);
                dgvBookings.AutoResizeColumns();
                lblBookingsCount.Text = $"Активных записей: {dgvBookings.Rows.Count}";
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnAddBooking_Click(object sender, EventArgs e)
        {
            using var dlg = new BookingForm();
            if (dlg.ShowDialog() == DialogResult.OK) { LoadBookings(); LoadRooms(); LoadSchedule(); }
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null) return;
            int id = (int)dgvBookings.CurrentRow.Cells["№"].Value;
            if (MessageBox.Show("Отменить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Database.ExecuteNonQuery(
                    "UPDATE Bookings SET Status=N'Отменена' WHERE BookingId=@id",
                    [new SqlParameter("@id", id)]);
                LoadBookings(); LoadRooms(); LoadSchedule();
            }
        }

        private void btnCompleteBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null) return;
            int id = (int)dgvBookings.CurrentRow.Cells["№"].Value;
            Database.ExecuteNonQuery(
                "UPDATE Bookings SET Status=N'Завершена' WHERE BookingId=@id",
                [new SqlParameter("@id", id)]);
            LoadBookings(); LoadRooms(); LoadSchedule();
        }

        private void btnShowAllBookings_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"
                    SELECT 
                        b.BookingId        AS [№],
                        r.RoomName         AS [Комната],
                        b.ClientName       AS [Клиент],
                        b.Phone            AS [Телефон],
                        FORMAT(b.StartTime,'dd.MM.yyyy HH:mm') AS [Начало],
                        FORMAT(b.EndTime,  'dd.MM.yyyy HH:mm') AS [Конец],
                        b.Status           AS [Статус]
                    FROM Bookings b
                    JOIN Rooms r ON b.RoomId = r.RoomId
                    ORDER BY b.StartTime DESC";
                dgvBookings.DataSource = Database.ExecuteQuery(sql);
                dgvBookings.AutoResizeColumns();
                lblBookingsCount.Text = $"Всего записей: {dgvBookings.Rows.Count}";
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ─── ЗАКУСКИ ──────────────────────────────────────────────────────────

        private void LoadSnacks()
        {
            try
            {
                string sql = @"
                    SELECT 
                        SnackId  AS [№],
                        Name     AS [Название],
                        Quantity AS [Количество],
                        Unit     AS [Ед.изм.],
                        Price    AS [Цена (руб.)]
                    FROM Snacks
                    ORDER BY Name";
                dgvSnacks.DataSource = Database.ExecuteQuery(sql);
                dgvSnacks.AutoResizeColumns();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnAddSnack_Click(object sender, EventArgs e)
        {
            using var dlg = new SnackForm();
            if (dlg.ShowDialog() == DialogResult.OK) LoadSnacks();
        }

        private void btnEditSnack_Click(object sender, EventArgs e)
        {
            if (dgvSnacks.CurrentRow == null) return;
            int id = (int)dgvSnacks.CurrentRow.Cells["№"].Value;
            using var dlg = new SnackForm(id);
            if (dlg.ShowDialog() == DialogResult.OK) LoadSnacks();
        }

        private void btnDeleteSnack_Click(object sender, EventArgs e)
        {
            if (dgvSnacks.CurrentRow == null) return;
            int id = (int)dgvSnacks.CurrentRow.Cells["№"].Value;
            if (MessageBox.Show("Удалить позицию?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Database.ExecuteNonQuery("DELETE FROM Snacks WHERE SnackId=@id",
                    [new SqlParameter("@id", id)]);
                LoadSnacks();
            }
        }

        // ─── СОТРУДНИКИ ───────────────────────────────────────────────────────

        private void LoadEmployees()
        {
            try
            {
                bool onlyWorking = chkOnlyWorking.Checked;
                string filter = onlyWorking ? "WHERE IsWorking = 1" : "";
                string sql = $@"
                    SELECT 
                        EmployeeId AS [№],
                        FullName   AS [ФИО],
                        Position   AS [Должность],
                        Phone      AS [Телефон],
                        CASE IsWorking WHEN 1 THEN N'✔ Работает' ELSE N'— Не работает' END AS [Статус]
                    FROM Employees
                    {filter}
                    ORDER BY FullName";
                dgvEmployees.DataSource = Database.ExecuteQuery(sql);
                dgvEmployees.AutoResizeColumns();
                lblEmployeesCount.Text = onlyWorking
                    ? $"Сейчас на смене: {dgvEmployees.Rows.Count}"
                    : $"Всего сотрудников: {dgvEmployees.Rows.Count}";
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void chkOnlyWorking_CheckedChanged(object sender, EventArgs e) => LoadEmployees();

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            using var dlg = new EmployeeForm();
            if (dlg.ShowDialog() == DialogResult.OK) LoadEmployees();
        }

        private void btnEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null) return;
            int id = (int)dgvEmployees.CurrentRow.Cells["№"].Value;
            using var dlg = new EmployeeForm(id);
            if (dlg.ShowDialog() == DialogResult.OK) LoadEmployees();
        }

        private void btnToggleWork_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null) return;
            int id = (int)dgvEmployees.CurrentRow.Cells["№"].Value;
            Database.ExecuteNonQuery(
                "UPDATE Employees SET IsWorking = 1 - IsWorking WHERE EmployeeId=@id",
                [new SqlParameter("@id", id)]);
            LoadEmployees();
        }

        // ─── АКЦИИ ────────────────────────────────────────────────────────────

        private void LoadPromotions()
        {
            try
            {
                bool onlyActive = chkOnlyActive.Checked;
                string filter = onlyActive
                    ? "WHERE IsActive = 1 AND StartDate <= CAST(GETDATE() AS DATE) AND EndDate >= CAST(GETDATE() AS DATE)"
                    : "";
                string sql = $@"
                    SELECT
                        PromotionId  AS [№],
                        Title        AS [Название],
                        TargetType   AS [Категория],
                        CASE WHEN Discount > 0 THEN CAST(Discount AS NVARCHAR) + N'%' ELSE N'Спец. условие' END AS [Скидка],
                        Description  AS [Описание],
                        FORMAT(StartDate,'dd.MM.yyyy') AS [Начало],
                        FORMAT(EndDate,  'dd.MM.yyyy') AS [Конец],
                        CASE IsActive WHEN 1 THEN N'✔ Активна' ELSE N'— Неактивна' END AS [Статус]
                    FROM Promotions
                    {filter}
                    ORDER BY IsActive DESC, EndDate";

                dgvPromotions.DataSource = Database.ExecuteQuery(sql);
                dgvPromotions.AutoResizeColumns();
                ColorPromoRows();

                int total  = dgvPromotions.Rows.Count;
                int active = dgvPromotions.Rows.Cast<DataGridViewRow>()
                    .Count(r => r.Cells["Статус"].Value?.ToString()?.Contains("Активна") == true);
                lblPromotionsCount.Text = onlyActive
                    ? $"Активных акций: {active}"
                    : $"Всего акций: {total}   |   Активных: {active}";
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ColorPromoRows()
        {
            foreach (DataGridViewRow row in dgvPromotions.Rows)
            {
                bool active = row.Cells["Статус"].Value?.ToString()?.Contains("Активна") == true;
                row.DefaultCellStyle.BackColor = active
                    ? Color.FromArgb(255, 252, 245)
                    : Color.FromArgb(240, 238, 235);
                row.DefaultCellStyle.ForeColor = active
                    ? Color.FromArgb(80, 60, 50)
                    : Color.FromArgb(160, 145, 135);
            }
        }

        private void chkOnlyActive_CheckedChanged(object sender, EventArgs e) => LoadPromotions();

        private void btnAddPromo_Click(object sender, EventArgs e)
        {
            using var dlg = new PromotionForm();
            if (dlg.ShowDialog() == DialogResult.OK) LoadPromotions();
        }

        private void btnEditPromo_Click(object sender, EventArgs e)
        {
            if (dgvPromotions.CurrentRow == null) return;
            int id = (int)dgvPromotions.CurrentRow.Cells["№"].Value;
            using var dlg = new PromotionForm(id);
            if (dlg.ShowDialog() == DialogResult.OK) LoadPromotions();
        }

        private void btnTogglePromo_Click(object sender, EventArgs e)
        {
            if (dgvPromotions.CurrentRow == null) return;
            int id = (int)dgvPromotions.CurrentRow.Cells["№"].Value;
            Database.ExecuteNonQuery(
                "UPDATE Promotions SET IsActive = 1 - IsActive WHERE PromotionId=@id",
                [new SqlParameter("@id", id)]);
            LoadPromotions();
        }

        private void btnDeletePromo_Click(object sender, EventArgs e)
        {
            if (dgvPromotions.CurrentRow == null) return;
            int id = (int)dgvPromotions.CurrentRow.Cells["№"].Value;
            if (MessageBox.Show("Удалить акцию?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Database.ExecuteNonQuery("DELETE FROM Promotions WHERE PromotionId=@id",
                    [new SqlParameter("@id", id)]);
                LoadPromotions();
            }
        }

        // ─── ОБНОВИТЬ ВСЁ ─────────────────────────────────────────────────────

        private void btnRefresh_Click(object sender, EventArgs e) => LoadAllData();

        private static void ShowError(Exception ex) =>
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка БД",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
