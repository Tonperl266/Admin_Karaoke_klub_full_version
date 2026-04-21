namespace Admin_Karaoke_klub
{
    /// <summary>
    /// Базовый класс для всех диалогов — применяет бежевую палитру.
    /// </summary>
    public class StyledForm : Form
    {
        protected static readonly Color Beige    = Color.FromArgb(245, 235, 220);
        protected static readonly Color Ivory    = Color.FromArgb(255, 250, 240);
        protected static readonly Color BtnPink  = Color.FromArgb(240, 190, 190);
        protected static readonly Color BtnHov   = Color.FromArgb(225, 168, 168);
        protected static readonly Color TextDark = Color.FromArgb(80,  60,  50);
        protected static readonly Color Border   = Color.FromArgb(210, 190, 170);

        public StyledForm()
        {
            BackColor       = Beige;
            Font            = new Font("Segoe UI", 9.5f);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
        }

        protected Label MakeLabel(string text, int x, int y)
        {
            var lbl = new Label
            {
                Text      = text,
                Location  = new Point(x, y + 4),
                AutoSize  = true,
                ForeColor = TextDark
            };
            Controls.Add(lbl);
            return lbl;
        }

        protected TextBox MakeTextBox(int x, int y, int w, int h = 28, bool multi = false)
        {
            var tb = new TextBox
            {
                Location   = new Point(x, y),
                Size       = new Size(w, h),
                BackColor  = Ivory,
                ForeColor  = TextDark,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline  = multi
            };
            Controls.Add(tb);
            return tb;
        }

        protected ComboBox MakeCombo(int x, int y, int w, string[] items)
        {
            var cb = new ComboBox
            {
                Location      = new Point(x, y),
                Size          = new Size(w, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor     = Ivory,
                ForeColor     = TextDark
            };
            cb.Items.AddRange(items);
            cb.SelectedIndex = 0;
            Controls.Add(cb);
            return cb;
        }

        protected DateTimePicker MakeDatePicker(int x, int y, int w, string fmt = "dd.MM.yyyy")
        {
            var dtp = new DateTimePicker
            {
                Location     = new Point(x, y),
                Size         = new Size(w, 28),
                Format       = DateTimePickerFormat.Custom,
                CustomFormat = fmt,
                BackColor    = Ivory,
                CalendarMonthBackground = Ivory,
                CalendarForeColor       = TextDark
            };
            Controls.Add(dtp);
            return dtp;
        }

        protected PinkCheckBox MakeCheck(string text, int x, int y)
        {
            var chk = new PinkCheckBox
            {
                Text      = text,
                Location  = new Point(x, y),
                AutoSize  = true,
                ForeColor = TextDark
            };
            Controls.Add(chk);
            return chk;
        }

        protected Button MakeSaveButton(int x, int y, int w = 115)
        {
            var btn = new Button
            {
                Text      = "Сохранить",
                Location  = new Point(x, y),
                Size      = new Size(w, 32),
                BackColor = BtnPink,
                ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = BtnHov;
            btn.FlatAppearance.BorderSize  = 1;
            btn.MouseEnter += (_, _) => btn.BackColor = BtnHov;
            btn.MouseLeave += (_, _) => btn.BackColor = BtnPink;
            Controls.Add(btn);
            return btn;
        }

        protected Button MakeCancelButton(int x, int y, int w = 115)
        {
            var btn = new Button
            {
                Text          = "Отмена",
                Location      = new Point(x, y),
                Size          = new Size(w, 32),
                BackColor     = Color.FromArgb(235, 225, 210),
                ForeColor     = TextDark,
                FlatStyle     = FlatStyle.Flat,
                DialogResult  = DialogResult.Cancel,
                Cursor        = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.BorderSize  = 1;
            Controls.Add(btn);
            return btn;
        }

        // горизонтальный разделитель
        protected void AddSeparator(int y)
        {
            var sep = new Panel
            {
                Location  = new Point(0, y),
                Size      = new Size(ClientSize.Width, 1),
                BackColor = Border
            };
            Controls.Add(sep);
        }
    }
}
