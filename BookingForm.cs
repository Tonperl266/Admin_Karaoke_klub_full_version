using Microsoft.Data.SqlClient;

namespace Admin_Karaoke_klub
{
    public class BookingForm : StyledForm
    {
        private ComboBox cmbRoom = null!;
        private TextBox txtClient = null!, txtPhone = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;

        public BookingForm()
        {
            BuildUI();
            LoadRooms();
        }

        private void LoadRooms()
        {
            var dt = Database.ExecuteQuery("SELECT RoomId, RoomName FROM Rooms ORDER BY RoomName");
            cmbRoom.DataSource    = dt;
            cmbRoom.DisplayMember = "RoomName";
            cmbRoom.ValueMember   = "RoomId";
        }

        private void BuildUI()
        {
            Text       = "Новая запись";
            ClientSize = new Size(390, 300);

            int lx = 15, fx = 130, fw = 235, y = 18, gap = 44;

            MakeLabel("Комната:", lx, y);
            cmbRoom = MakeCombo(fx, y, fw, []);
            y += gap;

            MakeLabel("Клиент:",  lx, y); txtClient = MakeTextBox(fx, y, fw); y += gap;
            MakeLabel("Телефон:", lx, y); txtPhone  = MakeTextBox(fx, y, fw); y += gap;

            MakeLabel("Начало:", lx, y);
            dtpStart = MakeDatePicker(fx, y, fw, "dd.MM.yyyy HH:mm");
            dtpStart.ShowUpDown = true;
            dtpStart.Value = DateTime.Now;
            y += gap;

            MakeLabel("Конец:", lx, y);
            dtpEnd = MakeDatePicker(fx, y, fw, "dd.MM.yyyy HH:mm");
            dtpEnd.ShowUpDown = true;
            dtpEnd.Value = DateTime.Now.AddHours(2);
            y += gap;

            AddSeparator(y - 6);

            var btnOk     = MakeSaveButton(fx, y);
            var btnCancel = MakeCancelButton(fx + 120, y);
            btnOk.Click  += BtnOk_Click;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClient.Text)) { MessageBox.Show("Введите имя клиента."); return; }
            if (dtpEnd.Value <= dtpStart.Value) { MessageBox.Show("Время окончания должно быть позже начала."); return; }

            Database.ExecuteNonQuery(
                "INSERT INTO Bookings (RoomId,ClientName,Phone,StartTime,EndTime,Status) VALUES (@r,@c,@p,@s,@e,N'Активна')",
                [new SqlParameter("@r", cmbRoom.SelectedValue!),
                 new SqlParameter("@c", txtClient.Text.Trim()),
                 new SqlParameter("@p", txtPhone.Text.Trim()),
                 new SqlParameter("@s", dtpStart.Value),
                 new SqlParameter("@e", dtpEnd.Value)]);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
