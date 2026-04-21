using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Admin_Karaoke_klub
{
    public class EmployeeForm : StyledForm
    {
        private readonly int _id;
        private TextBox txtName = null!, txtPosition = null!;
        private MaskedTextBox txtPhone = null!;
        private PinkCheckBox chkWorking = null!;

        public EmployeeForm(int id = 0)
        {
            _id = id;
            BuildUI();
            if (_id > 0) LoadData();
        }

        private void LoadData()
        {
            var dt = Database.ExecuteQuery("SELECT * FROM Employees WHERE EmployeeId=@id",
                [new SqlParameter("@id", _id)]);
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtName.Text       = row["FullName"].ToString();
            txtPosition.Text   = row["Position"].ToString();
            
            // Устанавливаем телефон в MaskedTextBox
            string phone = row["Phone"].ToString();
            if (!string.IsNullOrEmpty(phone))
            {
                // Убираем все нецифровые символы для установки в маску
                string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
                if (digitsOnly.Length >= 10)
                {
                    // Если номер начинается с 7 или 8 и имеет 11 цифр
                    if (digitsOnly.Length == 11 && (digitsOnly.StartsWith("7") || digitsOnly.StartsWith("8")))
                    {
                        txtPhone.Text = $"+7 ({digitsOnly.Substring(1, 3)}) {digitsOnly.Substring(4, 3)}-{digitsOnly.Substring(7, 2)}-{digitsOnly.Substring(9, 2)}";
                    }
                    // Если номер начинается с 9 и имеет 10 цифр
                    else if (digitsOnly.Length == 10 && digitsOnly.StartsWith("9"))
                    {
                        txtPhone.Text = $"+7 ({digitsOnly.Substring(0, 3)}) {digitsOnly.Substring(3, 3)}-{digitsOnly.Substring(6, 2)}-{digitsOnly.Substring(8, 2)}";
                    }
                    else
                    {
                        txtPhone.Text = phone;
                    }
                }
                else
                {
                    txtPhone.Text = phone;
                }
            }
            
            chkWorking.Checked = (bool)row["IsWorking"];
        }

        private void BuildUI()
        {
            Text       = _id == 0 ? "Добавить сотрудника" : "Редактировать сотрудника";
            ClientSize = new Size(360, 252);

            int lx = 15, fx = 140, fw = 195, y = 18, gap = 44;

            MakeLabel("ФИО:",       lx, y); txtName     = MakeTextBox(fx, y, fw); y += gap;
            MakeLabel("Должность:", lx, y); txtPosition = MakeTextBox(fx, y, fw); y += gap;
            
            // Создаем MaskedTextBox для телефона
            MakeLabel("Телефон:", lx, y);
            txtPhone = new MaskedTextBox
            {
                Location = new Point(fx, y),
                Size = new Size(fw, 26),
                Font = new Font("Segoe UI", 10),
                Mask = "+7 (000) 000-00-00",
                TextMaskFormat = MaskFormat.IncludeLiterals,
                PromptChar = '_'
            };
            Controls.Add(txtPhone);
            y += gap;

            chkWorking = MakeCheck("Сейчас на смене", fx, y); y += gap;

            AddSeparator(y - 6);

            var btnOk     = MakeSaveButton(fx, y);
            var btnCancel = MakeCancelButton(fx + 120, y);
            btnOk.Click  += BtnOk_Click;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            // Валидация ФИО
            string fullName = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО.");
                return;
            }
            
            if (fullName.Length > 100)
            {
                MessageBox.Show("ФИО не может превышать 100 символов.");
                return;
            }
            
            // Проверка, что ФИО содержит минимум 2 слова (имя и фамилия)
            string[] nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (nameParts.Length < 2)
            {
                MessageBox.Show("ФИО должно содержать минимум имя и фамилию (2 слова).");
                return;
            }
            
            // Проверка, что все части ФИО содержат только буквы и дефисы
            foreach (string part in nameParts)
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(part, @"^[A-Za-zА-Яа-яЁё\-]+$"))
                {
                    MessageBox.Show("ФИО может содержать только буквы и дефисы.");
                    return;
                }
                
                if (part.Length > 50)
                {
                    MessageBox.Show("Каждая часть ФИО не может превышать 50 символов.");
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show("Введите должность.");
                return;
            }
            
            if (txtPosition.Text.Trim().Length > 50)
            {
                MessageBox.Show("Должность не может превышать 50 символов.");
                return;
            }

            // Валидация телефона с маской
            string phone = txtPhone.Text.Trim();
            if (!string.IsNullOrEmpty(phone))
            {
                // Убираем все нецифровые символы
                string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
                
                // Проверяем российский формат телефона
                if (digitsOnly.Length == 11 && (digitsOnly.StartsWith("7") || digitsOnly.StartsWith("8")))
                {
                    // Форматируем телефон в стандартный вид
                    phone = $"+7 ({digitsOnly.Substring(1, 3)}) {digitsOnly.Substring(4, 3)}-{digitsOnly.Substring(7, 2)}-{digitsOnly.Substring(9, 2)}";
                }
                else if (digitsOnly.Length == 10 && digitsOnly.StartsWith("9"))
                {
                    // Формат без кода страны
                    phone = $"+7 ({digitsOnly.Substring(0, 3)}) {digitsOnly.Substring(3, 3)}-{digitsOnly.Substring(6, 2)}-{digitsOnly.Substring(8, 2)}";
                }
                else if (digitsOnly.Length > 0)
                {
                    MessageBox.Show("Некорректный формат телефона. Используйте российский формат (например: 89161234567 или +79161234567).");
                    return;
                }
            }

            if (_id == 0)
                Database.ExecuteNonQuery(
                    "INSERT INTO Employees (FullName,Position,Phone,IsWorking) VALUES (@n,@pos,@ph,@w)",
                    [new SqlParameter("@n",   fullName),
                     new SqlParameter("@pos", txtPosition.Text.Trim()),
                     new SqlParameter("@ph",  phone),
                     new SqlParameter("@w",   chkWorking.Checked)]);
            else
                Database.ExecuteNonQuery(
                    "UPDATE Employees SET FullName=@n,Position=@pos,Phone=@ph,IsWorking=@w WHERE EmployeeId=@id",
                    [new SqlParameter("@n",   fullName),
                     new SqlParameter("@pos", txtPosition.Text.Trim()),
                     new SqlParameter("@ph",  phone),
                     new SqlParameter("@w",   chkWorking.Checked),
                     new SqlParameter("@id",  _id)]);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
