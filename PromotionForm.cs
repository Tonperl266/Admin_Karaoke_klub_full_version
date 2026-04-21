using Microsoft.Data.SqlClient;

namespace Admin_Karaoke_klub
{
    public class PromotionForm : StyledForm
    {
        private readonly int _id;
        private TextBox txtTitle = null!, txtDesc = null!, txtDiscount = null!;
        private ComboBox cmbTarget = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;
        private PinkCheckBox chkActive = null!;

        public PromotionForm(int id = 0)
        {
            _id = id;
            BuildUI();
            if (_id > 0) LoadData();
        }

        private void LoadData()
        {
            var dt = Database.ExecuteQuery("SELECT * FROM Promotions WHERE PromotionId=@id",
                [new SqlParameter("@id", _id)]);
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtTitle.Text          = row["Title"].ToString()!;
            txtDesc.Text           = row["Description"].ToString()!;
            txtDiscount.Text       = row["Discount"].ToString()!;
            cmbTarget.SelectedItem = row["TargetType"].ToString();
            dtpStart.Value         = Convert.ToDateTime(row["StartDate"]);
            dtpEnd.Value           = Convert.ToDateTime(row["EndDate"]);
            chkActive.Checked      = (bool)row["IsActive"];
        }

        private void BuildUI()
        {
            Text       = _id == 0 ? "Новая акция" : "Редактировать акцию";
            ClientSize = new Size(420, 388);

            int lx = 15, fx = 140, fw = 255, y = 18, gap = 44;

            MakeLabel("Название:",   lx, y); txtTitle    = MakeTextBox(fx, y, fw);                          y += gap;
            MakeLabel("Категория:",  lx, y); cmbTarget   = MakeCombo(fx, y, 180, ["Комната","Закуска","Любая"]); y += gap;
            MakeLabel("Скидка (%):", lx, y); txtDiscount = MakeTextBox(fx, y, 80);                          y += gap;

            MakeLabel("Начало:", lx, y); dtpStart = MakeDatePicker(fx, y, 150); dtpStart.Value = DateTime.Today;            y += gap;
            MakeLabel("Конец:",  lx, y); dtpEnd   = MakeDatePicker(fx, y, 150); dtpEnd.Value   = DateTime.Today.AddMonths(1); y += gap;

            MakeLabel("Описание:", lx, y);
            txtDesc = MakeTextBox(fx, y, fw, 52, multi: true);
            y += 60;

            chkActive = MakeCheck("Акция активна", fx, y); y += gap;

            AddSeparator(y - 6);

            var btnOk     = MakeSaveButton(fx, y);
            var btnCancel = MakeCancelButton(fx + 120, y);
            btnOk.Click  += BtnOk_Click;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            { MessageBox.Show("Введите название акции."); return; }
            if (!int.TryParse(txtDiscount.Text, out int disc) || disc < 0 || disc > 100)
            { MessageBox.Show("Скидка — число от 0 до 100."); return; }
            if (dtpEnd.Value < dtpStart.Value)
            { MessageBox.Show("Дата окончания не может быть раньше начала."); return; }

            if (_id == 0)
                Database.ExecuteNonQuery(
                    "INSERT INTO Promotions (Title,Description,TargetType,Discount,StartDate,EndDate,IsActive) VALUES (@t,@d,@tt,@disc,@s,@e,@a)",
                    [new SqlParameter("@t",    txtTitle.Text.Trim()),
                     new SqlParameter("@d",    txtDesc.Text.Trim()),
                     new SqlParameter("@tt",   cmbTarget.SelectedItem!.ToString()!),
                     new SqlParameter("@disc", disc),
                     new SqlParameter("@s",    dtpStart.Value.Date),
                     new SqlParameter("@e",    dtpEnd.Value.Date),
                     new SqlParameter("@a",    chkActive.Checked)]);
            else
                Database.ExecuteNonQuery(
                    "UPDATE Promotions SET Title=@t,Description=@d,TargetType=@tt,Discount=@disc,StartDate=@s,EndDate=@e,IsActive=@a WHERE PromotionId=@id",
                    [new SqlParameter("@t",    txtTitle.Text.Trim()),
                     new SqlParameter("@d",    txtDesc.Text.Trim()),
                     new SqlParameter("@tt",   cmbTarget.SelectedItem!.ToString()!),
                     new SqlParameter("@disc", disc),
                     new SqlParameter("@s",    dtpStart.Value.Date),
                     new SqlParameter("@e",    dtpEnd.Value.Date),
                     new SqlParameter("@a",    chkActive.Checked),
                     new SqlParameter("@id",   _id)]);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
